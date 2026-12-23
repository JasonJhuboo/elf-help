namespace ElfHelp.MusicBaker
{
    // LevelDb is the loudness of the stem relative to a lead at 0 dB, measured while the instrument is playing.
    public sealed record LayerSpec(
        string Instrument,
        double LevelDb,
        int Octave = 0,
        double Velocity = 1.0,
        Articulation Articulation = Articulation.Auto);
}
