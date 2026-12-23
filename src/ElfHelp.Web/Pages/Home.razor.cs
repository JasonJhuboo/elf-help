using ElfHelp.Application.Areas;
using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Play;
using ElfHelp.Application.Settings;
using ElfHelp.Domain;
using ElfHelp.Domain.Puzzles;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using ElfHelp.Web.Interop;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace ElfHelp.Web.Pages
{
    // Moves the player between the menus, walking about, talking and puzzles. The story's rules are in IStoryPlayer.
    public sealed partial class Home : ComponentBase, IAsyncDisposable
    {
        private ElementReference canvas;
        private ElementReference touchStick;
        private Screen screen = Screen.Title;
        private Screen beforeSettings = Screen.Menu;
        private GameSettings settings = new GameSettings();
        private bool canContinue;
        private IConversationSession? conversation;
        private IPuzzle? puzzle;
        private Chapter? finished;
        private bool hasNextChapter;
        private IReadOnlyList<string> gains = [];

        [Inject]
        private GameLoop Loop { get; set; } = null!;

        [Inject]
        private IVisitPlanner Visits { get; set; } = null!;

        [Inject]
        private IWorldGuide World { get; set; } = null!;

        [Inject]
        private IPlaceCatalogue Places { get; set; } = null!;

        [Inject]
        private IStoryPlayer Story { get; set; } = null!;

        [Inject]
        private ISettingsService SettingsService { get; set; } = null!;

        [Inject]
        private IGameView View { get; set; } = null!;

        [Inject]
        private IGameAudio Audio { get; set; } = null!;

        [Inject]
        private IJSRuntime JavaScript { get; set; } = null!;

        public ValueTask DisposeAsync() => View.DisposeAsync();

        protected override async Task OnInitializedAsync()
        {
            settings = await SettingsService.LoadAsync();
            canContinue = await Story.CanContinueAsync();
            await Audio.StartAsync(settings);
            await Audio.PlayMusicAsync(Tunes.Menu);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                Loop.ReachChanged += () => _ = InvokeAsync(StateHasChanged);
                await View.StartAsync(canvas, touchStick, Loop);
                await EnterAreaAsync(AreaIds.Square);
                await using IJSObjectReference menus = await JavaScript.InvokeAsync<IJSObjectReference>("import", "./js/menus.js");
                await menus.InvokeVoidAsync("start");
            }
        }

        private static ViewMode ModeOf(Screen screen) => screen switch
        {
            Screen.Title or Screen.Menu => ViewMode.Menu,
            Screen.NewGame => ViewMode.Dress,
            Screen.Walking => ViewMode.Walk,
            Screen.Talking => ViewMode.Talk,
            _ => ViewMode.Busy,
        };

        private SoundEffect SoundOf(Screen next) => next switch
        {
            Screen.Clues => SoundEffect.Page,
            Screen.ChapterEnd => hasNextChapter ? SoundEffect.ChapterEnd : SoundEffect.Fanfare,
            _ => SoundEffect.Tap,
        };

        private async Task ShowAsync(Screen next)
        {
            screen = next;
            gains = next == Screen.Walking ? gains : [];
            await Audio.PlayAsync(SoundOf(next));
            await Audio.DuckMusicAsync(next == Screen.Talking || (next == Screen.Puzzle && puzzle is MelodyPuzzle));
            await View.SetModeAsync(ModeOf(next == Screen.Settings ? beforeSettings : next));
        }

        private Task OpenSettingsAsync()
        {
            beforeSettings = screen;
            return ShowAsync(Screen.Settings);
        }

        private async Task ChangeSettingsAsync(GameSettings changed)
        {
            settings = changed;
            await Audio.SetVolumesAsync(settings);
            await SettingsService.SaveAsync(settings);
        }

        private Task TryOnAsync(Outfit outfit) => View.DressAsync(new ElfView(outfit.ToString(), false, false));

        private async Task LeaveNewGameAsync()
        {
            await View.DressAsync(ElfView.From(Story.State));
            await ShowAsync(Screen.Menu);
        }

        private async Task BeginAsync((string Name, Outfit Outfit) elf)
        {
            await Story.StartNewAsync(elf.Name, elf.Outfit);
            await EnterStoryAsync();
        }

        private async Task ContinueAsync()
        {
            if (await Story.ContinueAsync())
            {
                await EnterStoryAsync();
            }
        }

        // Starts wherever the next step of the story is, or back at the fireworks once it is all over.
        private async Task EnterStoryAsync()
        {
            canContinue = true;
            await EnterAreaAsync(Story.Objective is { } objective ? Places.Find(objective.TargetId).AreaId : RestingPlace);
            await OpenChapterAsync();
        }

        private string RestingPlace => Story.HasNextChapter ? AreaIds.Square : AreaIds.Council;

        private async Task StartNextChapterAsync()
        {
            await Story.StartNextChapterAsync();
            await OpenChapterAsync();
        }

        private async Task OpenChapterAsync()
        {
            await Audio.PlayMusicAsync(Tunes.ForChapter(Story.Chapter.Number));
            gains = [$"Chapter {Story.Chapter.Number}: {Story.Chapter.Title}"];
            await FollowStoryAsync();
        }

        private async Task BackToMenuAsync()
        {
            await Audio.PlayMusicAsync(Tunes.Menu);
            await ShowAsync(Screen.Menu);
            await EnterAreaAsync(AreaIds.Square);
        }

        private async Task EnterAreaAsync(string areaId, GroundVector? arrival = null)
        {
            await View.LeaveAreaAsync();
            Loop.Visit = Visits.Plan(areaId, arrival, Story.State);
            await LookAroundAsync();
            await View.EnterAreaAsync(AreaView.From(Loop.Visit.Area), ElfView.From(Story.State));
        }

        // Goes back to walking with the star over whatever comes next, or ends the chapter.
        private async Task FollowStoryAsync()
        {
            await LookAroundAsync();
            if (Story.Objective is null)
            {
                await EndChapterAsync();
            }
            else
            {
                await ShowAsync(Screen.Walking);
            }
        }

        // Remembers which chapter ended, because the story moves on while the panel is still on the screen.
        private Task EndChapterAsync()
        {
            (finished, hasNextChapter) = (Story.Chapter, Story.HasNextChapter);
            return ShowAsync(Screen.ChapterEnd);
        }

        private async Task LookAroundAsync()
        {
            if (Loop.Visit is { } visit)
            {
                Surroundings around = World.LookAround(visit.Area.Id, Story.State, Story.Objective);
                visit.Watch(around.Interactions);
                await View.MarkAsync(around);
            }
        }

        private Task ActAsync()
        {
            gains = [];
            return Loop.Visit?.Current is { } interaction ? ActOnAsync(interaction) : Task.CompletedTask;
        }

        private Task ActOnAsync(Interaction interaction) => interaction.Kind switch
        {
            InteractionKind.Exit => GoThroughAsync(interaction.TargetId),
            InteractionKind.Discovery => TalkAsync(Story.StartDiscovery(interaction.TargetId), interaction.Spot),
            _ when Story.Objective?.Kind == ObjectiveKind.Puzzle => OpenPuzzleAsync(),
            _ => TalkAsync(Story.StartConversation(), interaction.Spot),
        };

        private async Task GoThroughAsync(string toAreaId)
        {
            GroundVector arrival = Loop.Visit!.Area.Exits.Single(exit => exit.ToAreaId == toAreaId).Arrival;
            await Audio.PlayAsync(SoundEffect.Travel);
            await View.SetModeAsync(ViewMode.Busy);
            await EnterAreaAsync(toAreaId, arrival);
            await ShowAsync(Screen.Walking);
        }

        private Task OpenPuzzleAsync()
        {
            puzzle = Story.StartPuzzle();
            return ShowAsync(Screen.Puzzle);
        }

        private async Task TalkAsync(IConversationSession talk, Spot spot)
        {
            conversation = talk;
            await View.LookAtAsync(spot);
            await ShowAsync(Screen.Talking);
            await SayLineAsync();
        }

        private Task NextLineAsync()
        {
            conversation?.Advance();
            return SayLineAsync();
        }

        private Task ChooseAsync(int index)
        {
            conversation?.Choose(index);
            return SayLineAsync();
        }

        private async Task SayLineAsync()
        {
            if (conversation?.Current is { } line)
            {
                await ShowWhatMovedAsync(conversation.State);
                await View.SpeakAsync(line);
                await Audio.MumbleAsync(line);
            }
            else if (conversation is not null)
            {
                await CelebrateAsync(await Story.FinishConversationAsync(conversation));
            }
        }

        private async Task ShowWhatMovedAsync(StoryState state)
        {
            if (Loop.Visit is { } visit)
            {
                await View.ChangeSceneryAsync(AreaView.From(Visits.Plan(visit.Area.Id, visit.ElfPosition, state).Area));
            }
        }

        private async Task FinishPuzzleAsync()
        {
            if (puzzle is not null)
            {
                await CelebrateAsync(await Story.FinishPuzzleAsync(puzzle));
            }
        }

        private async Task CelebrateAsync(IReadOnlyList<string> gained)
        {
            gains = gained;
            await RefreshElvesAndFriendsAsync();
            await FollowStoryAsync();
            if (gains.Count > 0)
            {
                await Audio.PlayAsync(SoundEffect.Clue);
            }
        }

        // A friend who has just joined, or a new lantern, changes who is standing where.
        private async Task RefreshElvesAndFriendsAsync()
        {
            await View.DressAsync(ElfView.From(Story.State));
            if (Loop.Visit is { } visit && !Visits.Plan(visit.Area.Id, visit.ElfPosition, Story.State).Area.Props.SequenceEqual(visit.Area.Props))
            {
                await EnterAreaAsync(visit.Area.Id, visit.ElfPosition);
            }
        }
    }
}
