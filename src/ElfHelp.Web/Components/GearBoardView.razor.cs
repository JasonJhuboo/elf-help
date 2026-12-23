using System.Globalization;
using ElfHelp.Domain.Puzzles;
using Microsoft.AspNetCore.Components;

namespace ElfHelp.Web.Components
{
    public sealed partial class GearBoardView : ComponentBase
    {
        private const double Left = -2.6;
        private const double Top = -7.3;
        private const double Width = 17.2;
        private const double Height = 10.8;

        private GearSize chosen = GearSize.Small;

        [Parameter, EditorRequired]
        public GearPuzzle Puzzle { get; set; } = null!;

        [Parameter]
        public EventCallback OnMoved { get; set; }

        private static string ViewBox => string.Create(CultureInfo.InvariantCulture, $"{Left} {Top} {Width} {Height}");

        private GearBoard Board => Puzzle.Board;

        private static string ColourOf(GearSize size) => size switch
        {
            GearSize.Small => "#f2b632",
            GearSize.Medium => "#7db7e8",
            _ => "#d98ac0",
        };

        private static string PlaceOf(Peg peg) => string.Create(
            CultureInfo.InvariantCulture,
            $"left: {(peg.X - Left) / Width * 100:0.##}%; top: {(peg.Y - Top) / Height * 100:0.##}%");

        private PlacedGear? GearOn(Peg peg) => Puzzle.PlacedGears.SingleOrDefault(gear => gear.Peg.Id == peg.Id);

        private string Describe(Peg peg) =>
            GearOn(peg) is { } gear ? $"Peg {peg.Id}, {gear.Size} gear. Press to take it off." : $"Peg {peg.Id}, empty. Press to put the {chosen} gear on.";

        private Task UsePegAsync(Peg peg)
        {
            if (GearOn(peg) is null)
            {
                Puzzle.Place(peg.Id, chosen);
            }
            else
            {
                Puzzle.Remove(peg.Id);
            }

            return OnMoved.InvokeAsync();
        }
    }
}
