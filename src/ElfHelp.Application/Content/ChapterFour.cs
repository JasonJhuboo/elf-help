using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterFour
    {
        private const string Challenge = "ch4-tansy";
        private const string Glow = "ch4-path";
        private const string Dust = "ch4-dust";
        private const string FallenTree = "ch4-log";

        public static Chapter Create() => new Chapter(
            4,
            "Lights in the Fairy Forest",
            new Quest("Find out what the fairies saw",
            [
                Talk(Challenge, "Find the fairies."),
                Solve(PuzzleIds.Light, "Send the moonlight to the big crystal."),
                Talk(Glow, "Ask Tansy about the sledge."),
                Solve(PuzzleIds.Bells, "Wake the moonbells in the grove."),
                Talk(Dust, "Talk about the tune."),
                Talk(FallenTree, "Follow the sledge past the fallen tree."),
            ]),
            [MeetTansy(), LightTheForest(), RememberTheTune(), LiftTheTree()])
        {
            Ending = "Somebody hummed as they drove Mrs Claus away, and now the reindeer are in a panic.",
        };

        private static Conversation MeetTansy() => new Conversation(Challenge, "halt",
        [
            Line("halt", Tansy, Mood.Surprised, "Stop right there! Are you the one who squashed my mushrooms?", "sledge"),
            Line("sledge", Elf, Mood.Surprised, "No! We're following a sledge. Did it come this way?", "crash"),
            Line("crash", Tansy, Mood.Worried, "It crashed right through, and knocked all our mirrors crooked!", "glow"),
            Line("glow", Tansy, Mood.Worried, "With no moonlight in the crystal, fairies can't glow. Everyone's hiding.", "smallest"),
            Ask("smallest", Tansy, Mood.Thinking, "And I'm the smallest. So guess who got sent out to look.",
                KindChoice("\"That was very brave of you.\"", "brave"),
                Choice("\"You don't look very scary.\"", "scary")),
            Line("brave", Tansy, Mood.Happy, "Was it? It was, wasn't it! I'm Tansy. I'm extremely brave.", "mirrors"),
            Line("scary", Tansy, Mood.Neutral, "I'm Tansy, and I'm terrifying. Ask any beetle.", "mirrors"),
            Line("mirrors", Elf, Mood.Happy, "Let's turn those mirrors and bring the moonlight back!", null, new SetFlag(Challenge)),
        ]);

        private static Conversation LightTheForest() => new Conversation(Glow, "glowing",
        [
            Line("glowing", Tansy, Mood.Happy, "It's glowing! Look, everybody's coming out!", "driver"),
            Line("driver", Elf, Mood.Thinking, "Tansy, did you see who was driving the sledge?", "humming"),
            Line("humming", Tansy, Mood.Thinking, "Too dark. But they were humming, right past our moonbells!", "what"),
            Line("what", Elf, Mood.Neutral, "What are moonbells?", "remember"),
            Line("remember", Tansy, Mood.Happy, "Flowers that remember every tune they hear. Come on, I'll show you!", "clever",
                new CompanionJoins("tansy")),
            Line("clever", Bramble, Mood.Worried, "Every tune? Goodness. How... clever of them.", "sandwich"),
            Line("sandwich", Waddles, Mood.Happy, "I once remembered a whole sandwich.", null, new SetFlag(Glow)),
        ]);

        private static Conversation RememberTheTune() => new Conversation(Dust, "jolly",
        [
            Line("jolly", Elf, Mood.Thinking, "So that's what the driver was humming. It's rather jolly.", "stirring"),
            Line("stirring", Tansy, Mood.Thinking, "It sounds like a song for stirring something.", "never"),
            Line("never", Bramble, Mood.Surprised, "Does it? I've never heard it before. Not once. Not ever.", "spoon"),
            Line("spoon", Waddles, Mood.Happy, "Your spoon's tapping along, Bramble.", "shiver"),
            Ask("shiver", Bramble, Mood.Worried, "Is it? Naughty spoon. It's only my paws shivering.",
                KindChoice("\"Stand by the mushrooms. They're warm.\"", "warm"),
                Choice("\"That's a funny sort of shiver.\"", "funny")),
            Line("warm", Bramble, Mood.Worried, "Oh. That is better. You do think of everyone, {name}.", "pouch"),
            Line("funny", Bramble, Mood.Worried, "It's a funny sort of night.", "pouch"),
            Line("pouch", Tansy, Mood.Happy, "You woke my moonbells, so here: a pouch of real fairy dust!", "pinch",
                new GainAbility(Ability.FairyDust)),
            Line("pinch", Tansy, Mood.Neutral, "One pinch makes heavy things float. Just don't sneeze.", null, new SetFlag(Dust)),
        ]);

        private static Conversation LiftTheTree() => new Conversation(FallenTree, "blocked",
        [
            Line("blocked", Elf, Mood.Thinking, "The sledge went this way, but a tree has come down behind it.", "feathers"),
            Line("feathers", Tansy, Mood.Happy, "Pinch, sprinkle, and think of feathers!", "beetles"),
            Ask("beetles", Tansy, Mood.Surprised, "Wait! There's a family of beetles living in that tree!",
                KindChoice("\"Then we'll lift it very gently.\"", "gently"),
                Choice("\"Hold tight, beetles!\"", "wheee")),
            Line("gently", Tansy, Mood.Happy, "They say thank you. Well, they wiggled.", "up"),
            Line("wheee", Tansy, Mood.Happy, "They say wheeeee!", "up"),
            Line("up", Elf, Mood.Happy, "Light as a feather... light as a feather... up you go!", "bells", new SetFlag("tree-lifted")),
            Line("bells", Waddles, Mood.Surprised, "Listen! Bells, and stamping hooves. It's coming from the ridge.", "reindeer"),
            Line("reindeer", Elf, Mood.Worried, "Reindeer! And they sound frightened. Come on!", null, new SetFlag(FallenTree)),
        ]);
    }
}
