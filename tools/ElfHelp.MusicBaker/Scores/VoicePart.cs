namespace ElfHelp.MusicBaker
{
    // One line of the score and who plays it: the first layer plays the written notes, the others double it in octaves.
    public sealed record VoicePart(string Name, VoiceRole Role, params LayerSpec[] Layers);
}
