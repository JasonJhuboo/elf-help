using System.Buffers.Binary;
using System.Text;

namespace ElfHelp.MusicBaker
{
    // 16-bit PCM WAV files (the CD format: 44.1 kHz, stereo, interleaved little-endian samples).
    public static class WavFile
    {
        public static void Write(string path, short[] interleaved, int channels, int sampleRate)
        {
            int dataBytes = interleaved.Length * 2;
            byte[] file = new byte[44 + dataBytes];
            Encoding.ASCII.GetBytes("RIFF").CopyTo(file, 0);
            BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(4), 36 + dataBytes);
            Encoding.ASCII.GetBytes("WAVEfmt ").CopyTo(file, 8);
            BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(16), 16);
            BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(20), 1);
            BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(22), (short)channels);
            BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(24), sampleRate);
            BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(28), sampleRate * channels * 2);
            BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(32), (short)(channels * 2));
            BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(34), 16);
            Encoding.ASCII.GetBytes("data").CopyTo(file, 36);
            BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(40), dataBytes);
            for (int index = 0; index < interleaved.Length; index++)
            {
                BinaryPrimitives.WriteInt16LittleEndian(file.AsSpan(44 + index * 2), interleaved[index]);
            }

            File.WriteAllBytes(path, file);
        }

        // Raw interleaved 16-bit little-endian samples (what ffmpeg writes with -f s16le).
        public static short[] ReadRawPcm16(byte[] bytes)
        {
            short[] samples = new short[bytes.Length / 2];
            for (int index = 0; index < samples.Length; index++)
            {
                samples[index] = BinaryPrimitives.ReadInt16LittleEndian(bytes.AsSpan(index * 2));
            }

            return samples;
        }

        // The circular padding the web files carry: the last `pad` frames of the loop, the loop, then its first `pad`
        // frames. A decoder that shifts the stream by up to `pad` frames still loops seamlessly between pad and pad + loop.
        public static short[] CircularPad(short[] loopInterleaved, int pad)
        {
            int frames = loopInterleaved.Length / 2;
            short[] padded = new short[(frames + 2 * pad) * 2];
            for (int frame = 0; frame < frames + 2 * pad; frame++)
            {
                int source = ((frame - pad) % frames + frames) % frames;
                padded[2 * frame] = loopInterleaved[2 * source];
                padded[2 * frame + 1] = loopInterleaved[2 * source + 1];
            }

            return padded;
        }
    }
}
