namespace ElfHelp.MusicBaker
{
    public sealed record WebEncoding(string Format, string Mime, IReadOnlyList<string> CodecArguments)
    {
        // Opus is the main format; MP3 serves browsers without it.
        public static IReadOnlyList<WebEncoding> All { get; } = new[]
        {
            new WebEncoding("opus", "audio/ogg; codecs=opus", new[] { "-c:a", "libopus", "-b:a", "96k", "-vbr", "on", "-compression_level", "10", "-application", "audio" }),
            new WebEncoding("mp3", "audio/mpeg", new[] { "-c:a", "libmp3lame", "-b:a", "128k", "-id3v2_version", "0", "-write_id3v1", "0" }),
        };

        public static string MimeOf(string format) => All.Single(encoding => encoding.Format == format).Mime;

        public string FileName(string trackId) => $"{trackId}.{Format}";
    }
}
