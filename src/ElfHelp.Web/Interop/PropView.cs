using ElfHelp.Domain;

namespace ElfHelp.Web.Interop
{
    // A prop as the renderer receives it. Kind matches a builder name in wwwroot/js/scenery.js.
    public sealed record PropView(string Kind, double X, double Z, double TurnDegrees, double Scale)
    {
        public static PropView From(Prop prop) =>
            new PropView(prop.Kind.ToString(), prop.Position.X, prop.Position.Z, prop.TurnDegrees, prop.Scale);
    }
}
