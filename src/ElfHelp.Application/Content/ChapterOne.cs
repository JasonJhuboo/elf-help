using ElfHelp.Application.Clues;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterOne
    {
        private const string Bakery = "ch1-bakery";
        private const string SleepingSanta = "ch1-santa";
        private const string Alarm = "ch1-alarm";
        private const string MachineRunning = "ch1-machine";
        private const string LanternMade = "ch1-lantern";

        // Each conversation raises a flag of the same name on its last line.
        public static Chapter Create() => new Chapter(
            1,
            "The Very Sleepy Santa",
            new Quest("Wake up, Santa!",
            [
                Talk(Bakery, "Say hello to Bramble at the bakery."),
                Talk(SleepingSanta, "Look in on Santa at the workshop."),
                Talk(Alarm, "Tell Bramble what has happened."),
                Solve(PuzzleIds.Gears, "Fix the gears on the toy machine."),
                Talk(MachineRunning, "See what the toy machine is doing."),
                Solve(PuzzleIds.Toys, "Put the toy parade in the right order."),
                Talk(LanternMade, "Collect your lantern."),
            ]),
            [MeetBramble(), FindSanta(), RaiseAlarm(), StartMachine(), MakeLantern()])
        {
            Ending = "Santa is still snoring and Mrs Claus is still missing, but you have a lantern and a friend.",
        };

        private static Conversation MeetBramble() => new Conversation(Bakery, "hello",
        [
            Ask("hello", Bramble, Mood.Happy, "Evening, {name}! The last buns are out. Careful, they're hot!",
                KindChoice("Only if you have one with me.", "share"),
                Choice("Yes please! The biggest one!", "biggest")),
            Line("share", Bramble, Mood.Surprised, "Me? Oh! Nobody ever asks the baker. Thank you.", "errand"),
            Line("biggest", Bramble, Mood.Happy, "The biggest it is. Don't tell the reindeer!", "errand"),
            Line("errand", Bramble, Mood.Neutral, "Santa had a plate of my cookies at teatime. Could you fetch the plate?", "going"),
            Line("going", Elf, Mood.Happy, "On my way! Save me some crumbs.", "bye"),
            Line("bye", Bramble, Mood.Happy, "Off you trot. My oven and I will be right here.", null, new SetFlag(Bakery)),
        ]);

        private static Conversation FindSanta() => new Conversation(SleepingSanta, "boots",
        [
            Line("boots", Elf, Mood.Surprised, "Santa? Why are you asleep with your boots on?", "snore"),
            Line("snore", Santa, Mood.Sleepy, "Zzzz... just one more cookie... zzzz...", "plate"),
            Line("plate", Elf, Mood.Worried, "He's eaten the whole plateful! And he won't wake up.", "chair"),
            Line("chair", Elf, Mood.Worried, "Only Mrs Claus can wake him. But her chair is empty and her tea is cold.", "sprouts"),
            Ask("sprouts", Santa, Mood.Sleepy, "Mmm... snore... no more sprouts...",
                KindChoice("Tuck a blanket round Santa.", "blanket"),
                Choice("Tickle his nose with a feather.", "feather")),
            Line("blanket", Elf, Mood.Happy, "There. Snug as a mince pie. Sleep tight, Santa.", "crumbs"),
            Line("feather", Santa, Mood.Sleepy, "Ah... ah... AH-CHOO! ...zzzz.", "crumbs"),
            Line("crumbs", Elf, Mood.Thinking, "Hang on. What are these crumbs on the floor?", "cinnamon"),
            Line("cinnamon", Elf, Mood.Thinking, "Cinnamon! I'd know that smell anywhere. Into my Clue Book!", null,
                new FindClue(ClueIds.CinnamonCrumbs), new SetFlag(SleepingSanta)),
        ]);

        private static Conversation RaiseAlarm() => new Conversation(Alarm, "gone",
        [
            Line("gone", Bramble, Mood.Worried, "Mrs Claus is missing? Oh, my whiskers!", "come"),
            Line("come", Bramble, Mood.Neutral, "I'm coming with you. Somebody has to carry the snacks.", "dark",
                new CompanionJoins("bramble")),
            Line("dark", Elf, Mood.Thinking, "It's dark out there. We need a lantern from the toy machine.", "broken"),
            Ask("broken", Bramble, Mood.Worried, "But the machine has stopped. Its gears are all over the floor!",
                KindChoice("Don't worry. We'll fix it together.", "together"),
                Choice("Stand back. Elf at work!", "official")),
            Line("together", Bramble, Mood.Happy, "Together. I like the sound of that.", null, new SetFlag(Alarm)),
            Line("official", Bramble, Mood.Happy, "Ooh, very official. I'll hold your hat.", null, new SetFlag(Alarm)),
        ]);

        private static Conversation StartMachine() => new Conversation(MachineRunning, "turning",
        [
            Line("turning", Elf, Mood.Happy, "It's turning! Clunk, whirr, ding!", "muddle"),
            Line("muddle", Bramble, Mood.Surprised, "Oh! The toys are tumbling out in a terrible muddle.", "order"),
            Line("order", Bramble, Mood.Thinking, "It only makes lanterns when the toy parade is in the right order.", "easy"),
            Line("easy", Elf, Mood.Happy, "A muddle? Elves eat muddles for breakfast!", null, new SetFlag(MachineRunning)),
        ]);

        private static Conversation MakeLantern() => new Conversation(LanternMade, "ping",
        [
            Line("ping", "Toy Machine", Mood.Happy, "PING! One lantern, freshly made!", "glow"),
            Line("glow", Elf, Mood.Happy, "Look how it glows! Now we can search in the dark.", "suits",
                new GainAbility(Ability.Lantern)),
            Line("suits", Bramble, Mood.Happy, "Very smart. It suits you, {name}.", "puzzle"),
            Line("puzzle", Elf, Mood.Thinking, "Cinnamon crumbs, an empty chair and one very snory Santa...", "promise"),
            Line("promise", Elf, Mood.Happy, "Hold on, Mrs Claus. We're coming to find you!", "buns"),
            Line("buns", Bramble, Mood.Neutral, "Right behind you. Just let me pack some buns.", null, new SetFlag(LanternMade)),
        ]);
    }
}
