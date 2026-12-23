using ElfHelp.Application.Clues;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    // Whoever found all three clues about Bramble's feelings can share them, and gets the kindest ending.
    internal static class ChapterTen
    {
        private const string Hatch = "ch10-hatch";
        private const string Found = "ch10-found";
        private const string Wake = "ch10-wake";
        private const string Launch = "ch10-launch";

        private static readonly StoryCondition KnowsHowBrambleFeels =
            new AllOf(new HasClue(ClueIds.UnsentLetter), new HasClue(ClueIds.EmptyFrame), new HasClue(ClueIds.ForgottenBirthday));

        public static Chapter Create() => new Chapter(
            10,
            "The Secret Bakery",
            new Quest("Save Christmas",
            [
                Talk(Hatch, "Look under Bramble's bakery stall."),
                Solve(PuzzleIds.Lift, "Get everybody down in the flour lift."),
                Talk(Found, "Go down to the secret bakery."),
                Solve(PuzzleIds.Milk, "Help to make the Wake-Up Cookie."),
                Talk(Wake, "Take the Wake-Up Cookie to Santa."),
                Talk(Launch, "See the sleigh off, by the council fire."),
            ]),
            [OpenTheHatch(), FindMrsClaus(), WakeSanta(), LaunchTheSleigh()])
        {
            Ending = "The sleigh flew, the presents landed, and nobody in the North Pole ever forgot to thank the baker again.",
        };

        private static Conversation OpenTheHatch() => new Conversation(Hatch, "here",
        [
            Line("here", Bramble, Mood.Neutral, "Here we are. Under the counter, there's a lift for my flour.", "sign", new SetFlag("lift-showing")),
            Line("sign", Waddles, Mood.Thinking, "There's a sign. \"SEVEN BUNS AT MOST.\" How many buns am I?", "three"),
            Line("three", Bramble, Mood.Thinking, "You're about three. I'm six. I'm a lot of buns.", "forgive"),
            Ask("forgive", Bramble, Mood.Worried, "{name}? What if Mrs Claus never forgives me?",
                KindChoice("\"Whatever happens, we'll be right beside you.\"", "beside"),
                Choice("\"She might be a bit cross.\"", "cross")),
            Line("beside", Bramble, Mood.Happy, "Beside me. All of you. Goodness.", "plan"),
            Line("cross", Bramble, Mood.Worried, "She'd be quite right, too.", "plan"),
            Line("plan", Elf, Mood.Thinking, "It can't carry all of us at once. We'll have to work together.", null, new SetFlag(Hatch)),
        ]);

        private static Conversation FindMrsClaus() => new Conversation(Found, "kettle",
        [
            Line("kettle", MrsClaus, Mood.Happy, "{name}! There you are, dear. I've just put the kettle on.", "right"),
            Line("right", Elf, Mood.Surprised, "Mrs Claus! Are you all right?", "chair"),
            Line("chair", MrsClaus, Mood.Neutral, "Quite all right. I've had the best chair, and a hot bun every hour.", "sorry"),
            Line("sorry", Bramble, Mood.Worried, "Mrs Claus, I'm sorry. I'm the sorriest bear in the whole world.", "saw"),
            Ask("saw", MrsClaus, Mood.Worried, "Oh, Bramble. I wish I'd known that you were so unhappy.",
                KindChoice("\"Bramble helped us, all the way here.\"", "helped"),
                Choice("\"You DID kidnap her, Bramble.\"", "did"),
                KindChoice("Show her the letter, the empty frame and the tiny cake.", "letter") with { Condition = KnowsHowBrambleFeels }),
            Line("helped", MrsClaus, Mood.Happy, "Then that's a very good start.", "recipe"),
            Line("did", MrsClaus, Mood.Neutral, "I had noticed, dear. But I've never had my cushions plumped so well.", "recipe"),
            Line("letter", MrsClaus, Mood.Worried, "You wrote to us, and never posted it. And we forgot your birthday. Oh, Bramble.", "frame"),
            Line("frame", MrsClaus, Mood.Happy, "But that frame isn't empty because we forgot. It's waiting for YOUR picture.", "mine",
                new SetFlag("feelings-shared")),
            Line("mine", Bramble, Mood.Surprised, "Baker of the Year? It was for ME? All along?", "recipe"),
            Line("recipe", MrsClaus, Mood.Happy, "Now, then! One Wake-Up Cookie. Bramble, have you got my recipe?", "page"),
            Line("page", Bramble, Mood.Worried, "It's a bit crumpled. I may have cried on it.", "cups"),
            Line("cups", MrsClaus, Mood.Thinking, "It needs four cups of moonlight milk. Exactly four! Or he'll wake up purple.", null,
                new SetFlag(Found)),
        ]);

        private static Conversation WakeSanta() => new Conversation(Wake, "open",
        [
            Line("open", Elf, Mood.Neutral, "Open wide, Santa. It's a Wake-Up Cookie!", "munch"),
            Line("munch", Santa, Mood.Sleepy, "Zzzz... munch... munch, munch...", "awake"),
            Line("awake", Santa, Mood.Surprised, "HO HO... WHOA! Is it morning? Where are my boots?", "wearing", new SetFlag("santa-awake")),
            Line("wearing", MrsClaus, Mood.Happy, "You're wearing them, dear. And it's still Christmas Eve. Just.", "fault"),
            Line("fault", Bramble, Mood.Worried, "It was my fault, Santa. I baked the sleepy cookies. I'm sorry.", "think"),
            Ask("think", Santa, Mood.Thinking, "Hmm. You've had a long night, {name}. What do you say?",
                KindChoice("\"Bramble made a mistake, and then put it right.\"", "mended"),
                Choice("\"I say Bramble does the washing-up.\"", "washing")),
            Line("mended", Santa, Mood.Happy, "Well said. That's the hardest sort of baking there is.", "thanks"),
            Line("washing", Santa, Mood.Happy, "Ho ho! For a whole year! And I'll do the drying.", "thanks"),
            Ask("thanks", Santa, Mood.Neutral, "Bramble, I've eaten your cookies for years. And I never once said THANK YOU.",
                new DialogueChoice("Light the candle on the tiny cake.", "candle") { Condition = new HasFlag("feelings-shared") }) with { NextId = "hug" },
            Line("candle", Santa, Mood.Happy, "And a very late happy birthday! Everybody, sing! Loudly!", "sung"),
            Line("sung", Bramble, Mood.Happy, "You sang for me. ALL of you. I'm going to cry in my hat.", "hug"),
            Line("hug", Bramble, Mood.Happy, "Oh! Is this a hug? It is! It's a big one!", "time"),
            Line("time", Santa, Mood.Surprised, "Now, look at the time! To the sleigh, everybody!", null, new SetFlag(Wake)),
        ]);

        private static Conversation LaunchTheSleigh() => new Conversation(Launch, "ready",
        [
            Line("ready", Thistle, Mood.Happy, "The herd is ready, Santa! Matching scarves and everything.", "dark"),
            Line("dark", Santa, Mood.Worried, "Ho ho... hmm. It's a very dark night. I can hardly see my own beard.", "lantern"),
            Line("lantern", Elf, Mood.Happy, "Then take my lantern! It's brilliant in the dark.", "front"),
            Line("front", Juniper, Mood.Neutral, "I could carry it. I could go in front. I think I'm brave enough, now.", "away"),
            Line("away", Santa, Mood.Happy, "Then up you go, Juniper! Up, Thistle! UP, UP AND AWAY!", "fly", new SetFlag("sleigh-flying")),
            Line("fly", Grub, Mood.Surprised, "Look at them go! Bye, Santa! Mind the chimneys!", "joke"),
            Line("joke", Waddles, Mood.Happy, "What do you call Santa when he's awake? On time! Well... nearly.", "buns"),
            Ask("buns", Bramble, Mood.Happy, "The last buns are out, {name}. Careful, they're hot!",
                KindChoice("\"Only if you have one with me.\"", "share"),
                Choice("\"Yes please! The biggest one!\"", "biggest")),
            Line("share", Bramble, Mood.Happy, "You said that the very first time. I've never forgotten it.", "end"),
            Line("biggest", Bramble, Mood.Happy, "The biggest it is. You've earned it!", "end"),
            Line("end", MrsClaus, Mood.Happy, "Happy Christmas, {name}. Happy Christmas, everybody!", null, new SetFlag(Launch)),
        ]);
    }
}
