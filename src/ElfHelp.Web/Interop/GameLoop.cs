using ElfHelp.Application.Movement;
using ElfHelp.Application.Play;
using Microsoft.JSInterop;

namespace ElfHelp.Web.Interop
{
    // The browser's frame loop calls this once a frame: controls in, everybody's new poses out.
    public sealed class GameLoop
    {
        public Visit? Visit { get; set; }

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
    }
}
