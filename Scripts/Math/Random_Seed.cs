namespace elemio;

internal static class Random_Seed {
    internal static uint Derive(
        uint stream,
        int x,
        int y) {

        unchecked {
            uint hash = (uint)Server_Settings.random_seed;
            hash = Mix(hash ^ stream);
            hash = Mix(hash ^ (uint)x);
            hash = Mix(hash ^ (uint)y);
            return hash;
        }
    }

    internal static int DeriveInt(
        uint stream,
        int x,
        int y) =>
        unchecked((int)Derive(stream, x, y));

    private static uint Mix(uint value) {
        unchecked {
            value ^= value >> 16;
            value *= 0x7FEB352Du;
            value ^= value >> 15;
            value *= 0x846CA68Bu;
            value ^= value >> 16;
            return value;
        }
    }
}
