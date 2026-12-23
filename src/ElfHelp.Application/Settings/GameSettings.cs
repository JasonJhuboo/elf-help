namespace ElfHelp.Application.Settings
{
    // Volumes run from 0 to 1; anything outside is pulled back in.
    public sealed record GameSettings
    {
        public const double DefaultMusicVolume = 0.6;
        public const double DefaultEffectsVolume = 0.8;

        private readonly double musicVolume = DefaultMusicVolume;
        private readonly double effectsVolume = DefaultEffectsVolume;

        public double MusicVolume
        {
            get => musicVolume;
            init => musicVolume = Safe(value, DefaultMusicVolume);
        }

        public double EffectsVolume
        {
            get => effectsVolume;
            init => effectsVolume = Safe(value, DefaultEffectsVolume);
        }

        public bool Muted { get; init; }

        private static double Safe(double volume, double fallback) => double.IsNaN(volume) ? fallback : Math.Clamp(volume, 0, 1);
    }
}
