namespace ElfHelp.MusicBaker
{
    // One loop of stereo audio in double precision (full scale = 1.0). Index Length wraps back to 0: every processor
    // that works on a loop treats it as circular, so the end flows into the start without a seam.
    public sealed class StereoLoop
    {
        public StereoLoop(int length)
        {
            Left = new double[length];
            Right = new double[length];
        }

        public StereoLoop(double[] left, double[] right)
        {
            if (left.Length != right.Length)
            {
                throw new ArgumentException("Both channels must be the same length.", nameof(right));
            }

            Left = left;
            Right = right;
        }

        public double[] Left { get; }

        public double[] Right { get; }

        public int Length => Left.Length;

        public void Scale(double gain)
        {
            for (int index = 0; index < Length; index++)
            {
                Left[index] *= gain;
                Right[index] *= gain;
            }
        }
    }
}
