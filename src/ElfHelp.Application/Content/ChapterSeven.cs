using ElfHelp.Application.Clues;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterSeven
    {
        private const string Meeting = "ch7-flurry";
        private const string Village = "ch7-village";
        private const string Replay = "ch7-replay";
        private const string Gift = "ch7-gift";

        public static Chapter Create() => new Chapter(
            7,
            "The Village in the Snow Globe",
            new Quest("See what the memory globe saw",
            [
                Talk(Meeting, "Ask who looks after the snow globes."),
                Solve(PuzzleIds.Shrink, "Find a way into the big globe."),
                Talk(Village, "Look for the key in the tiny village."),
                Solve(PuzzleIds.Turning, "Turn the globe to shake the key loose."),
                Talk(Replay, "Watch the memory."),
                Talk(Gift, "Tell Flurry what you saw."),
            ]),
            [MeetFlurry(), LookRoundTheVillage(), WatchTheMemory(), ThankFlurry()])
        {
            Ending = "The memory globe saw the sledge climb Aurora Peak, and now you have a snow globe that remembers.",
        };

        private static Conversation MeetFlurry() => new Conversation(Meeting, "careful",
        [
            Line("careful", Flurry, Mood.Surprised, "Mind your elbows! Everything here is glass.", "who"),
            Line("who", Elf, Mood.Neutral, "Sorry! Did a sledge come by last night?", "wobble"),
            Line("wobble", Flurry, Mood.Worried, "It did! It made every globe wobble. I've been polishing ever since.", "memory"),
            Line("memory", Flurry, Mood.Thinking, "The big one is a memory globe. It saw everything. But its key has come loose.", "inside"),
            Line("inside", Elf, Mood.Surprised, "Where is it?", "tiny"),
            Ask("tiny", Flurry, Mood.Worried, "Inside, in the tiny village. I'm too big to go in, and I melt if I worry.",
                KindChoice("\"Then don't worry. We'll fetch it.\"", "fetch"),
                Choice("\"You're dripping on my boots.\"", "drip")),
            Line("fetch", Flurry, Mood.Happy, "Oh, that's cooled me right down. Thank you!", "mushrooms"),
            Line("drip", Flurry, Mood.Worried, "See? It's started already.", "mushrooms"),
            Line("mushrooms", Flurry, Mood.Neutral, "The magic mushrooms will make you small. Mind the cracks!", null, new SetFlag(Meeting)),
        ]);

        private static Conversation LookRoundTheVillage() => new Conversation(Village, "small",
        [
            Line("small", Elf, Mood.Happy, "We're as small as buttons! Look, the snowflakes are like dinner plates!", "bramble"),
            Line("bramble", Bramble, Mood.Happy, "I've never been small before. It's rather nice.", "key"),
            Line("key", Tansy, Mood.Surprised, "There's the key! It's stuck up there, in the clock tower.", "reach"),
            Ask("reach", Waddles, Mood.Worried, "I can't reach. I can't reach anything. I'm a penguin.",
                KindChoice("\"You found the way in. That's a big help.\"", "help"),
                Choice("\"Try flapping harder.\"", "flap")),
            Line("help", Waddles, Mood.Happy, "I did, didn't I? I'm a small, big help.", "turn"),
            Line("flap", Waddles, Mood.Neutral, "I'm flapping. This is it. This is me flapping.", "turn"),
            Line("turn", Elf, Mood.Thinking, "What if we turned the whole world round, and let the key fall?", null, new SetFlag(Village)),
        ]);

        private static Conversation WatchTheMemory() => new Conversation(Replay, "hum",
        [
            Line("hum", Elf, Mood.Surprised, "It's working! The snow is swirling into shapes.", "shape"),
            Line("shape", MemoryGlobe, Mood.Neutral, "...hum-hum-hum... hum-hum-hummm...", "tune", new SetFlag("memory-showing")),
            Line("tune", Tansy, Mood.Surprised, "That's the moonbell tune! And that's the driver's shadow!", "size"),
            Line("size", Elf, Mood.Thinking, "Big. Round. And something tall and puffy on their head.", "hat",
                new FindClue(ClueIds.SnowGlobeShadow)),
            Line("hat", Waddles, Mood.Thinking, "A cloud? A very small cloud?", "gone"),
            Line("gone", Bramble, Mood.Worried, "It's very blurry. Could be anyone. Could be a haystack.", "peak"),
            Line("peak", Elf, Mood.Surprised, "Look, the sledge is climbing! It's going up Aurora Peak!", null, new SetFlag(Replay)),
        ]);

        private static Conversation ThankFlurry() => new Conversation(Gift, "back",
        [
            Line("back", Flurry, Mood.Happy, "You're back! And the right size! Did it remember?", "saw"),
            Line("saw", Elf, Mood.Happy, "It did. The sledge went up Aurora Peak.", "present"),
            Line("present", Flurry, Mood.Happy, "Then take this little one with you. It remembers things too.", "how",
                new GainAbility(Ability.SnowGlobe)),
            Line("how", Flurry, Mood.Neutral, "Shake it where something happened, and it will show you.", "ask"),
            Ask("ask", Bramble, Mood.Worried, "Does it remember... everything? Even things a person is sorry about?",
                KindChoice("\"Everybody has something they're sorry about.\"", "sorry"),
                Choice("\"Why? What did you do?\"", "why")),
            Line("sorry", Bramble, Mood.Neutral, "Do they? Oh. That's... good to know, {name}.", "cart"),
            Line("why", Bramble, Mood.Surprised, "Me? Nothing! I burnt some toast once.", "cart"),
            Line("cart", Flurry, Mood.Neutral, "The cart goes back to the workshop now, too, if you want to look for clues.", null, new SetFlag(Gift)),
        ]);
    }
}
