from __future__ import annotations

import ctypes
import re
import tkinter as tk
from dataclasses import dataclass, field
from pathlib import Path
from tkinter import filedialog, messagebox, ttk


BACKGROUND = "#10131a"
WORKSPACE_BACKGROUND = "#171b24"
PANEL_BACKGROUND = "#202633"
GRID_COLOR = "#242b38"
AXIS_COLOR = "#3c4658"
TEXT_COLOR = "#f2f5fa"
MUTED_TEXT_COLOR = "#9da8ba"
ACCENT_COLOR = "#64d8cb"
LOCKED_COLOR = "#ffbd66"
SELECTION_COLOR = "#7ca9ff"
ZOOM_LEVELS = (0.125, 0.25, 0.5, 1.0, 2.0)
DEFAULT_ZOOM_INDEX = ZOOM_LEVELS.index(1.0)
ELEMENT_COLORS = {
    "Fire": ("#e85d44", "#ffffff"),
    "Water": ("#368ee8", "#ffffff"),
    "Earth": ("#9a713b", "#ffffff"),
    "Air": ("#d8e8f2", "#1c2a35"),
}
DEFAULT_RESOURCE_RADIUS = 0.3


@dataclass
class OverlayItem:
    identifier: str
    kind: str
    canvas_items: list[int]
    path: Path | None = None
    image: tk.PhotoImage | None = None
    displayed_image: tk.PhotoImage | None = None
    offset_x: float = 0.0
    offset_y: float = 0.0
    scaled_images: dict[float, tk.PhotoImage] = field(default_factory=dict)
    element_type: str = "Fire"
    n_resources: int = 1

    @property
    def canvas_item(self) -> int:
        return self.canvas_items[0]

    @property
    def display_name(self) -> str:
        if self.kind == "resource":
            return f"{self.element_type} × {self.n_resources}"
        return self.path.name if self.path is not None else "Icon"


