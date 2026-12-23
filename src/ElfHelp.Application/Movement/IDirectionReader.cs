using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    public interface IDirectionReader
    {
        GroundVector Read(FrameInput input);
    }
}
