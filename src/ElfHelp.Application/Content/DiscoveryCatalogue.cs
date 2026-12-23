using ElfHelp.Application.Clues;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    public sealed class DiscoveryCatalogue : IDiscoveryCatalogue
    {
        private const string Pawprint = "find-pawprint";
        private const string Glitter = "find-glitter";
        private const string Frame = "find-frame";
        private const string BootPrints = "find-boot-prints";
        private const string Parcel = "find-parcel";
        private const string Receipt = "find-receipt";
        private const string Ribbon = "find-ribbon";
        private const string Owl = "find-owl";
        private const string Birthday = "find-birthday";
        private const string Letter = "find-letter";

        private static readonly IReadOnlyList<Discovery> All =
        [
            Find(Pawprint, new HasAbility(Ability.Lantern), ClueIds.HoneyPawprint,
                Line("1", Elf, Mood.Surprised, "My lantern's picked out a pawprint. And it's sticky!", "2"),
                Line("2", Bramble, Mood.Happy, "Ooh, honey. Don't lick it. It's been on the floor.", "3"),
                Line("3", Elf, Mood.Neutral, "I wasn't going to!")),
            Find(Glitter, new ReachedChapter(2), ClueIds.FairyGlitter,
                Line("1", Elf, Mood.Surprised, "The window is covered in fairy glitter!", "2"),
                Line("2", Elf, Mood.Thinking, "Was a fairy peeping in?", "3"),
                Line("3", Bramble, Mood.Neutral, "Could be. I found some in my ear once. From June.")),
            Find(Frame, new ReachedChapter(2), ClueIds.EmptyFrame,
                Line("1", Elf, Mood.Thinking, "A frame marked \"Baker of the Year\". There's nobody in it.", "2"),
                Line("2", Bramble, Mood.Worried, "Oh. No. Nobody at all.", "3"),
                Line("3", Elf, Mood.Worried, "It looks a bit lonely up there.", "4"),
                Line("4", Bramble, Mood.Neutral, "...Yes. It does a bit.")),
            Find(BootPrints, new AllOf(new ReachedChapter(2), new HasAbility(Ability.Lantern)), ClueIds.TrollBootPrints,
                Line("1", Elf, Mood.Surprised, "Giant boot prints by the bridge! I could have a bath in one.", "2"),
                Line("2", Bramble, Mood.Worried, "Troll boots. Size enormous.", "3"),
                Line("3", Elf, Mood.Thinking, "Did a troll come calling? Better write that down.")),
            Find(Parcel, new HasCompanion("waddles"), ClueIds.PenguinParcel,
                Line("1", Elf, Mood.Thinking, "There's a parcel hidden behind the fish crates. It rattles!", "2"),
                Line("2", Waddles, Mood.Surprised, "Don't touch that! It's, um, nothing. It's just some fish.", "3"),
                Line("3", Elf, Mood.Thinking, "Fish don't rattle, Waddles.", "4"),
                Line("4", Waddles, Mood.Worried, "These ones do. They're very nervous.")),
            Find(Receipt, new HasAbility(Ability.IceSkates), ClueIds.PoppyReceipt,
                Line("1", Elf, Mood.Surprised, "There's a bit of paper frozen into the ice. It's a receipt!", "2"),
                Line("2", Elf, Mood.Thinking, "\"One big bag of sleepy-poppy seeds. No refunds. No yawning in the shop.\"", "3"),
                Line("3", Waddles, Mood.Thinking, "Those would send a walrus to sleep. And walruses are always asleep.", "4"),
                Line("4", Bramble, Mood.Worried, "Well! Fancy that. Shall we keep moving? My paws are freezing.")),
            Find(Ribbon, new HasAbility(Ability.IceSkates), ClueIds.ApronRibbon,
                Line("1", Elf, Mood.Surprised, "A ribbon, frozen into the pond! It's been ripped off something.", "2"),
                Line("2", Waddles, Mood.Thinking, "It looks like an apron string. It smells of icing sugar.", "3"),
                Line("3", Bramble, Mood.Worried, "Oh, ribbons get everywhere at Christmas. I found one in my soup.")),
            // By chapter 8 the professor has left the forest, and the story gives the clue to anyone without it.
            Find(Owl, new AllOf(new ReachedChapter(4), new Not(new ReachedChapter(8))), ClueIds.OwlFlight,
                Line("1", Elf, Mood.Neutral, "Professor Hoot, there are feathers everywhere. Were you out last night?", "2"),
                Line("2", Hoot, Mood.Surprised, "Me? At midnight? Certainly not! Who said midnight?", "3"),
                Line("3", Elf, Mood.Thinking, "You did. Just now.", "4"),
                Line("4", Hoot, Mood.Worried, "Ahem. I was stretching my wings. It's private. Good evening!")),
            Find(Birthday, new HasAbility(Ability.FairyDust), ClueIds.ForgottenBirthday,
                Line("1", Elf, Mood.Happy, "Up you go, flour sacks! Oh. There's something hidden behind them.", "2", new SetFlag("sacks-lifted")),
                Line("2", Elf, Mood.Worried, "A tiny cake with one candle. It says \"Happy birthday to me\".", "3"),
                Line("3", Tansy, Mood.Worried, "To ME? You mean nobody else remembered?", "4"),
                Line("4", Bramble, Mood.Worried, "It was... a while ago, I expect. Shall we get on?")),
            Find(Letter, new HasAbility(Ability.FairyDust), ClueIds.UnsentLetter,
                Line("1", Elf, Mood.Surprised, "Up floats the hay! There's a letter under it. It was never posted.", "2", new SetFlag("hay-lifted")),
                Line("2", Elf, Mood.Worried, "\"Dear Santa, I work all night, and nobody ever says thank you.\" It stops there.", "3"),
                Line("3", Tansy, Mood.Worried, "There's a wobbly splodge. I think somebody was crying.", "4"),
                Line("4", Bramble, Mood.Worried, "Or it might be gravy. It's probably gravy.")),
        ];

        public IReadOnlyList<Discovery> Available(StoryState state) => [.. All.Where(discovery => discovery.IsAvailableTo(state))];

        // The last line records the clue and marks the find as made. Once the truth is out, there is nothing left to find.
        private static Discovery Find(string id, StoryCondition availableWhen, string clueId, params DialogueNode[] lines)
        {
            DialogueNode last = lines[^1] with { Effects = [new FindClue(clueId), new SetFlag(id)] };
            StoryCondition isOpen = new AllOf(availableWhen, new Not(new ReachedChapter(10)));
            return new Discovery(id, isOpen, new Conversation(id, lines[0].Id, [.. lines[..^1], last]));
        }
    }
}
