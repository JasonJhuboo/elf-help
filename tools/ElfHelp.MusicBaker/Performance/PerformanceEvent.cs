namespace ElfHelp.MusicBaker
{
    // One MIDI event of a performed layer, in seconds from the loop start (may be slightly negative after humanising).
    // NoteOn/NoteOff: Data1 is the key and Data2 the velocity; Control: Data1 is the controller and Data2 its value.
    public sealed record PerformanceEvent(double Seconds, PerformanceEventKind Kind, int Data1, int Data2);
}