class IconTinker:
    def __init__(self, root: tk.Tk) -> None:
        self.root = root
        self.root.title("Icon Tinker")
        self.root.geometry("1220x760")
        self.root.minsize(900, 600)
        self.root.configure(background=BACKGROUND)

        self.origin_x = 0.0
        self.origin_y = 0.0
        self.pan_x = 0.0
        self.pan_y = 0.0
        self.pan_start_x = 0
        self.pan_start_y = 0
        self.pan_start_offset_x = 0.0
        self.pan_start_offset_y = 0.0
        self.is_panning = False
        self.zoom_index = DEFAULT_ZOOM_INDEX
        self.zoom = ZOOM_LEVELS[self.zoom_index]
        self.base_path: Path | None = None
        self.base_image: tk.PhotoImage | None = None
        self.base_displayed_image: tk.PhotoImage | None = None
        self.base_scaled_images: dict[float, tk.PhotoImage] = {}
        self.base_canvas_item: int | None = None
        self.overlays: list[OverlayItem] = []
        self.overlay_by_canvas_item: dict[int, OverlayItem] = {}
        self.selected_overlay: OverlayItem | None = None
        self.dragged_overlay: OverlayItem | None = None
        self.drag_pointer_offset_x = 0.0
        self.drag_pointer_offset_y = 0.0
        self.locked_offset: tuple[float, float] | None = None
        self.overlay_serial = 0
        self.last_directory = self._default_icon_directory()
        self.resource_radius = self._read_resource_radius()
        self.is_updating_resource_editor = False

        self.cursor_offset_text = tk.StringVar(value="Vector2(—, —)")
        self.locked_offset_text = tk.StringVar(value="Vector2(—, —)")
        self.selected_offset_text = tk.StringVar(value="No overlay selected")
        self.base_icon_text = tk.StringVar(value="No base icon loaded")
        self.zoom_text = tk.StringVar(value="Zoom: 100%  •  Wheel zoom  •  MMB pan")
        self.element_type_text = tk.StringVar(value="Fire")
        self.resource_count_text = tk.StringVar(value="1")
        self.resource_radius_text = tk.StringVar(
            value=f"resource_radius = {self.resource_radius:g}f"
        )
        self.status_text = tk.StringVar(
            value="Open base icon, then click workspace to lock offset."
        )

        self._configure_styles()
        self._build_interface()
        self._sync_resource_editor()
        self._bind_events()

        self.root.after_idle(self._redraw_workspace)
        self.root.after(150, self.open_base_icon)

    def _configure_styles(self) -> None:
        style = ttk.Style(self.root)
        style.theme_use("clam")
        style.configure("App.TFrame", background=BACKGROUND)
        style.configure("Panel.TFrame", background=PANEL_BACKGROUND)
        style.configure(
            "Title.TLabel",
            background=PANEL_BACKGROUND,
            foreground=TEXT_COLOR,
            font=("Segoe UI Semibold", 18),
        )
        style.configure(
            "Section.TLabel",
            background=PANEL_BACKGROUND,
            foreground=MUTED_TEXT_COLOR,
            font=("Segoe UI Semibold", 9),
        )
        style.configure(
            "Value.TLabel",
            background=PANEL_BACKGROUND,
            foreground=TEXT_COLOR,
            font=("Consolas", 12),
        )
        style.configure(
            "Body.TLabel",
            background=PANEL_BACKGROUND,
            foreground=MUTED_TEXT_COLOR,
            font=("Segoe UI", 9),
        )
        style.configure(
            "Status.TLabel",
            background=PANEL_BACKGROUND,
            foreground=ACCENT_COLOR,
            font=("Segoe UI", 9),
        )
        style.configure(
            "TButton",
            background="#30394a",
            foreground=TEXT_COLOR,
            borderwidth=0,
            focusthickness=0,
            padding=(10, 7),
            font=("Segoe UI Semibold", 9),
        )
        style.map(
            "TButton",
            background=[("active", "#3c485e"), ("pressed", "#283140")],
        )
        style.configure(
            "Accent.TButton",
            background="#287c75",
            foreground="#ffffff",
        )
        style.map(
            "Accent.TButton",
            background=[("active", "#32978d"), ("pressed", "#226b65")],
        )
        style.configure(
            "Treeview",
            background="#171c26",
            fieldbackground="#171c26",
            foreground=TEXT_COLOR,
            rowheight=28,
            borderwidth=0,
            font=("Segoe UI", 9),
        )
        style.map(
            "Treeview",
            background=[("selected", "#355b7d")],
            foreground=[("selected", "#ffffff")],
        )
        style.configure(
            "Treeview.Heading",
            background="#293140",
            foreground=MUTED_TEXT_COLOR,
            borderwidth=0,
            font=("Segoe UI Semibold", 8),
        )
        style.configure(
            "Dark.TSeparator",
            background="#343d4d",
        )

    def _build_interface(self) -> None:
        main = ttk.Frame(self.root, style="App.TFrame")
        main.pack(fill="both", expand=True)
        main.columnconfigure(0, weight=1)
        main.columnconfigure(1, weight=0)
        main.rowconfigure(0, weight=1)

        self.canvas = tk.Canvas(
            main,
            background=WORKSPACE_BACKGROUND,
            highlightthickness=0,
            cursor="crosshair",
        )
        self.canvas.grid(row=0, column=0, sticky="nsew")

        panel = ttk.Frame(main, style="Panel.TFrame", width=340, padding=18)
        panel.grid(row=0, column=1, sticky="ns")
        panel.grid_propagate(False)
        panel.columnconfigure(0, weight=1)

        ttk.Label(panel, text="Icon Tinker", style="Title.TLabel").grid(
            row=0, column=0, sticky="w"
        )
        ttk.Label(
            panel,
            text="Normalized offsets from base icon center",
            style="Body.TLabel",
        ).grid(row=1, column=0, sticky="w", pady=(1, 16))

        file_buttons = ttk.Frame(panel, style="Panel.TFrame")
        file_buttons.grid(row=2, column=0, sticky="ew")
        file_buttons.columnconfigure((0, 1), weight=1)
        ttk.Button(
            file_buttons,
            text="Open Icon",
            style="Accent.TButton",
            command=self.open_base_icon,
        ).grid(row=0, column=0, sticky="ew", padx=(0, 4), pady=(0, 4))
        ttk.Button(
            file_buttons,
            text="Reset View",
            command=self.reset_view,
        ).grid(row=0, column=1, sticky="ew", padx=(4, 0), pady=(0, 4))
        ttk.Button(
            file_buttons,
            text="Add Icon",
            command=self.add_icon_overlay,
        ).grid(row=1, column=0, sticky="ew", padx=(0, 4))
        ttk.Button(
            file_buttons,
            text="Add Resource",
            command=self.add_resource_overlay,
        ).grid(row=1, column=1, sticky="ew", padx=(4, 0))

        ttk.Label(
            panel,
            textvariable=self.base_icon_text,
            style="Body.TLabel",
            wraplength=300,
            justify="left",
        ).grid(row=3, column=0, sticky="w", pady=(8, 14))

        ttk.Separator(panel, style="Dark.TSeparator").grid(
            row=4, column=0, sticky="ew", pady=(0, 14)
        )

        ttk.Label(panel, text="CURSOR OFFSET", style="Section.TLabel").grid(
            row=5, column=0, sticky="w"
        )
        ttk.Label(
            panel,
            textvariable=self.cursor_offset_text,
            style="Value.TLabel",
        ).grid(row=6, column=0, sticky="w", pady=(3, 2))
        view_info = ttk.Frame(panel, style="Panel.TFrame")
        view_info.grid(row=7, column=0, sticky="ew", pady=(0, 14))
        ttk.Label(
            view_info,
            text="±1f at icon bounds  •  +X right  •  +Y up",
            style="Body.TLabel",
        ).grid(row=0, column=0, sticky="w")
        ttk.Label(
            view_info,
            textvariable=self.zoom_text,
            style="Body.TLabel",
        ).grid(row=1, column=0, sticky="w", pady=(2, 0))

        ttk.Label(panel, text="LOCKED POINT", style="Section.TLabel").grid(
            row=8, column=0, sticky="w"
        )
        ttk.Label(
            panel,
            textvariable=self.locked_offset_text,
            style="Value.TLabel",
        ).grid(row=9, column=0, sticky="w", pady=(3, 6))
        ttk.Button(
            panel,
            text="Copy Locked Vector2",
            command=self.copy_locked_offset,
        ).grid(row=10, column=0, sticky="ew", pady=(0, 14))

        ttk.Separator(panel, style="Dark.TSeparator").grid(
            row=11, column=0, sticky="ew", pady=(0, 14)
        )

        ttk.Label(panel, text="OVERLAY OFFSETS", style="Section.TLabel").grid(
            row=12, column=0, sticky="w", pady=(0, 5)
        )

        tree_frame = ttk.Frame(panel, style="Panel.TFrame")
        tree_frame.grid(row=13, column=0, sticky="nsew")
        tree_frame.columnconfigure(0, weight=1)
        tree_frame.rowconfigure(0, weight=1)
        panel.rowconfigure(13, weight=1)

        self.overlay_tree = ttk.Treeview(
            tree_frame,
            columns=("offset",),
            show="tree headings",
            height=7,
            selectmode="browse",
        )
        self.overlay_tree.heading("#0", text="IMAGE")
        self.overlay_tree.heading("offset", text="VECTOR2")
        self.overlay_tree.column("#0", width=130, minwidth=80, stretch=True)
        self.overlay_tree.column(
            "offset", width=125, minwidth=105, stretch=False, anchor="e"
        )
        tree_scrollbar = ttk.Scrollbar(
            tree_frame,
            orient="vertical",
            command=self.overlay_tree.yview,
        )
        self.overlay_tree.configure(yscrollcommand=tree_scrollbar.set)
        self.overlay_tree.grid(row=0, column=0, sticky="nsew")
        tree_scrollbar.grid(row=0, column=1, sticky="ns")

        ttk.Label(
            panel,
            textvariable=self.selected_offset_text,
            style="Value.TLabel",
            wraplength=300,
        ).grid(row=14, column=0, sticky="w", pady=(8, 7))

        self.resource_editor = ttk.Frame(panel, style="Panel.TFrame")
        self.resource_editor.grid(row=15, column=0, sticky="ew", pady=(0, 8))
        self.resource_editor.columnconfigure(0, weight=1)
        self.resource_editor.columnconfigure(1, weight=1)
        ttk.Label(
            self.resource_editor,
            text="ELEMENT RESOURCE",
            style="Section.TLabel",
        ).grid(row=0, column=0, columnspan=2, sticky="w", pady=(0, 4))
        self.element_type_input = ttk.Combobox(
            self.resource_editor,
            textvariable=self.element_type_text,
            values=tuple(ELEMENT_COLORS),
            state="disabled",
            width=12,
        )
        self.element_type_input.grid(
            row=1,
            column=0,
            sticky="ew",
            padx=(0, 4),
        )
        self.resource_count_input = ttk.Spinbox(
            self.resource_editor,
            from_=0,
            to=999999,
            increment=1,
            textvariable=self.resource_count_text,
            state="disabled",
            width=10,
            command=self._apply_resource_editor,
        )
        self.resource_count_input.grid(
            row=1,
            column=1,
            sticky="ew",
            padx=(4, 0),
        )
        ttk.Label(
            self.resource_editor,
            textvariable=self.resource_radius_text,
            style="Body.TLabel",
        ).grid(row=2, column=0, columnspan=2, sticky="w", pady=(4, 0))

        overlay_buttons = ttk.Frame(panel, style="Panel.TFrame")
        overlay_buttons.grid(row=16, column=0, sticky="ew")
        overlay_buttons.columnconfigure((0, 1), weight=1)
        ttk.Button(
            overlay_buttons,
            text="Copy Offset",
            command=self.copy_selected_offset,
        ).grid(row=0, column=0, sticky="ew", padx=(0, 4))
        ttk.Button(
            overlay_buttons,
            text="Remove",
            command=self.remove_selected_overlay,
        ).grid(row=0, column=1, sticky="ew", padx=(4, 0))

        ttk.Label(
            panel,
            textvariable=self.status_text,
            style="Status.TLabel",
            wraplength=300,
            justify="left",
        ).grid(row=17, column=0, sticky="sw", pady=(12, 0))

    def _bind_events(self) -> None:
        self.canvas.bind("<Configure>", self._on_canvas_resize)
        self.canvas.bind("<Motion>", self._on_pointer_motion)
        self.canvas.bind("<Leave>", self._on_pointer_leave)
        self.canvas.bind("<ButtonPress-1>", self._on_button_press)
        self.canvas.bind("<B1-Motion>", self._on_drag)
        self.canvas.bind("<ButtonRelease-1>", self._on_button_release)
        self.canvas.bind("<MouseWheel>", self._on_mouse_wheel)
        self.canvas.bind("<Button-4>", self._on_mouse_wheel)
        self.canvas.bind("<Button-5>", self._on_mouse_wheel)
        self.canvas.bind("<ButtonPress-2>", self._on_pan_start)
        self.canvas.bind("<B2-Motion>", self._on_pan_drag)
        self.canvas.bind("<ButtonRelease-2>", self._on_pan_release)
        self.overlay_tree.bind("<<TreeviewSelect>>", self._on_tree_selection)
        self.element_type_input.bind(
            "<<ComboboxSelected>>",
            self._apply_resource_editor,
        )
        self.resource_count_input.bind("<Return>", self._apply_resource_editor)
        self.resource_count_input.bind("<FocusOut>", self._apply_resource_editor)
        self.resource_count_input.bind("<KeyRelease>", self._apply_resource_editor)
        self.root.bind("<Control-o>", lambda _event: self.open_base_icon())
        self.root.bind("<Control-a>", lambda _event: self.add_icon_overlay())
        self.root.bind("<Delete>", lambda _event: self.remove_selected_overlay())
        self.root.bind("<Key-0>", lambda _event: self.reset_view())

    def _default_icon_directory(self) -> Path:
        project_root = Path(__file__).resolve().parents[2]
        icon_directory = project_root / "Content" / "Images" / "Icons" / "Packs"
        return icon_directory if icon_directory.is_dir() else project_root

    def _read_resource_radius(self) -> float:
        settings_path = (
            Path(__file__).resolve().parents[2]
            / "Scripts"
            / "Settings"
            / "Server"
            / "Server_Settings_UI.cs"
        )
        try:
            settings_text = settings_path.read_text(encoding="utf-8-sig")
        except OSError:
            return DEFAULT_RESOURCE_RADIUS

        match = re.search(
            r"\bresource_radius\s*=\s*(\d+(?:\.\d*)?|\.\d+)f\b",
            settings_text,
        )
        if match is None:
            return DEFAULT_RESOURCE_RADIUS

        radius = float(match.group(1))
        return radius if radius > 0 else DEFAULT_RESOURCE_RADIUS

    def _choose_image(self, title: str) -> Path | None:
        chosen_path = filedialog.askopenfilename(
            parent=self.root,
            title=title,
            initialdir=str(self.last_directory),
            filetypes=(
                ("PNG images", "*.png"),
                ("GIF images", "*.gif"),
                ("Portable pixmap", "*.ppm *.pgm"),
                ("All files", "*.*"),
            ),
        )
        if not chosen_path:
            return None

        path = Path(chosen_path)
        self.last_directory = path.parent
        return path

    def _load_image(self, path: Path) -> tk.PhotoImage | None:
        try:
            return tk.PhotoImage(file=str(path))
        except tk.TclError as error:
            messagebox.showerror(
                "Unsupported image",
                f"Could not open:\n{path}\n\n{error}\n\n"
                "Use PNG, GIF, PPM, or PGM format.",
                parent=self.root,
            )
            return None

    def open_base_icon(self) -> None:
        path = self._choose_image("Open base icon")
        if path is None:
            return

        image = self._load_image(path)
        if image is None:
            return

        if self.base_canvas_item is not None:
            self.canvas.delete(self.base_canvas_item)

        self._clear_overlays()
        self.resource_radius = self._read_resource_radius()
        self.resource_radius_text.set(
            f"resource_radius = {self.resource_radius:g}f"
        )
        self.locked_offset = None
        self.locked_offset_text.set("Vector2(—, —)")
        self.base_path = path
        self.base_image = image
        self.base_displayed_image = image
        self.base_scaled_images = {1.0: image}
        self.zoom_index = DEFAULT_ZOOM_INDEX
        self.zoom = ZOOM_LEVELS[self.zoom_index]
        self.pan_x = 0.0
        self.pan_y = 0.0
        self._update_origin()
        self._update_zoom_text()
        self.base_canvas_item = self.canvas.create_image(
            self.origin_x,
            self.origin_y,
            image=self.base_displayed_image,
            anchor="center",
            tags=("base-image",),
        )
        self.base_icon_text.set(
            f"{path.name}  •  {image.width()} × {image.height()} px"
        )
        self.status_text.set("Base icon loaded. Click workspace or add overlay.")
        self._refresh_view()

    def add_icon_overlay(self) -> None:
        if self.base_image is None:
            messagebox.showinfo(
                "Open base icon first",
                "Choose base icon before adding icon overlays.",
                parent=self.root,
            )
            self.open_base_icon()
            return

        path = self._choose_image("Add overlay image")
        if path is None:
            return

        image = self._load_image(path)
        if image is None:
            return

        self.overlay_serial += 1
        identifier = f"overlay-{self.overlay_serial}"
        scaled_images = {1.0: image}
        displayed_image = self._get_scaled_image(image, scaled_images)
        canvas_item = self.canvas.create_image(
            self.origin_x,
            self.origin_y,
            image=displayed_image,
            anchor="center",
            tags=("overlay-image", identifier),
        )
        overlay = OverlayItem(
            identifier=identifier,
            kind="icon",
            canvas_items=[canvas_item],
            path=path,
            image=image,
            displayed_image=displayed_image,
            scaled_images=scaled_images,
        )
        self.overlays.append(overlay)
        self.overlay_by_canvas_item[canvas_item] = overlay
        self.overlay_tree.insert(
            "",
            "end",
            iid=identifier,
            text=path.name,
            values=(self._format_short_vector(0.0, 0.0),),
        )
        self._select_overlay(overlay)
        self._restore_canvas_order()
        self.status_text.set(f"Added {path.name}. Drag image; release to lock offset.")

    def add_resource_overlay(self) -> None:
        if self.base_image is None:
            messagebox.showinfo(
                "Open base icon first",
                "Choose base icon before adding ElementResource circles.",
                parent=self.root,
            )
            self.open_base_icon()
            return

        self.resource_radius = self._read_resource_radius()
        self.resource_radius_text.set(
            f"resource_radius = {self.resource_radius:g}f"
        )
        self.overlay_serial += 1
        identifier = f"overlay-{self.overlay_serial}"
        fill_color, text_color = ELEMENT_COLORS["Fire"]
        circle_item = self.canvas.create_oval(
            0,
            0,
            0,
            0,
            fill=fill_color,
            outline="#ffffff",
            width=2,
            tags=("resource-overlay", identifier),
        )
        text_item = self.canvas.create_text(
            self.origin_x,
            self.origin_y,
            text="1",
            fill=text_color,
            font=("Segoe UI Semibold", 12),
            tags=("resource-overlay", identifier),
        )
        overlay = OverlayItem(
            identifier=identifier,
            kind="resource",
            canvas_items=[circle_item, text_item],
            element_type="Fire",
            n_resources=1,
        )
        self.overlays.append(overlay)
        for canvas_item in overlay.canvas_items:
            self.overlay_by_canvas_item[canvas_item] = overlay
        self.overlay_tree.insert(
            "",
            "end",
            iid=identifier,
            text=overlay.display_name,
            values=(self._format_short_vector(0.0, 0.0),),
        )
        self._position_images()
        self._select_overlay(overlay)
        self._restore_canvas_order()
        self.status_text.set(
            "Added ElementResource. Edit type/count, then drag circle."
        )

    def reset_view(self) -> None:
        self.zoom_index = DEFAULT_ZOOM_INDEX
        self.zoom = ZOOM_LEVELS[self.zoom_index]
        self.pan_x = 0.0
        self.pan_y = 0.0
        self._update_origin()
        self._refresh_scaled_images()
        self._refresh_view()
        self._update_zoom_text()
        self.status_text.set("View reset to 100% with origin centered.")

    def _on_mouse_wheel(self, event: tk.Event) -> str:
        wheel_delta = getattr(event, "delta", 0)
        button_number = getattr(event, "num", 0)
        direction = 1 if wheel_delta > 0 or button_number == 4 else -1
        new_zoom_index = max(
            0,
            min(len(ZOOM_LEVELS) - 1, self.zoom_index + direction),
        )
        if new_zoom_index == self.zoom_index:
            return "break"

        world_x = (event.x - self.origin_x) / self.zoom
        world_y = (self.origin_y - event.y) / self.zoom
        self.zoom_index = new_zoom_index
        self.zoom = ZOOM_LEVELS[self.zoom_index]

        self.origin_x = event.x - world_x * self.zoom
        self.origin_y = event.y + world_y * self.zoom
        self.pan_x = self.origin_x - self.canvas.winfo_width() / 2.0
        self.pan_y = self.origin_y - self.canvas.winfo_height() / 2.0

        self._refresh_scaled_images()
        self._refresh_view()
        self._update_zoom_text()
        self._on_pointer_motion(event)
        return "break"

    def _on_pan_start(self, event: tk.Event) -> str:
        self.is_panning = True
        self.pan_start_x = event.x
        self.pan_start_y = event.y
        self.pan_start_offset_x = self.pan_x
        self.pan_start_offset_y = self.pan_y
        self.canvas.configure(cursor="fleur")
        self.status_text.set("Panning view…")
        return "break"

    def _on_pan_drag(self, event: tk.Event) -> str:
        if not self.is_panning:
            return "break"

        self.pan_x = self.pan_start_offset_x + event.x - self.pan_start_x
        self.pan_y = self.pan_start_offset_y + event.y - self.pan_start_y
        self._update_origin()
        self._refresh_view()
        self._on_pointer_motion(event)
        return "break"

    def _on_pan_release(self, event: tk.Event) -> str:
        if self.is_panning:
            self._on_pan_drag(event)
        self.is_panning = False
        self.canvas.configure(cursor="crosshair")
        self.status_text.set("View panned. Offsets remain unchanged.")
        return "break"

    def _update_origin(self) -> None:
        self.origin_x = self.canvas.winfo_width() / 2.0 + self.pan_x
        self.origin_y = self.canvas.winfo_height() / 2.0 + self.pan_y

    def _refresh_view(self) -> None:
        self._redraw_workspace()
        self._position_images()
        self._draw_locked_marker()
        self._draw_selection()

    def _refresh_scaled_images(self) -> None:
        if self.base_image is not None and self.base_canvas_item is not None:
            self.base_displayed_image = self._get_scaled_image(
                self.base_image,
                self.base_scaled_images,
            )
            self.canvas.itemconfigure(
                self.base_canvas_item,
                image=self.base_displayed_image,
            )

        for overlay in self.overlays:
            if overlay.kind != "icon" or overlay.image is None:
                continue
            overlay.displayed_image = self._get_scaled_image(
                overlay.image,
                overlay.scaled_images,
            )
            self.canvas.itemconfigure(
                overlay.canvas_item,
                image=overlay.displayed_image,
            )

    def _get_scaled_image(
        self,
        image: tk.PhotoImage,
        cache: dict[float, tk.PhotoImage],
    ) -> tk.PhotoImage:
        cached_image = cache.get(self.zoom)
        if cached_image is not None:
            return cached_image

        if self.zoom > 1.0:
            scaled_image = image.zoom(round(self.zoom), round(self.zoom))
        else:
            divisor = round(1.0 / self.zoom)
            scaled_image = image.subsample(divisor, divisor)

        cache[self.zoom] = scaled_image
        return scaled_image

    def _update_zoom_text(self) -> None:
        percentage = round(self.zoom * 100)
        self.zoom_text.set(
            f"Zoom: {percentage}%  •  Wheel zoom  •  MMB pan"
        )

    def _on_canvas_resize(self, event: tk.Event) -> None:
        self.origin_x = event.width / 2.0 + self.pan_x
        self.origin_y = event.height / 2.0 + self.pan_y
        self._refresh_view()

    def _redraw_workspace(self) -> None:
        self.canvas.delete("workspace-grid")
        self.canvas.delete("origin-marker")

        width = max(self.canvas.winfo_width(), 1)
        height = max(self.canvas.winfo_height(), 1)
        spacing = 32 * self.zoom
        while spacing < 24:
            spacing *= 2

        x = self.origin_x % spacing
        while x < width:
            self.canvas.create_line(
                x,
                0,
                x,
                height,
                fill=GRID_COLOR,
                tags=("workspace-grid",),
            )
            x += spacing

        y = self.origin_y % spacing
        while y < height:
            self.canvas.create_line(
                0,
                y,
                width,
                y,
                fill=GRID_COLOR,
                tags=("workspace-grid",),
            )
            y += spacing

        self.canvas.create_line(
            0,
            self.origin_y,
            width,
            self.origin_y,
            fill=AXIS_COLOR,
            width=1,
            tags=("workspace-grid",),
        )
        self.canvas.create_line(
            self.origin_x,
            0,
            self.origin_x,
            height,
            fill=AXIS_COLOR,
            width=1,
            tags=("workspace-grid",),
        )

        marker_radius = 4
        self.canvas.create_line(
            self.origin_x - 12,
            self.origin_y,
            self.origin_x + 12,
            self.origin_y,
            fill=ACCENT_COLOR,
            width=2,
            tags=("origin-marker",),
        )
        self.canvas.create_line(
            self.origin_x,
            self.origin_y - 12,
            self.origin_x,
            self.origin_y + 12,
            fill=ACCENT_COLOR,
            width=2,
            tags=("origin-marker",),
        )
        self.canvas.create_oval(
            self.origin_x - marker_radius,
            self.origin_y - marker_radius,
            self.origin_x + marker_radius,
            self.origin_y + marker_radius,
            fill=ACCENT_COLOR,
            outline="#d9fffa",
            tags=("origin-marker",),
        )
        self.canvas.create_text(
            self.origin_x + 10,
            self.origin_y + 14,
            text="ORIGIN  Vector2(0f, 0f)",
            fill=ACCENT_COLOR,
            anchor="nw",
            font=("Consolas", 9),
            tags=("origin-marker",),
        )
        self._restore_canvas_order()

    def _normalization_extents(self) -> tuple[float, float]:
        if self.base_image is None:
            return 1.0, 1.0
        return self.base_image.width() / 2.0, self.base_image.height() / 2.0

    def _offset_to_canvas(
        self,
        offset_x: float,
        offset_y: float,
    ) -> tuple[float, float]:
        extent_x, extent_y = self._normalization_extents()
        return (
            self.origin_x + offset_x * extent_x * self.zoom,
            self.origin_y - offset_y * extent_y * self.zoom,
        )

    def _overlay_canvas_center(
        self,
        overlay: OverlayItem,
    ) -> tuple[float, float]:
        if overlay.kind == "resource":
            x, y = self.canvas.coords(overlay.canvas_items[1])
            return x, y
        x, y = self.canvas.coords(overlay.canvas_item)
        return x, y

    def _update_resource_visual(self, overlay: OverlayItem) -> None:
        if overlay.kind != "resource":
            return

        center_x, center_y = self._offset_to_canvas(
            overlay.offset_x,
            overlay.offset_y,
        )
        extent_x, extent_y = self._normalization_extents()
        radius = self.resource_radius * min(extent_x, extent_y) * self.zoom
        circle_item, text_item = overlay.canvas_items
        fill_color, text_color = ELEMENT_COLORS[overlay.element_type]
        digit_count = max(1, len(str(overlay.n_resources)))
        font_size = max(8, round(radius * 0.85 / max(1.0, digit_count * 0.55)))

        self.canvas.coords(
            circle_item,
            center_x - radius,
            center_y - radius,
            center_x + radius,
            center_y + radius,
        )
        self.canvas.itemconfigure(
            circle_item,
            fill=fill_color,
            width=max(1, round(self.zoom * 2)),
        )
        self.canvas.coords(text_item, center_x, center_y)
        self.canvas.itemconfigure(
            text_item,
            text=str(overlay.n_resources),
            fill=text_color,
            font=("Segoe UI Semibold", font_size),
        )
        if self.overlay_tree.exists(overlay.identifier):
            self.overlay_tree.item(overlay.identifier, text=overlay.display_name)

    def _position_images(self) -> None:
        if self.base_canvas_item is not None:
            self.canvas.coords(
                self.base_canvas_item,
                self.origin_x,
                self.origin_y,
            )

        for overlay in self.overlays:
            if overlay.kind == "resource":
                self._update_resource_visual(overlay)
            else:
                x, y = self._offset_to_canvas(
                    overlay.offset_x,
                    overlay.offset_y,
                )
                self.canvas.coords(overlay.canvas_item, x, y)

    def _restore_canvas_order(self) -> None:
        self.canvas.tag_lower("workspace-grid")
        if self.base_canvas_item is not None:
            self.canvas.tag_raise(self.base_canvas_item, "workspace-grid")
        for overlay in self.overlays:
            self.canvas.tag_raise(overlay.identifier)
        self.canvas.tag_raise("selection-marker")
        self.canvas.tag_raise("locked-marker")
        self.canvas.tag_raise("origin-marker")

    def _on_pointer_motion(self, event: tk.Event) -> None:
        offset_x, offset_y = self._canvas_to_offset(event.x, event.y)
        self.cursor_offset_text.set(self._format_vector(offset_x, offset_y))

    def _on_pointer_leave(self, _event: tk.Event) -> None:
        if self.dragged_overlay is None:
            self.cursor_offset_text.set("Vector2(—, —)")

    def _on_button_press(self, event: tk.Event) -> None:
        self._on_pointer_motion(event)
        overlay = self._find_top_overlay(event.x, event.y)
        if overlay is None:
            self.dragged_overlay = None
            return

        self._select_overlay(overlay)
        overlay_x, overlay_y = self._overlay_canvas_center(overlay)
        self.drag_pointer_offset_x = event.x - overlay_x
        self.drag_pointer_offset_y = event.y - overlay_y
        self.dragged_overlay = overlay
        self.status_text.set(f"Dragging {overlay.display_name}…")

    def _on_drag(self, event: tk.Event) -> None:
        self._on_pointer_motion(event)
        overlay = self.dragged_overlay
        if overlay is None:
            return

        image_x = event.x - self.drag_pointer_offset_x
        image_y = event.y - self.drag_pointer_offset_y
        extent_x, extent_y = self._normalization_extents()
        overlay.offset_x = round(
            (image_x - self.origin_x) / (extent_x * self.zoom),
            4,
        )
        overlay.offset_y = round(
            (self.origin_y - image_y) / (extent_y * self.zoom),
            4,
        )
        self._update_overlay_position(overlay)

    def _on_button_release(self, event: tk.Event) -> None:
        self._on_pointer_motion(event)
        overlay = self.dragged_overlay
        self.dragged_overlay = None

        if overlay is not None:
            self._update_overlay_position(overlay)
            self.status_text.set(
                f"Locked {overlay.display_name} at "
                f"{self._format_vector(overlay.offset_x, overlay.offset_y)}."
            )
            return

        self.locked_offset = self._canvas_to_offset(event.x, event.y)
        self.locked_offset_text.set(self._format_vector(*self.locked_offset))
        self._draw_locked_marker()
        self.status_text.set(
            f"Locked point at {self._format_vector(*self.locked_offset)}."
        )

    def _find_top_overlay(self, x: int, y: int) -> OverlayItem | None:
        overlapping_items = self.canvas.find_overlapping(x, y, x, y)
        for canvas_item in reversed(overlapping_items):
            overlay = self.overlay_by_canvas_item.get(canvas_item)
            if overlay is not None and self._overlay_contains_point(
                overlay,
                x,
                y,
            ):
                return overlay
        return None

    def _overlay_contains_point(
        self,
        overlay: OverlayItem,
        canvas_x: int,
        canvas_y: int,
    ) -> bool:
        if overlay.kind == "resource":
            return True
        if overlay.image is None:
            return False

        image_x, image_y = self.canvas.coords(overlay.canvas_item)
        pixel_x = int(
            (canvas_x - image_x) / self.zoom + overlay.image.width() / 2
        )
        pixel_y = int(
            (canvas_y - image_y) / self.zoom + overlay.image.height() / 2
        )

        if not (
            0 <= pixel_x < overlay.image.width()
            and 0 <= pixel_y < overlay.image.height()
        ):
            return False

        try:
            return not overlay.image.transparency_get(pixel_x, pixel_y)
        except tk.TclError:
            return True

    def _update_overlay_position(self, overlay: OverlayItem) -> None:
        if overlay.kind == "resource":
            self._update_resource_visual(overlay)
        else:
            x, y = self._offset_to_canvas(overlay.offset_x, overlay.offset_y)
            self.canvas.coords(overlay.canvas_item, x, y)
        self.overlay_tree.set(
            overlay.identifier,
            "offset",
            self._format_short_vector(overlay.offset_x, overlay.offset_y),
        )
        if overlay is self.selected_overlay:
            self.selected_offset_text.set(
                self._format_vector(overlay.offset_x, overlay.offset_y)
            )
            self._draw_selection()
        self._restore_canvas_order()

    def _select_overlay(self, overlay: OverlayItem | None) -> None:
        self.selected_overlay = overlay
        if overlay is None:
            self.selected_offset_text.set("No overlay selected")
            self.overlay_tree.selection_remove(*self.overlay_tree.selection())
        else:
            self.selected_offset_text.set(
                self._format_vector(overlay.offset_x, overlay.offset_y)
            )
            self.overlay_tree.selection_set(overlay.identifier)
            self.overlay_tree.focus(overlay.identifier)
            self.overlay_tree.see(overlay.identifier)
        self._sync_resource_editor()
        self._draw_selection()

    def _sync_resource_editor(self) -> None:
        overlay = self.selected_overlay
        self.is_updating_resource_editor = True
        try:
            if overlay is not None and overlay.kind == "resource":
                self.element_type_text.set(overlay.element_type)
                self.resource_count_text.set(str(overlay.n_resources))
                self.element_type_input.configure(state="readonly")
                self.resource_count_input.configure(state="normal")
            else:
                self.element_type_text.set("—")
                self.resource_count_text.set("—")
                self.element_type_input.configure(state="disabled")
                self.resource_count_input.configure(state="disabled")
        finally:
            self.is_updating_resource_editor = False

    def _apply_resource_editor(self, _event: tk.Event | None = None) -> None:
        overlay = self.selected_overlay
        if (
            self.is_updating_resource_editor
            or overlay is None
            or overlay.kind != "resource"
        ):
            return

        element_type = self.element_type_text.get()
        if element_type not in ELEMENT_COLORS:
            return

        try:
            n_resources = int(self.resource_count_text.get())
        except ValueError:
            return
        if n_resources < 0:
            n_resources = 0
            self.resource_count_text.set("0")

        overlay.element_type = element_type
        overlay.n_resources = n_resources
        self._update_resource_visual(overlay)
        self._draw_selection()
        self.status_text.set(
            f"Updated ElementResource({element_type}, {n_resources})."
        )

    def _on_tree_selection(self, _event: tk.Event) -> None:
        selection = self.overlay_tree.selection()
        if not selection:
            self._select_overlay(None)
            return

        identifier = selection[0]
        overlay = next(
            (
                candidate
                for candidate in self.overlays
                if candidate.identifier == identifier
            ),
            None,
        )
        if overlay is not None and overlay is not self.selected_overlay:
            self.selected_overlay = overlay
            self.selected_offset_text.set(
                self._format_vector(overlay.offset_x, overlay.offset_y)
            )
            self._sync_resource_editor()
            self._draw_selection()

    def _draw_selection(self) -> None:
        self.canvas.delete("selection-marker")
        overlay = self.selected_overlay
        if overlay is None:
            return

        bounds = self.canvas.bbox(overlay.identifier)
        if bounds is None:
            return

        left, top, right, bottom = bounds
        self.canvas.create_rectangle(
            left - 2,
            top - 2,
            right + 2,
            bottom + 2,
            outline=SELECTION_COLOR,
            width=2,
            dash=(5, 3),
            tags=("selection-marker",),
        )
        self._restore_canvas_order()

    def _draw_locked_marker(self) -> None:
        self.canvas.delete("locked-marker")
        if self.locked_offset is None:
            return

        offset_x, offset_y = self.locked_offset
        x, y = self._offset_to_canvas(offset_x, offset_y)
        radius = 5
        self.canvas.create_oval(
            x - radius,
            y - radius,
            x + radius,
            y + radius,
            fill=LOCKED_COLOR,
            outline="#fff0d8",
            width=1,
            tags=("locked-marker",),
        )
        self.canvas.create_text(
            x + 9,
            y - 9,
            text=self._format_vector(offset_x, offset_y),
            fill=LOCKED_COLOR,
            anchor="sw",
            font=("Consolas", 9),
            tags=("locked-marker",),
        )
        self._restore_canvas_order()

    def remove_selected_overlay(self) -> None:
        overlay = self.selected_overlay
        if overlay is None:
            return

        self.canvas.delete(overlay.identifier)
        self.overlay_tree.delete(overlay.identifier)
        for canvas_item in overlay.canvas_items:
            self.overlay_by_canvas_item.pop(canvas_item, None)
        self.overlays.remove(overlay)
        self.dragged_overlay = None
        self._select_overlay(None)
        self.status_text.set(f"Removed {overlay.display_name}.")

    def _clear_overlays(self) -> None:
        for overlay in self.overlays:
            self.canvas.delete(overlay.identifier)
            if self.overlay_tree.exists(overlay.identifier):
                self.overlay_tree.delete(overlay.identifier)
        self.overlays.clear()
        self.overlay_by_canvas_item.clear()
        self.selected_overlay = None
        self.dragged_overlay = None
        self.selected_offset_text.set("No overlay selected")
        self._sync_resource_editor()
        self.canvas.delete("selection-marker")

    def copy_locked_offset(self) -> None:
        if self.locked_offset is None:
            self.status_text.set("No locked point to copy.")
            return
        self._copy_to_clipboard(self._format_vector(*self.locked_offset))
        self.status_text.set("Locked Vector2 copied.")

    def copy_selected_offset(self) -> None:
        overlay = self.selected_overlay
        if overlay is None:
            self.status_text.set("No overlay selected.")
            return
        self._copy_to_clipboard(
            self._format_vector(overlay.offset_x, overlay.offset_y)
        )
        self.status_text.set(f"{overlay.display_name} Vector2 copied.")

    def _copy_to_clipboard(self, value: str) -> None:
        self.root.clipboard_clear()
        self.root.clipboard_append(value)
        self.root.update_idletasks()

    def _canvas_to_offset(self, x: int, y: int) -> tuple[float, float]:
        extent_x, extent_y = self._normalization_extents()
        return (
            round((x - self.origin_x) / (extent_x * self.zoom), 4),
            round((self.origin_y - y) / (extent_y * self.zoom), 4),
        )

    @staticmethod
    def _format_component(value: float) -> str:
        if abs(value) < 0.00005:
            value = 0.0
        formatted = f"{value:.4f}".rstrip("0").rstrip(".")
        return f"{formatted}f"

    @classmethod
    def _format_vector(cls, x: float, y: float) -> str:
        return f"Vector2({cls._format_component(x)}, {cls._format_component(y)})"

    @staticmethod
    def _format_short_component(value: float) -> str:
        if abs(value) < 0.00005:
            value = 0.0
        return f"{value:.3f}".rstrip("0").rstrip(".")

    @classmethod
    def _format_short_vector(cls, x: float, y: float) -> str:
        return (
            f"({cls._format_short_component(x)}, "
            f"{cls._format_short_component(y)})"
        )


def enable_high_dpi_mode() -> None:
    try:
        ctypes.windll.shcore.SetProcessDpiAwareness(1)
    except (AttributeError, OSError):
        pass


def main() -> None:
    enable_high_dpi_mode()
    root = tk.Tk()
    IconTinker(root)
    root.mainloop()


if __name__ == "__main__":
    main()
