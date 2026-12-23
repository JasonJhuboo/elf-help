namespace ElfHelp.Domain
{
    public interface IWalkableArea
    {
        GroundVector KeepClear(GroundVector position, double walkerRadius);
    }
}
