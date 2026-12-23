namespace ElfHelp.MusicBaker
{
    public static class AudioMath
    {
        public const int SampleRate = 44100;

        public static double DbToGain(double db) => Math.Pow(10, db / 20);

        public static double GainToDb(double gain) => gain <= 1e-12 ? -240 : 20 * Math.Log10(gain);
    }
}
