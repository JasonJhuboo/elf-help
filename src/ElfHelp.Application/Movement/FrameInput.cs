using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    // What every control reports for one frame. WalkTarget is the ground point last tapped or clicked, if any.
    public sealed record FrameInput(
        double ElapsedSeconds,
        GroundVector Keyboard,
        GroundVector TouchStick,
        GroundVector Gamepad,
        GroundVector? WalkTarget);
}
