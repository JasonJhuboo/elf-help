namespace ElfHelp.Application.Movement
{
    // Heading is in radians, zero facing the camera. Pace runs from 0 (still) to 1 (full speed).
    public sealed record ElfPose(double X, double Z, double Heading, double Pace);
}
