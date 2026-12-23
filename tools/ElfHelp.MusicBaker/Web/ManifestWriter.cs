using System.Text.Encodings.Web;
using System.Text.Json;

namespace ElfHelp.MusicBaker
{
    // Keeps the site's manifest: freshly baked tracks replace their old entries, and tracks that were not baked stay as they are.
    public sealed class ManifestWriter
    {
        private const string FileName = "music-manifest.json";
        private const string UrlFolder = "audio/music";

        private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            NewLine = "\n",
        };

        private readonly string path;

        public ManifestWriter(string webFolder)
        {
            path = Path.Combine(webFolder, FileName);
        }

        public void Update(IReadOnlyList<TrackBakeResult> results, IReadOnlyList<Song> songOrder)
        {
            Dictionary<string, ManifestTrack> tracks = Existing().ToDictionary(track => track.Id, StringComparer.Ordinal);
            foreach (ManifestTrack track in results.Select(Track))
            {
                tracks[track.Id] = track;
            }

            List<ManifestTrack> ordered = songOrder.Where(song => tracks.ContainsKey(song.Id)).Select(song => tracks[song.Id]).ToList();
            File.WriteAllText(path, JsonSerializer.Serialize(new MusicManifest(ordered), Options) + "\n");
        }

        private IReadOnlyList<ManifestTrack> Existing() =>
            File.Exists(path)
                ? JsonSerializer.Deserialize<MusicManifest>(File.ReadAllText(path), Options)?.Tracks ?? Array.Empty<ManifestTrack>()
                : Array.Empty<ManifestTrack>();

        private static ManifestTrack Track(TrackBakeResult result)
        {
            int loopFrames = result.Master.Frames;
            return new ManifestTrack(
                result.Score.Id,
                result.Score.Title,
                Math.Round(loopFrames / (double)AudioMath.SampleRate, 6),
                AudioMath.SampleRate,
                WebFileWriter.PadFrames,
                WebFileWriter.PadFrames + loopFrames,
                loopFrames + 2 * WebFileWriter.PadFrames,
                result.Encoded.Select(FileEntry).ToList());
        }

        private static ManifestFile FileEntry(EncodedCheck check) =>
            new ManifestFile(check.Format, $"{UrlFolder}/{check.FileName}", WebEncoding.MimeOf(check.Format), check.Bytes);
    }
}
