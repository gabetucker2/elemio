# elem.io

## Links
Technical:
* MONOGAME: https://docs.monogame.net/articles/tutorials/building_2d_games/index.html
Inspiration:
* diep.io build paths: https://diepio.fandom.com/wiki/Tiers
* Nova Drift: https://nova-drift.fandom.com/wiki/Category:General
* Magicka 1: https://magicka.fandom.com/wiki/Magicks_(Magicka_1)
* Magicka 2: https://magicka.fandom.com/wiki/Magicks_(Magicka_2)
* Subterfuge: https://subterfuge.fandom.com/wiki/Subterfuge_Game_Wikia
Images:
* Classical elements: https://en.wikipedia.org/wiki/Classical_element
** Logo: https://en.wikipedia.org/wiki/Classical_element#/media/File:AMA_Symbol_of_Meetei_Sanamahism.jpg

## TODO
* Figure out server/client allocation of responsibilities and handling
* c1 = new(Coord_Space, _v1); - Make it so all structs have functions for setting (and implicit updating), rather than equals sign
* Add 3rd dimension coordinates, easy conversion into and from 1 and 2, try to keep X/Y separated from Z largely, effectively Z is Z-index in more compact form

## AI disclosure:
AI was only used for:
* Low-level systems programming, e.g., to fix compatibility issues that have less to do with the actual game than getting the code set up properly on various types of machines.
* To accelerate debugging.
