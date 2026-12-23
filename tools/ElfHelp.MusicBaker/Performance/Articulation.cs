namespace ElfHelp.MusicBaker
{
    // How long a note is held relative to its written length. Auto picks one from the family, the role and the note.
    public enum Articulation
    {
        Auto,
        Legato,
        Normal,
        Detached,
        Staccato,
        Ring,
    }
}
