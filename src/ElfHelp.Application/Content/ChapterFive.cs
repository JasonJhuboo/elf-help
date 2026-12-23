using ElfHelp.Application.Clues;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterFive
    {
        private const string Panic = "ch5-panic";
        private const string Missing = "ch5-missing";
        private const string Sighting = "ch5-juniper";
        private const string Tunnel = "ch5-tunnel";

        public static Chapter Create() => new Chapter(
            5,
            "Panic on Reindeer Ridge",
            new Quest("Find the reindeer who saw it all",
            [
                Talk(Panic, "Find out what is wrong in the stables."),
                Solve(PuzzleIds.Stalls, "Get the reindeer back into their own stalls."),
                Talk(Missing, "Check that everyone is there."),
                Solve(PuzzleIds.Trails, "Work out which hoofprints are Juniper's."),
                Talk(Sighting, "Talk to Juniper behind the haystack."),
                Talk(Tunnel, "See where the sledge went."),
            ]),
            [CalmTheStables(), CountTheHerd(), HearJuniper(), FindTunnel()])
        {
            Ending = "Juniper saw somebody big and round, and the tracks lead into the troll tunnels.",
        };

        private static Conversation CalmTheStables() => new Conversation(Panic, "whoa",
        [
            Line("whoa", Thistle, Mood.Surprised, "Whoa! Steady! Nobody move! Oh. You're not a reindeer.", "what"),
            Line("what", Elf, Mood.Worried, "What's happened here?", "roared"),
            Line("roared", Thistle, Mood.Worried, "A sledge came roaring past with no bells on, and everybody bolted!", "stalls"),
            Line("stalls", Thistle, Mood.Worried, "Now they're all in the wrong stalls, and nobody can turn round.", "leader"),
            Ask("leader", Thistle, Mood.Thinking, "And I'm supposed to be head of the herd. Some leader I am.",
                KindChoice("\"You stayed to look after everyone.\"", "stayed"),
                Choice("\"Where did YOU bolt to?\"", "hay")),
            Line("stayed", Thistle, Mood.Happy, "I did, didn't I? I'm Thistle. I like you already.", "scarves"),
            Line("hay", Thistle, Mood.Worried, "Only as far as the hay. I'm Thistle. Don't tell the others.", "scarves"),
            Line("scarves", Elf, Mood.Happy, "Matching scarves together, then. Let's sort this out!", null, new SetFlag(Panic)),
        ]);

        private static Conversation CountTheHerd() => new Conversation(Missing, "count",
        [
            Line("count", Thistle, Mood.Happy, "Everyone's home! Ten, eleven, twelve... wait. Where's Juniper?", "youngest"),
            Line("youngest", Thistle, Mood.Worried, "Our youngest. Juniper was out by the gate when the sledge came.", "saw"),
            Line("saw", Elf, Mood.Surprised, "Then Juniper might have seen the driver!", "hide"),
            Line("hide", Tansy, Mood.Worried, "Poor thing. I'd have hidden too. Not that I ever hide.", "prints"),
            Line("prints", Thistle, Mood.Thinking, "There are hoofprints all over the ridge. One trail is Juniper's.", null, new SetFlag(Missing)),
        ]);

        private static Conversation HearJuniper() => new Conversation(Sighting, "friends",
        [
            Line("friends", Elf, Mood.Neutral, "Juniper? It's all right. We're friends.", "gone"),
            Line("gone", Juniper, Mood.Worried, "Has it gone? The big thing?", "knees"),
            Ask("knees", Juniper, Mood.Worried, "Please don't shout. My knees are knocking.",
                KindChoice("Sit down in the snow and wait quietly.", "wait"),
                Choice("\"Quick! Tell us what you saw!\"", "quick")),
            Line("wait", Juniper, Mood.Happy, "...Thank you. Nobody ever waits for me.", "big"),
            Line("quick", Juniper, Mood.Surprised, "Eek! All right, all right!", "big"),
            Line("big", Juniper, Mood.Worried, "It was too dark to see a face. But they were big. And round. And hurrying.", "santa",
                new FindClue(ClueIds.JunipersSighting)),
            Line("santa", Waddles, Mood.Thinking, "Big and round? Santa's big and round.", "asleep"),
            Line("asleep", Elf, Mood.Thinking, "Santa's fast asleep. It must be somebody else.", "blanket"),
            Line("blanket", Juniper, Mood.Thinking, "They stopped to tuck a blanket round someone. Ever so gently.", "gently"),
            Line("gently", Bramble, Mood.Worried, "Gently? Well. That's... that's something, isn't it?", null, new SetFlag(Sighting)),
        ]);

        private static Conversation FindTunnel() => new Conversation(Tunnel, "mountain",
        [
            Line("mountain", Elf, Mood.Surprised, "The tracks go straight into the mountain. It's a tunnel!", "sign"),
            Line("sign", Waddles, Mood.Worried, "There's a sign. \"TROLS LIV HEER. WIPE YOR FEET.\"", "boots"),
            Line("boots", Tansy, Mood.Surprised, "Trolls are big AND round. And they've got enormous boots!", "letter"),
            Ask("letter", Bramble, Mood.Worried, "Yes! Trolls! Shall we go home and write them a cross letter?",
                KindChoice("\"Let's ask them nicely first.\"", "nicely"),
                Choice("\"Let's go in and catch them!\"", "catch")),
            Line("nicely", Bramble, Mood.Neutral, "Nicely. Yes. You would say that.", "dark"),
            Line("catch", Bramble, Mood.Worried, "Catch them. Right. After you, then.", "dark"),
            Line("dark", Elf, Mood.Happy, "Lantern up, everyone. Into the dark we go!", null, new SetFlag(Tunnel)),
        ]);
    }
}
