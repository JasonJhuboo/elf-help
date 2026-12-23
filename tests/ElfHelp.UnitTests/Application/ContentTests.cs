using ElfHelp.Application.Clues;
using ElfHelp.Application.Content;
using ElfHelp.Application.Dialogue;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Puzzles;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;

namespace ElfHelp.UnitTests.Application
{
    public sealed class ContentTests
    {
        private const int LongestText = 90;

        private static readonly StoryState Everything = new StoryState { Chapter = 7, Abilities = [Ability.Lantern, Ability.IceSkates, Ability.FairyDust, Ability.SnowGlobe], Companions = ["bramble", "waddles", "tansy"] };

        private static readonly Conversation[] Conversations =
        [
            .. new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 }.SelectMany(number => new ChapterCatalogue().Find(number)!.Conversations),
            .. new DiscoveryCatalogue().Available(Everything).Select(discovery => discovery.Conversation),
        ];

        [Fact]
        public void Conversations_All_AreSound()
        {
            ConversationValidator validator = new ConversationValidator();

            Assert.Empty(Conversations.SelectMany(validator.Validate));
        }

        [Fact]
        public void Conversations_EveryText_FitsOnScreen()
        {
            IEnumerable<string> texts = Conversations.SelectMany(conversation => conversation.Nodes)
                .SelectMany(node => node.Choices.Select(choice => choice.Text).Append(node.Line.Text));

            Assert.All(texts, text => Assert.InRange(text.Length, 1, LongestText));
        }

