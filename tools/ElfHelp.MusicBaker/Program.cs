using ElfHelp.MusicBaker;
using MeltySynth;

// Exit code 0 when every check passes, 1 when a check fails, 2 on bad arguments.
BakerOptions options;
IReadOnlyList<Song> songs;
try
{
    options = BakerOptions.Parse(args, RepositoryRoot.Find());
    songs = SongCatalog.Select(options.TrackIds);
}
catch (ArgumentException exception)
{
    Console.Error.WriteLine(exception.Message);
    Console.Error.WriteLine(BakerOptions.Usage);
    return 2;
}

Directory.CreateDirectory(options.WorkFolder);
Directory.CreateDirectory(options.WebFolder);

IAudioCodec codec = new DockerFfmpegCodec(options.WorkFolder);
Console.WriteLine(codec.Version());

StemRenderer renderer = new StemRenderer(new SoundFont(options.SoundFontPath));
TrackBaker baker = new TrackBaker(new TrackMixer(renderer), new WebFileWriter(codec, options.WorkFolder, options.WebFolder));
List<TrackBakeResult> results = songs.Select(baker.Bake).ToList();

new ManifestWriter(options.WebFolder).Update(results, SongCatalog.All);
results.ForEach(result => Console.WriteLine(ReportWriter.Write(result)));
return results.All(result => result.Problems.Count == 0) ? 0 : 1;
