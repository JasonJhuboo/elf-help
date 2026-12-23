using ElfHelp.Application.Clues;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterTwo
    {
        private const string Knock = "ch2-knock";
        private const string Search = "ch2-search";
        private const string Read = "ch2-read";
        private const string Recipe = "ch2-recipe";
        private const string Trail = "ch2-trail";
        private const string MentionedNote = "bramble-mentioned-note";

        public static Chapter Create() => new Chapter(
            2,
            "Mrs Claus's Cottage",
            new Quest("Find out what happened",
            [
                Talk(Knock, "Knock at the door of Mrs Claus's cottage."),
                Talk(Search, "Look around the tea table."),
                Solve(PuzzleIds.Note, "Put the torn note back together."),
                Talk(Read, "Read the note."),
                Talk(Recipe, "Check the recipe book on the shelf."),
                Talk(Trail, "Search the garden."),
            ]),
            [KnockAtDoor(), SearchTable(), ReadNote(), CheckRecipeBook(), FollowTrail()])
        {
            Ending = "The note was a fake, a recipe is missing, and somebody is signalling from the harbour.",
        };

        private static Conversation KnockAtDoor() => new Conversation(Knock, "cottage",
        [
            Line("cottage", Elf, Mood.Neutral, "Here's her cottage. All the windows are dark.", "list"),
            Line("list", Bramble, Mood.Worried, "Brr! Cold paws, squashed buns, that note, soggy scarf... what a night!", "shiver",
                new SetFlag(MentionedNote)),
            Ask("shiver", Bramble, Mood.Worried, "My teeth are chattering so much they're playing a tune.",
                KindChoice("Wrap your scarf round Bramble.", "warm"),
                Choice("Knock very, very loudly.", "bang")),
            Line("warm", Bramble, Mood.Happy, "Oh! It only goes halfway round me, but it's the warm half. Thank you.", "nobody"),
            Line("bang", Bramble, Mood.Surprised, "Goodness! You've woken a snowman.", "nobody"),
            Line("nobody", Elf, Mood.Thinking, "Knock, knock... Nobody's answering.", "ajar"),
            Line("ajar", Elf, Mood.Worried, "Wait. The door's already open a crack. Let's peep inside.", null, new SetFlag(Knock)),
        ]);

        private static Conversation SearchTable() => new Conversation(Search, "chair",
        [
            Line("chair", Elf, Mood.Surprised, "Her chair's tipped right over!", "tea"),
            Line("tea", Elf, Mood.Thinking, "And her tea is stone cold, with a skin on top. Yuck.", "upset"),
            Ask("upset", Bramble, Mood.Worried, "Mrs Claus never leaves a mess. I don't like this one bit.",
                KindChoice("Hold Bramble's paw. \"We'll find her.\"", "paw"),
                Choice("Crawl under the table for clues.", "under")),
            Line("paw", Bramble, Mood.Happy, "You're a good egg, {name}. A small, pointy-eared egg.", "scraps"),
            Line("under", Elf, Mood.Neutral, "Ow! Found the table leg. With my head.", "scraps"),
            Line("scraps", Elf, Mood.Thinking, "Look, scraps of torn paper! With writing on. Let's piece them together.", null,
                new SetFlag(Search)),
        ]);

        private static Conversation ReadNote() => new Conversation(Read, "read",
        [
            Line("read", Elf, Mood.Worried, "\"Dear Santa, I have gone away for a long rest. Please do not look for me.\"", "gone"),
            Line("gone", Bramble, Mood.Neutral, "Well... maybe she fancied a holiday?", "name"),
            Line("name", Elf, Mood.Thinking, "Hang on. Look at the name at the bottom: \"Mrs Clause\".", "letter"),
            Line("letter", Elf, Mood.Surprised, "Clause with an E! Nobody spells their own name wrong.", "fake"),
            Line("fake", Bramble, Mood.Surprised, "Well, butter my crumpets. So it is!", "promise"),
            Line("promise", Elf, Mood.Happy, "She didn't write this. So we ARE going to look for her!", null, new SetFlag(Read)),
        ]);

        private static Conversation CheckRecipeBook() => new Conversation(Recipe, "book",
        [
            Line("book", Elf, Mood.Neutral, "Her big recipe book. It smells of toffee.", "torn"),
            Line("torn", Elf, Mood.Surprised, "A page has been torn out! You can see the jaggy edge.", "which"),
            Line("which", Bramble, Mood.Worried, "Torn? A recipe book? That's the worst thing I've heard all night.", "worst"),
            Line("worst", Elf, Mood.Neutral, "Worse than Mrs Claus going missing?", "second"),
            Line("second", Bramble, Mood.Worried, "All right, second worst.", "noted"),
            Line("noted", Elf, Mood.Thinking, "Who would want just one page? Into the Clue Book it goes.", null,
                new FindClue(ClueIds.MissingRecipePage), new SetFlag(Recipe)),
        ]);

        private static Conversation FollowTrail() => new Conversation(Trail, "white",
        [
            Line("white", Elf, Mood.Surprised, "There's a white trail across the snow. That's not frost. It's flour!", "quick"),
            Line("quick", Bramble, Mood.Surprised, "Flour? Out here? What a waste! That's four good loaves, that is.", "answer"),
            Ask("answer", Bramble, Mood.Worried, "Sorry. I get upset about flour. Mostly when I'm peckish.",
                KindChoice("\"Then have a bun. You've earned it.\"", "bun"),
                Choice("\"You're upset about FLOUR?\"", "fuss")),
            Line("bun", Bramble, Mood.Happy, "You saved me one? That's the nicest thing. Half each!", "harbour"),
            Line("fuss", Bramble, Mood.Happy, "You should see me when the milk goes off.", "harbour"),
            Line("harbour", Elf, Mood.Thinking, "The flour goes all the way down the hill, towards the harbour.", "light",
                new FindClue(ClueIds.FlourTrail)),
            Line("light", Elf, Mood.Surprised, "Look! A lamp is blinking down there. Someone is signalling!", "go"),
            Line("go", Bramble, Mood.Worried, "At this time of night? Oh, my whiskers. Lead the way.", null, new SetFlag(Trail)),
        ]);
    }
}
