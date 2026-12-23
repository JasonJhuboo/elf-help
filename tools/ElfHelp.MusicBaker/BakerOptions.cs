namespace ElfHelp.MusicBaker
{
    // TrackIds names the songs to bake; when it is empty every song is baked.
    public sealed record BakerOptions(string SoundFontPath, string WorkFolder, string WebFolder, IReadOnlyList<string> TrackIds)
    {
        public const string Usage = "Usage, from inside the repository: ElfHelp.MusicBaker --soundfont <GeneralUser-GS.sf2> [--tracks <id,id>] [--out <work folder>] [--web <site music folder>]";

        public static BakerOptions Parse(IReadOnlyList<string> arguments, string repositoryRoot)
        {
            Dictionary<string, string> values = ReadPairs(arguments);
            string soundFont = values.GetValueOrDefault("--soundfont") ?? throw new ArgumentException("--soundfont is required.");
            string work = values.GetValueOrDefault("--out") ?? Path.Combine(repositoryRoot, "tools", "ElfHelp.MusicBaker", "out");
            string web = values.GetValueOrDefault("--web") ?? Path.Combine(repositoryRoot, "src", "ElfHelp.Web", "wwwroot", "audio", "music");
            string[] tracks = (values.GetValueOrDefault("--tracks") ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            return File.Exists(soundFont)
                ? new BakerOptions(Path.GetFullPath(soundFont), Path.GetFullPath(work), Path.GetFullPath(web), tracks)
                : throw new ArgumentException($"SoundFont not found: {soundFont}");
        }

        private static Dictionary<string, string> ReadPairs(IReadOnlyList<string> arguments)
        {
            if (arguments.Count % 2 != 0)
            {
                throw new ArgumentException("Every option needs a value.");
            }

            return arguments.Chunk(2).ToDictionary(pair => pair[0], pair => pair[1], StringComparer.Ordinal);
        }
    }
}
