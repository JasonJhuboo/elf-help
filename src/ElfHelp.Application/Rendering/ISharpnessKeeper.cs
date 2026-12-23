namespace ElfHelp.Application.Rendering
{
    public interface ISharpnessKeeper
    {
        // The share of its usual sharpness the picture should have, from the frames a second it has just managed.
        double Judge(double framesPerSecond);

        // A new place may be easier or harder to draw, so what went before no longer counts.
        void StartAfresh();
    }
}
