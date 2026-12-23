namespace ElfHelp.MusicBaker
{
    // The rooms the arrangements are played in, for HallReverb: decay time, pre-delay, high-frequency damping (the
    // absorption that makes a hall sound warm rather than metallic), room size and wet level.
    public sealed record HallPreset(string Name, double Rt60Seconds, double PreDelayMs, double DampingHz, double SizeScale, double WetDb)
    {
        public const string Concert = "concert";
        public const string Chamber = "chamber";

        public static HallPreset Get(string name) => name switch
        {
            Chamber => new HallPreset(Chamber, 1.5, 14, 7000, 0.75, -11),
            Concert => new HallPreset(Concert, 2.3, 24, 5600, 1.1, -9.5),
            _ => throw new InvalidOperationException($"Unknown hall '{name}'."),
        };
    }
}
