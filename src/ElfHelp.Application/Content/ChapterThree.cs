using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterThree
    {
        private const string Hello = "ch3-hello";
        private const string Rescued = "ch3-waddles";
        private const string Skates = "ch3-skates";
        private const string Tracks = "ch3-tracks";

        public static Chapter Create() => new Chapter(
            3,
            "Signals at Penguin Harbour",
            new Quest("Follow the signals",
            [
                Talk(Hello, "Find out who is signalling from the harbour."),
                Solve(PuzzleIds.Slide, "Help Waddles slide back to the jetty."),
                Talk(Rescued, "See if Waddles is all right."),
                Solve(PuzzleIds.Flags, "Work out what the signal flags say."),
                Talk(Skates, "Read out the message."),
                Talk(Tracks, "Skate across the bay and look for the sledge."),
            ]),
            [CallToWaddles(), WelcomeWaddles(), ReadMessage(), FindTracks()])
        {
            Ending = "A sledge slipped across the ice in the dark, and now lights are dancing in the trees.",
        };

        private static Conversation CallToWaddles() => new Conversation(Hello, "whoa",
        [
            Line("whoa", Waddles, Mood.Surprised, "Whoa! Whoooa! Hello! Goodbye! Hello again!", "penguin"),
            Line("penguin", Elf, Mood.Surprised, "It's a penguin, spinning round and round on the ice!", "lamp"),
            Line("lamp", Waddles, Mood.Worried, "I'm Waddles! I've been flashing my lamp for help since supper!", "giddy"),
            Ask("giddy", Bramble, Mood.Worried, "Oh dear. I feel giddy just looking.",
                KindChoice("\"Hold on, Waddles! We'll get you back.\"", "hold"),
                Choice("\"How many spins is that?\"", "count")),
            Line("hold", Waddles, Mood.Happy, "You will? Oh, jolly good! I'd wave, but I'm busy spinning.", "bump"),
            Line("count", Waddles, Mood.Thinking, "Four hundred and six. Seven. Eight.", "bump"),
            Line("bump", Elf, Mood.Thinking, "It's so slippery, you'll slide until you bump into something.", "shout"),
            Line("shout", Waddles, Mood.Happy, "Then shout which way, and I'll push off!", null, new SetFlag(Hello)),
        ]);

        private static Conversation WelcomeWaddles() => new Conversation(Rescued, "planks",
        [
            Line("planks", Waddles, Mood.Happy, "Solid ground! Lovely, lovely ground! Thank you, {name}!", "how"),
            Line("how", Elf, Mood.Neutral, "How did you get stuck out there?", "sledge"),
            Line("sledge", Waddles, Mood.Worried, "A sledge whizzed by in the dark and spun me like a top!", "who"),
            Line("who", Elf, Mood.Surprised, "A sledge? Tonight? Who was driving?", "dizzy"),
            Line("dizzy", Waddles, Mood.Thinking, "I was too dizzy to see. But my cousin Pebble saw, from the lighthouse.", "hoisted"),
            Line("hoisted", Waddles, Mood.Neutral, "Pebble has sent us a message, in flags. Look, up on the mast!", "soggy"),
            Ask("soggy", Waddles, Mood.Worried, "But my flag book got soggy, and I've forgotten which flag is which.",
                KindChoice("\"Everyone forgets things. We'll work it out.\"", "kind"),
                Choice("\"A signal penguin who can't read signals?\"", "waving")),
            Line("kind", Waddles, Mood.Happy, "Oh, you are nice. I'm sticking with you, like a tongue to an icicle.", "three"),
            Line("waving", Waddles, Mood.Neutral, "I'm more of a waving penguin. But I'm coming with you!", "three"),
            Line("three", Bramble, Mood.Happy, "Three of us now! I'd better make the buns go further.", null,
                new CompanionJoins("waddles"), new SetFlag(Rescued)),
        ]);

        private static Conversation ReadMessage() => new Conversation(Skates, "message",
        [
            Line("message", Elf, Mood.Happy, "\"SLED TO TREES.\" The sledge went into the Fairy Forest!", "spelling"),
            Line("spelling", Bramble, Mood.Worried, "The forest? At night? Perhaps Pebble spelled it wrong.", "cup"),
            Line("cup", Waddles, Mood.Happy, "Pebble won a cup for spelling. It said \"Wel Dun\".", "across"),
            Line("across", Elf, Mood.Thinking, "The forest is right across the frozen bay. How do we get over?", "skates"),
            Line("skates", Waddles, Mood.Happy, "With these! My best ice skates. They're a bit fishy inside.", "wobble",
                new GainAbility(Ability.IceSkates)),
            Line("wobble", Elf, Mood.Happy, "They fit! Wheee... oof. I'll get the hang of it.", "ponds"),
            Line("ponds", Waddles, Mood.Neutral, "Bays, ponds, big puddles: you can skate on the lot. Off the jetty we go!", null, new SetFlag(Skates)),
        ]);

        private static Conversation FindTracks() => new Conversation(Tracks, "lines",
        [
            Line("lines", Elf, Mood.Surprised, "Sledge tracks! Two long lines, heading into the trees.", "deep"),
            Line("deep", Waddles, Mood.Thinking, "Deep ones, too. That sledge was carrying something heavy.", "someone"),
            Line("someone", Elf, Mood.Worried, "Or someone. Hold on, Mrs Claus!", "dark"),
            Ask("dark", Bramble, Mood.Worried, "It's ever so dark in there. Shall we go home for cocoa?",
                KindChoice("Take Bramble's paw. \"We'll go together.\"", "together"),
                Choice("\"Cocoa later. Clues first!\"", "clues")),
            Line("together", Bramble, Mood.Worried, "You're always so kind to me, {name}. I... well. Thank you.", "lights"),
            Line("clues", Bramble, Mood.Neutral, "Right. Yes. Clues. Of course.", "lights"),
            Line("lights", Waddles, Mood.Surprised, "Look! Little lights, dancing between the trees!", "fairies"),
            Line("fairies", Elf, Mood.Happy, "Fairies! Maybe they saw the sledge go by. Come on!", null, new SetFlag(Tracks)),
        ]);
    }
}
