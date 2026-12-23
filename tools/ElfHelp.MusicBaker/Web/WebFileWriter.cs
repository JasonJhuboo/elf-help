namespace ElfHelp.MusicBaker
{
    // Pads the loop with its own end and beginning (so a decoder's delay cannot break the join), encodes it to every web
    // format, decodes each file back to measure it, and copies the results to the site.
    public sealed class WebFileWriter
    {
        // 186 ms, far more than any codec delay.
        public const int PadFrames = 8192;

        private readonly IAudioCodec codec;
        private readonly string workFolder;
        private readonly string webFolder;

        public WebFileWriter(IAudioCodec codec, string workFolder, string webFolder)
        {
            this.codec = codec;
            this.workFolder = workFolder;
            this.webFolder = webFolder;
        }

        public IReadOnlyList<EncodedCheck> Write(string trackId, MasterResult master)
        {
            short[] padded = WavFile.CircularPad(master.Interleaved, PadFrames);
            string sourceName = $"{trackId}.padded.wav";
            WavFile.Write(Path.Combine(workFolder, sourceName), padded, 2, AudioMath.SampleRate);
            return WebEncoding.All.Select(encoding => WriteOne(encoding, trackId, sourceName, padded, master.Frames)).ToList();
        }

        private EncodedCheck WriteOne(WebEncoding encoding, string trackId, string sourceName, short[] padded, int loopFrames)
        {
            string fileName = encoding.FileName(trackId);
            string encodedPath = Path.Combine(workFolder, fileName);
            codec.Encode(encoding, sourceName, fileName);
            EncodedCheck check = DecodeChecker.Check(encoding.Format, encodedPath, padded, codec.DecodeToPcm16(fileName), PadFrames, loopFrames);
            File.Copy(encodedPath, Path.Combine(webFolder, fileName), true);
            return check;
        }
    }
}