        [Fact]
        public void Conversations_BeforeTheCouncil_NeverAwardTheEarlyNoteMention()
        {
            IEnumerable<StoryEffect> effects = Conversations.Where(conversation => !conversation.Id.StartsWith("ch9", StringComparison.Ordinal))
                .SelectMany(conversation => conversation.Nodes)
                .SelectMany(node => node.Effects.Concat(node.Choices.SelectMany(choice => choice.Effects)));

            Assert.DoesNotContain(new FindClue(ClueIds.EarlyNoteMention), effects);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterTwo_PlayedThroughEitherWay_GivesItsCluesAndNotesTheSlip(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(2, choice);

            Assert.Contains(ClueIds.MissingRecipePage, state.Clues);
            Assert.Contains(ClueIds.FlourTrail, state.Clues);
            Assert.Contains("bramble-mentioned-note", state.Flags);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterThree_PlayedThroughEitherWay_BringsWaddlesAndTheSkates(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(3, choice);

            Assert.Contains("waddles", state.Companions);
            Assert.Contains(Ability.IceSkates, state.Abilities);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterFour_PlayedThroughEitherWay_BringsTansyAndTheFairyDust(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(4, choice);

            Assert.Contains("tansy", state.Companions);
            Assert.Contains(Ability.FairyDust, state.Abilities);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterFive_PlayedThroughEitherWay_GivesJunipersSighting(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(5, choice);

            Assert.Contains(ClueIds.JunipersSighting, state.Clues);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterSix_PlayedThroughEitherWay_ClearsTheTrolls(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(6, choice);

            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterSeven_PlayedThroughEitherWay_ShowsTheShadowAndGivesTheSnowGlobe(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(7, choice);

            Assert.Contains(ClueIds.SnowGlobeShadow, state.Clues);
            Assert.Contains(Ability.SnowGlobe, state.Abilities);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterEight_PlayedThroughEitherWay_ExplainsTheMidnightFlight(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(8, choice);

            Assert.Contains(ClueIds.OwlFlight, state.Clues);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 3)]
        [InlineData(1, 0)]
        public void ChapterNine_PlayedThroughEitherWay_GivesTheLastClue(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(9, choice);

            Assert.Contains(ClueIds.EarlyNoteMention, state.Clues);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(0, 4)]
        [InlineData(1, 0)]
        public void ChapterTen_PlayedThroughEitherWay_SavesChristmas(int choice, int expectedKindness)
        {
            StoryState state = PlayThrough(10, choice);

            Assert.Contains("sleigh-flying", state.Flags);
            Assert.DoesNotContain("feelings-shared", state.Flags);
            Assert.Equal(expectedKindness, state.KindnessPoints);
        }

        [Theory]
        [InlineData(3, true)]
        [InlineData(2, false)]
        public void ChapterTen_OnlyWithAllTheFeelingsClues_CanShareThem(int found, bool expected)
        {
            string[] feelings = [ClueIds.UnsentLetter, ClueIds.EmptyFrame, ClueIds.ForgottenBirthday];
            StoryState state = new StoryState { Chapter = 10, Clues = [.. feelings.Take(found)] };
            Conversation meeting = new ChapterCatalogue().Find(10)!.Conversation("ch10-found");

            StoryState after = Listen(meeting, state, expected ? 2 : 0);

            Assert.Equal(expected, after.Flags.Contains("feelings-shared"));
        }

        [Fact]
        public void Available_OnceTheTruthIsOut_OffersNothing()
        {
            Assert.Empty(new DiscoveryCatalogue().Available(Everything with { Chapter = 10 }));
        }

        private static StoryState PlayThrough(int number, int choice)
        {
            Chapter chapter = new ChapterCatalogue().Find(number)!;
            StoryState state = new StoryState { Chapter = number };

            foreach (QuestObjective objective in chapter.Quest.Objectives)
            {
                Assert.Equal(objective, chapter.Quest.CurrentObjective(state));
                state = objective.Kind == ObjectiveKind.Puzzle
                    ? state.Apply([new SolvePuzzle(new PuzzleCatalogue().Create(objective.TargetId).Id)])
                    : Listen(chapter.Conversation(objective.TargetId), state, choice);
            }

            Assert.True(chapter.Quest.IsComplete(state));
            return state;
        }

        [Theory]
        [InlineData(1, false, "")]
        [InlineData(1, true, "find-pawprint")]
        [InlineData(2, false, "find-glitter,find-frame")]
        [InlineData(3, true, "find-pawprint,find-glitter,find-frame,find-boot-prints")]
        public void Available_AsTheStoryGoes_OffersTheRightFinds(int chapter, bool hasLantern, string expected)
        {
            StoryState state = new StoryState { Chapter = chapter, Abilities = hasLantern ? [Ability.Lantern] : [] };

            Assert.Equal(expected, string.Join(',', new DiscoveryCatalogue().Available(state).Select(discovery => discovery.Id)));
        }

        [Theory]
        [InlineData("find-pawprint", ClueIds.HoneyPawprint)]
        [InlineData("find-glitter", ClueIds.FairyGlitter)]
        [InlineData("find-frame", ClueIds.EmptyFrame)]
        [InlineData("find-boot-prints", ClueIds.TrollBootPrints)]
        [InlineData("find-parcel", ClueIds.PenguinParcel)]
        [InlineData("find-receipt", ClueIds.PoppyReceipt)]
        [InlineData("find-ribbon", ClueIds.ApronRibbon)]
        [InlineData("find-owl", ClueIds.OwlFlight)]
        [InlineData("find-birthday", ClueIds.ForgottenBirthday)]
        [InlineData("find-letter", ClueIds.UnsentLetter)]
        public void Available_OnceAFindIsMade_GivesItsClueAndDropsIt(string id, string clueId)
        {
            DiscoveryCatalogue catalogue = new DiscoveryCatalogue();
            Discovery discovery = catalogue.Available(Everything).Single(each => each.Id == id);

            StoryState after = Listen(discovery.Conversation, Everything, 0);

            Assert.Contains(clueId, after.Clues);
            Assert.DoesNotContain(catalogue.Available(after), each => each.Id == id);
        }

        private static StoryState Listen(Conversation conversation, StoryState state, int choice)
        {
            ConversationSession session = new ConversationSession(conversation, state);
            while (session.Current is DialogueView view)
            {
                if (view.Choices.Count > 0)
                {
                    session.Choose(choice);
                }
                else
                {
                    session.Advance();
                }
            }

            return session.State;
        }
    }
}
