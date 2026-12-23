namespace ElfHelp.MusicBaker
{
    // An encoded web file decoded back and compared with the padded master. DelayFrames: how far the decoder shifted the
    // stream. SeamErrorDb: how much the audio around the loop start and around the loop end differ (they are the same
    // samples before encoding). JunctionStepRatio: the jump from loop end to loop start against the largest usual step.
    public sealed record EncodedCheck(
        string Format,
        string FileName,
        long Bytes,
        double KilobitsPerSecond,
        int DecodedFrames,
        int ExpectedFrames,
        int DelayFrames,
        double SeamErrorDb,
        double JunctionStepRatio,
        double DecodedTruePeakDbtp);
}
