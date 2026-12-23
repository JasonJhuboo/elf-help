using System.Diagnostics;

namespace ElfHelp.MusicBaker
{
    // Runs ffmpeg in a throwaway container with no network, no image pulls and only the work folder mounted.
    public sealed class DockerFfmpegCodec : IAudioCodec
    {
        private const string Image = "lscr.io/linuxserver/ffmpeg:latest";
        private const string MountPoint = "/bake";
        private const string DecodedFileName = "decoded.raw";

        private static readonly string[] QuietOverwrite = { "-hide_banner", "-loglevel", "error", "-y" };
        private static readonly string[] Reproducible = { "-map_metadata", "-1", "-fflags", "+bitexact", "-flags:a", "+bitexact" };

        private readonly string workFolder;

        public DockerFfmpegCodec(string workFolder)
        {
            this.workFolder = workFolder;
        }

        public string Version() => Run(new[] { "-hide_banner", "-version" }).Split('\n')[0].Trim();

        public void Encode(WebEncoding encoding, string sourceFileName, string encodedFileName) =>
            Run(QuietOverwrite.Concat(new[] { "-i", Mounted(sourceFileName) }).Concat(Reproducible).Concat(encoding.CodecArguments).Append(Mounted(encodedFileName)));

        public short[] DecodeToPcm16(string encodedFileName)
        {
            string sampleRate = AudioMath.SampleRate.ToString(System.Globalization.CultureInfo.InvariantCulture);
            Run(QuietOverwrite.Concat(new[] { "-i", Mounted(encodedFileName), "-f", "s16le", "-ac", "2", "-ar", sampleRate, Mounted(DecodedFileName) }));
            string decodedPath = Path.Combine(workFolder, DecodedFileName);
            short[] samples = WavFile.ReadRawPcm16(File.ReadAllBytes(decodedPath));
            File.Delete(decodedPath);
            return samples;
        }

        private static string Mounted(string fileName) => $"{MountPoint}/{fileName}";

        private string Run(IEnumerable<string> ffmpegArguments)
        {
            using Process process = Process.Start(StartInfo(ffmpegArguments)) ?? throw new InvalidOperationException("Could not start docker.");
            Task<string> output = process.StandardOutput.ReadToEndAsync();
            Task<string> error = process.StandardError.ReadToEndAsync();
            process.WaitForExit();
            return process.ExitCode == 0 ? output.Result : throw new InvalidOperationException($"ffmpeg in docker failed ({process.ExitCode}): {error.Result}");
        }

        private ProcessStartInfo StartInfo(IEnumerable<string> ffmpegArguments)
        {
            ProcessStartInfo start = new ProcessStartInfo("docker")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            string[] container = { "run", "--rm", "--pull", "never", "--network", "none", "-v", $"{workFolder}:{MountPoint}", "--entrypoint", "ffmpeg", Image };
            foreach (string argument in container.Concat(ffmpegArguments))
            {
                start.ArgumentList.Add(argument);
            }

            return start;
        }
    }
}
