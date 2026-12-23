namespace ElfHelp.Application.Rendering
{
    // Blurs the picture a little at a time until a slow device keeps up. If that does not help, something else is holding
    // it back (such as a phone saving its battery), so the sharpness goes back and stays.
    public sealed class SharpnessKeeper : ISharpnessKeeper
    {
        public const double SmoothEnough = 45;
        public const double WorthwhileGain = 1.1;

        private static readonly IReadOnlyList<double> Steps = [1, 0.85, 0.7, 0.55];

        private int step;
        private bool wasSlow;
        private double? paceBeforeStep;
        private bool isSettled;

        public double Judge(double framesPerSecond)
        {
            if (!isSettled)
            {
                Consider(framesPerSecond);
            }

            return Steps[step];
        }

        public void StartAfresh()
        {
            wasSlow = false;
            paceBeforeStep = null;
        }

        private void Consider(double pace)
        {
            if (pace < paceBeforeStep * WorthwhileGain)
            {
                step--;
                isSettled = true;
                return;
            }

            paceBeforeStep = null;
            bool isSlow = pace < SmoothEnough;
            if (isSlow && wasSlow && step < Steps.Count - 1)
            {
                step++;
                paceBeforeStep = pace;
                isSlow = false;
            }

            wasSlow = isSlow;
        }
    }
}
