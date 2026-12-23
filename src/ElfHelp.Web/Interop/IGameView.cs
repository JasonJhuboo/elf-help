using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Play;
using Microsoft.AspNetCore.Components;

namespace ElfHelp.Web.Interop
{
    public enum ViewMode
    {
        Menu,
        Dress,
        Walk,
        Talk,
        Busy,
    }

    public interface IGameView : IAsyncDisposable
    {
        Task StartAsync(ElementReference canvas, ElementReference touchStick, GameLoop loop);

        // Fades to dark. Follow with EnterAreaAsync.
        Task LeaveAreaAsync();

        Task EnterAreaAsync(AreaView area, ElfView elf);

        // Swaps the scenery without a fade, for things that move while people talk. Nobody else moves.
        Task ChangeSceneryAsync(AreaView area);

        Task DressAsync(ElfView elf);

        // The elf can only be walked about in Walk mode.
        Task SetModeAsync(ViewMode mode);

        Task MarkAsync(Surroundings surroundings);

        // What the elf turns to while talking.
        Task LookAtAsync(Spot spot);

        Task SpeakAsync(DialogueView line);
    }
}
