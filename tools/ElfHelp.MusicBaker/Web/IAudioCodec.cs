namespace ElfHelp.MusicBaker
{
    // Encodes and decodes files that sit in the codec's own work folder.
    public interface IAudioCodec
    {
        string Version();

        void Encode(WebEncoding encoding, string sourceFileName, string encodedFileName);

        short[] DecodeToPcm16(string encodedFileName);
    }
}
