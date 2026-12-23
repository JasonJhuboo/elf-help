using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    // Turns keys, touch stick and gamepad into one direction: whichever is pushed furthest wins.
    public sealed class DirectionReader : IDirectionReader
    {
        public const double DeadZone = 0.2;

        public GroundVector Read(FrameInput input)
        {
            GroundVector[] controls = [input.Keyboard, input.TouchStick, input.Gamepad];
            GroundVector strongest = controls.MaxBy(control => control.Length);
            return WithoutDeadZone(strongest.LimitedTo(1));
        }

        private static GroundVector WithoutDeadZone(GroundVector direction)
        {
            if (direction.Length <= DeadZone)
            {
                return GroundVector.Zero;
            }

            double pace = (direction.Length - DeadZone) / (1 - DeadZone);
            return direction.DirectionOr(GroundVector.Zero) * pace;
        }
    }
}
