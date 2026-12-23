namespace ElfHelp.Web.Interop
{
    // What the character viewer shows. Who is a name in wwwroot/js/cast.js, or Everyone; Angle is in radians.
    public sealed record CastChoice(string Who, string Mood, bool Walking, bool Turning, double Angle)
    {
        public const string Everyone = "Everyone";

        public static IReadOnlyList<string> People { get; } =
            [Everyone, "Pip", "Bramble", "Santa", "Mrs Claus", "Waddles", "Tansy", "Juniper", "Thistle", "Grub", "Nub", "Hoot", "Flurry"];

        public static IReadOnlyList<string> Moods { get; } = ["Neutral", "Happy", "Surprised", "Worried", "Thinking", "Sleepy"];
    }
}
