using ElfHelp.Application.Clues;
using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterNine
    {
        private const string Gather = "ch9-gather";
        private const string Stories = "ch9-stories";
        private const string Echo = "ch9-echo";
        private const string Truth = "ch9-truth";

        public static Chapter Create() => new Chapter(
            9,
            "The Great Clue Council",
            new Quest("Find out who drove the sledge",
            [
                Talk(Gather, "Meet everybody at the council fire, near the workshop."),
                Solve(PuzzleIds.Alibis, "Work out where everybody was."),
                Talk(Stories, "Listen to everybody's stories."),
                Talk(Echo, "Shake the snow globe at Mrs Claus's front door."),
                Solve(PuzzleIds.Case, "Go back to the council, and name the driver."),
                Talk(Truth, "Find out why."),
            ]),
            [OpenTheCouncil(), HearTheStories(), HearTheEcho(), HearTheTruth()])
        {
            Ending = "Bramble has told the truth. Mrs Claus is right under the bakery stall, and there's a Christmas to save!",
        };

        private static Conversation OpenTheCouncil() => new Conversation(Gather, "order",
        [
            Line("order", Hoot, Mood.Neutral, "Order, order! Welcome to the Great Clue Council. Is everybody here?", "here"),
            Line("here", Grub, Mood.Happy, "We brought turnips!", "melt"),
            Line("melt", Flurry, Mood.Worried, "I'll sit back here, if that's all right. Fires make me drip.", "suspect"),
            Line("suspect", Elf, Mood.Thinking, "Somebody took Mrs Claus away. And I think it's somebody at this fire.", "gasp"),
            Ask("gasp", Juniper, Mood.Worried, "Somebody HERE? I don't like it. Everybody's looking at everybody.",
                KindChoice("\"We're still friends. We just need the truth.\"", "friends"),
                Choice("\"Nobody leaves until we know!\"", "leave")),
            Line("friends", Juniper, Mood.Happy, "Friends. Yes. I can do friends.", "where"),
            Line("leave", Waddles, Mood.Worried, "What if I need a wee?", "where"),
            Line("where", Hoot, Mood.Thinking, "Then let us begin. WHO was WHERE, when the sledge set off?", null, new SetFlag(Gather)),
        ]);

        private static Conversation HearTheStories() => new Conversation(Stories, "bath",
        [
            Line("bath", Grub, Mood.Happy, "Told you! I was in the bath. My toes are still wrinkly.", "glitter"),
            Line("glitter", Tansy, Mood.Worried, "And if there's glitter on Mrs Claus's window, that's only me.", "cocoa"),
            Line("cocoa", Tansy, Mood.Happy, "I say good night to her. She leaves me cocoa, in a thimble.", "parcel"),
            Ask("parcel", Waddles, Mood.Worried, "And I did hide a parcel. But it's a present. It's for you, {name}!",
                KindChoice("\"Then I haven't seen a thing.\"", "secret"),
                Choice("\"What is it? What is it?\"", "bells")),
            Line("secret", Waddles, Mood.Happy, "What parcel? Exactly! Oh, you ARE good at this.", "clear"),
            Line("bells", Waddles, Mood.Surprised, "Jingle bells, for your hat. Oh, fishcakes! Now I've told you.", "clear"),
            Line("clear", Elf, Mood.Thinking, "So it wasn't Grub, Tansy, Waddles, Hoot or Flurry. Who does that leave?", "globe"),
            Line("globe", Flurry, Mood.Thinking, "Your snow globe remembers things. Shake it where the clues began.", "door"),
            Line("door", Hoot, Mood.Neutral, "At the cottage door. And listen for WHO said too much, too soon.", null, new SetFlag(Stories)),
        ]);

        // Plays back what Bramble let slip in chapter 2.
        private static Conversation HearTheEcho() => new Conversation(Echo, "shake",
        [
            Line("shake", Elf, Mood.Neutral, "This is where we knocked. Shake, shake... what do you remember?", "replay"),
            Line("replay", MemoryGlobe, Mood.Neutral, "\"Brr! Cold paws, squashed buns, that note, soggy scarf...\"", "note"),
            Line("note", Elf, Mood.Surprised, "That note? But we were still outside! We hadn't FOUND the note yet!", "how",
                new FindClue(ClueIds.EarlyNoteMention)),
            Line("how", Tansy, Mood.Thinking, "Then how could anybody know there was one?", "wrote"),
            Line("wrote", Elf, Mood.Worried, "They couldn't. Not unless they wrote it.", "quiet"),
            Line("quiet", Waddles, Mood.Worried, "I know that voice. I don't want to know that voice.", "back"),
            Line("back", Bramble, Mood.Worried, "...It's getting cold. We should go back to the fire.", null, new SetFlag(Echo)),
        ]);

        private static Conversation HearTheTruth() => new Conversation(Truth, "you",
        [
            Line("you", Elf, Mood.Worried, "Bramble? It was you.", "yes"),
            Line("yes", Bramble, Mood.Worried, "...Yes. It was me. Oh, {name}. I'm so very sorry.", "bake"),
            Line("bake", Bramble, Mood.Worried, "I bake all night, every single Christmas. And nobody ever says thank you.", "nap"),
            Line("nap", Bramble, Mood.Worried, "So I put sleepy-poppy seeds in Santa's cookies. Just enough for a little nap.", "cheer"),
            Line("cheer", Bramble, Mood.Neutral, "Then I'd wake him, with a Wake-Up Cookie. And everybody would cheer for me.", "recipe"),
            Line("recipe", Elf, Mood.Thinking, "So that's why you tore out the recipe!", "writing"),
            Line("writing", Bramble, Mood.Worried, "But only Mrs Claus can bake it. And when she found out, I panicked.", "sad"),
            Ask("sad", Bramble, Mood.Worried, "You've been so nice to me. All night long. It made it so much worse.",
                KindChoice("\"You should have told us you were sad.\"", "told"),
                Choice("\"Santa ate the WHOLE PLATE, Bramble!\"", "plate")),
            Line("told", Bramble, Mood.Worried, "I did try. I'm better at buns than words.", "gentle"),
            Line("plate", Bramble, Mood.Surprised, "It was meant to be ONE cookie! Who eats the whole plate?", "gentle"),
            Line("gentle", Juniper, Mood.Neutral, "You stopped to tuck her blanket in. I saw you. That was kind.", "safe"),
            Line("safe", Elf, Mood.Worried, "Where is she now?", "under"),
            Line("under", Bramble, Mood.Neutral, "Safe and warm, in my secret bakery. It's right under my stall.", "stall"),
            Line("stall", Tansy, Mood.Surprised, "Under the STALL? But we started there!", null, new SetFlag(Truth)),
        ]);
    }
}
