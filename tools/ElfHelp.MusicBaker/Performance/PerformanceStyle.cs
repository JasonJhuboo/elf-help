namespace ElfHelp.MusicBaker
{
    // How firmly and how loosely each role plays.
    public static class PerformanceStyle
    {
        public static double Velocity(VoiceRole role) => role switch
        {
            VoiceRole.Lead => 86,
            VoiceRole.Harmony => 64,
            VoiceRole.Arpeggio => 70,
            VoiceRole.Pad => 58,
            VoiceRole.Bass => 76,
            _ => 80,
        };

        public static double TimingSpreadMilliseconds(VoiceRole role) => role switch
        {
            VoiceRole.Lead => 6,
            VoiceRole.Pad => 6,
            VoiceRole.Harmony => 5,
            VoiceRole.Percussion => 3,
            _ => 4,
        };

        public static Articulation Resolve(Articulation requested, Instrument instrument, VoiceRole role, double seconds)
        {
            if (requested != Articulation.Auto)
            {
                return requested;
            }

            if (!instrument.Sustains)
            {
                return Articulation.Ring;
            }

            bool isShort = seconds < 0.25;
            return role switch
            {
                VoiceRole.Bass => isShort ? Articulation.Detached : Articulation.Normal,
                VoiceRole.Lead or VoiceRole.Pad => Articulation.Legato,
                _ => isShort ? Articulation.Detached : Articulation.Legato,
            };
        }

        public static double HeldSeconds(Articulation articulation, Instrument instrument, double seconds) => articulation switch
        {
            Articulation.Legato => seconds + Math.Min(0.035, 0.3 * seconds),
            Articulation.Normal => seconds * 0.9,
            Articulation.Detached => seconds * 0.7,
            Articulation.Staccato => Math.Min(seconds * 0.5, 0.16),
            _ => Math.Max(seconds, instrument.RingSeconds),
        };
    }
}
