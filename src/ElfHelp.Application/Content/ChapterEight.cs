using ElfHelp.Application.Clues;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterEight
    {
        private const string Club = "ch8-hoot";
        private const string Lens = "ch8-lens";
        private const string Lights = "ch8-lights";
        private const string Home = "ch8-home";

        public static Chapter Create() => new Chapter(
            8,
            "The Lights of Aurora Peak",
            new Quest("Find where the last trail leads",
            [
                Talk(Club, "See who is up on the peak."),
                Solve(PuzzleIds.Stars, "Draw the Great Reindeer on the star map."),
                Talk(Lens, "Ask Professor Hoot about the Northern Lights."),
                Solve(PuzzleIds.Reflections, "Colour in the ice window."),
                Talk(Lights, "Look at the Northern Lights."),
                Talk(Home, "Look down over the edge."),
            ]),
            [MeetTheStarClub(), HearAboutTheLights(), WatchTheLights(), LookTowardsHome()])
        {
            Ending = "The Northern Lights shone on one last trail. It goes all the way round, and back to Santa's Workshop.",
        };

        private static Conversation MeetTheStarClub() => new Conversation(Club, "hoot",
        [
            Line("hoot", Hoot, Mood.Surprised, "Who? Who? WHO is that on my mountain?", "you"),
            Line("you", Elf, Mood.Surprised, "Professor Hoot! Is this where you flew at midnight?", "club"),
            Line("club", Hoot, Mood.Worried, "Oh, feathers. You've found me out. This is Star Club.", "members",
                new FindClue(ClueIds.OwlFlight)),
            Line("members", Elf, Mood.Neutral, "Who else is in it?", "nobody"),
            Ask("nobody", Hoot, Mood.Worried, "Well. Just me, so far. I was too embarrassed to say.",
                KindChoice("\"Can we join?\"", "join"),
                Choice("\"A club for one?\"", "one")),
            Line("join", Hoot, Mood.Happy, "Join? All of you? I shall need more badges!", "map"),
            Line("one", Hoot, Mood.Neutral, "The meetings are very short.", "map"),
            Line("map", Hoot, Mood.Thinking, "I was here till dawn, drawing the Great Reindeer. I just can't finish it.", null, new SetFlag(Club)),
        ]);

        private static Conversation HearAboutTheLights() => new Conversation(Lens, "perfect",
        [
            Line("perfect", Hoot, Mood.Happy, "Perfect! In one line! You're a natural, {name}.", "trail"),
            Line("trail", Elf, Mood.Worried, "We followed a sledge up here, but the wind has blown its tracks away.", "lights"),
            Line("lights", Hoot, Mood.Thinking, "Then ask the Northern Lights. They shine on every path ever trodden.", "window"),
            Line("window", Hoot, Mood.Neutral, "They need the ice window, though, and its colours have frozen off.", "cold"),
            Ask("cold", Tansy, Mood.Worried, "My wings are frosty. I'm not complaining. I'm extremely brave.",
                KindChoice("Tuck Tansy inside your hat.", "hat"),
                Choice("\"Flap faster, then.\"", "faster")),
            Line("hat", Tansy, Mood.Happy, "Ooh. It's like a very small hotel.", "paint"),
            Line("faster", Tansy, Mood.Neutral, "I'm flapping as fast as I can!", "paint"),
            Line("paint", Elf, Mood.Happy, "Come on. Let's give the window its colours back.", null, new SetFlag(Lens)),
        ]);

        private static Conversation WatchTheLights() => new Conversation(Lights, "wow",
        [
            Line("wow", Elf, Mood.Surprised, "Wow. The whole sky is dancing.", "quiet"),
            Line("quiet", Waddles, Mood.Happy, "I haven't got a joke. It's too pretty.", "bramble"),
            Ask("bramble", Bramble, Mood.Worried, "{name}? If a friend did something silly, would you still be friends?",
                KindChoice("\"I'd want to know why. Then I'd help.\"", "help"),
                Choice("\"It depends how silly.\"", "depends")),
            Line("help", Bramble, Mood.Neutral, "You would, too. I think you really would.", "edge"),
            Line("depends", Bramble, Mood.Worried, "Yes. That's fair. That's quite fair.", "edge"),
            Line("edge", Hoot, Mood.Surprised, "Look there, over the edge! The lights have found your trail!", null, new SetFlag(Lights)),
        ]);

        private static Conversation LookTowardsHome() => new Conversation(Home, "down",
        [
            Line("down", Elf, Mood.Thinking, "Down the far side of the mountain, round the lake, past the trees...", "roof"),
            Line("roof", Elf, Mood.Surprised, "It stops at a red roof. That's Santa's Workshop! That's HOME!", "never"),
            Line("never", Tansy, Mood.Surprised, "So the driver went all the way round, and back again?", "someone"),
            Line("someone", Elf, Mood.Worried, "Then Mrs Claus was close by all along. And it's somebody we know.", "council"),
            Line("council", Hoot, Mood.Thinking, "Then you need a Clue Council. Gather everyone together, and think.", "ready"),
            Line("ready", Bramble, Mood.Worried, "Everyone? Together? I'd better... bake something.", null, new SetFlag(Home)),
        ]);
    }
}
