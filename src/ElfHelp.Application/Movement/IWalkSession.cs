namespace ElfHelp.Application.Movement
{
    public interface IWalkSession
    {
        ElfPose Advance(FrameInput input);
    }
}
