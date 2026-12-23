using ElfHelp.Application.Movement;
using ElfHelp.Application.Play;
using ElfHelp.Application.Rendering;
using Microsoft.JSInterop;

namespace ElfHelp.Web.Interop
{
    // The browser's frame loop calls this once a frame: controls in, everybody's new poses out.
    public sealed class GameLoop
    {
        private readonly ISharpnessKeeper sharpness;
        private Visit? visit;

        public GameLoop(ISharpnessKeeper sharpness)
        {
            this.sharpness = sharpness;
        }

        public Visit? Visit
        {
            get => visit;
            set
            {
                visit = value;
                sharpness.StartAfresh();
            }
        }

        // Something has just come into reach, or gone out of it.
        public event Action? ReachChanged;

        [JSInvokable]
        public FramePose? Advance(FrameInput input)
        {
            if (Visit is null)
            {
                return null;
            }

            if (Visit.Advance(input, out FramePose pose))
            {
                ReachChanged?.Invoke();
            }

            return pose;
        }

        // Told how smoothly the game is running every few seconds, answers how sharp the picture should be.
        [JSInvokable]
        public double JudgePace(double framesPerSecond) => sharpness.Judge(framesPerSecond);
    }
}
