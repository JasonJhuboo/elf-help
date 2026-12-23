using ElfHelp.Application.Puzzles;
using ElfHelp.Domain.Dialogue;
using ElfHelp.Domain.Quests;
using ElfHelp.Domain.Story;
using static ElfHelp.Application.Content.Script;

namespace ElfHelp.Application.Content
{
    internal static class ChapterSix
    {
        private const string Door = "ch6-door";
        private const string Confession = "ch6-grub";
        private const string Cart = "ch6-cart";
        private const string Ride = "ch6-ride";

        public static Chapter Create() => new Chapter(
            6,
            "Trouble in the Troll Tunnels",
            new Quest("Find out if the trolls did it",
            [
                Talk(Door, "Find a troll to ask."),
                Solve(PuzzleIds.Riddles, "Answer Nub's riddles."),
                Talk(Confession, "Ask Grub about the boot prints."),
                Talk(Cart, "Look at the minecart line."),
                Solve(PuzzleIds.Track, "Mend the minecart track."),
                Talk(Ride, "Climb into the minecart."),
            ]),
            [KnockOnTheDoor(), HearTheConfession(), LookAtTheLine(), RideTheCart()])
        {
            Ending = "The trolls only ever took a bath. But the sledge driver paid their toll with buns, still warm from the oven.",
        };

        private static Conversation KnockOnTheDoor() => new Conversation(Door, "halt",
        [
            Line("halt", Nub, Mood.Surprised, "Halt! Who goes there? Is it dinner?", "elf"),
            Line("elf", Elf, Mood.Neutral, "I'm {name}. I'm an elf. Please don't eat me.", "eat"),
            Line("eat", Nub, Mood.Surprised, "Eat you? Yuck! We only eat turnips. And socks.", "door"),
            Line("door", Elf, Mood.Neutral, "May we come in? We're looking for Mrs Claus.", "riddles"),
            Ask("riddles", Nub, Mood.Worried, "Not without doing my riddles. Nobody ever wants to do my riddles.",
                KindChoice("\"I'd love to hear them!\"", "love"),
                Choice("\"Do we have to?\"", "have")),
            Line("love", Nub, Mood.Happy, "Really? REALLY? I've been saving them for eleven years!", "ready"),
            Line("have", Nub, Mood.Happy, "Yes! It's the rule. I made it up just now.", "ready"),
            Line("ready", Waddles, Mood.Happy, "I'm brilliant at riddles. The answer is always fish.", null, new SetFlag(Door)),
        ]);

        private static Conversation HearTheConfession() => new Conversation(Confession, "sorry",
        [
            Line("sorry", Grub, Mood.Worried, "All right, all right! It was us! We did it! We're ever so sorry!", "did"),
            Line("did", Elf, Mood.Surprised, "You kidnapped Mrs Claus?", "tub"),
            Line("tub", Grub, Mood.Surprised, "What? No! We borrowed her bathtub.", "prints"),
            Line("prints", Grub, Mood.Worried, "That's why there's boot prints by the bridge. It was very heavy.", "stuck"),
            Ask("stuck", Grub, Mood.Worried, "Then I got stuck in it. All night long. I missed everything.",
                KindChoice("\"Poor you! Did it hurt?\"", "poor"),
                Choice("\"Stuck in a bath? All night?\"", "laugh")),
            Line("poor", Grub, Mood.Happy, "Only my feelings. You're a kind little thing.", "alibi"),
            Line("laugh", Grub, Mood.Neutral, "It's not funny. Well. It's a bit funny.", "alibi"),
            Line("alibi", Elf, Mood.Thinking, "So Grub was in the bath, and Nub was pulling. It can't have been the trolls.", "sledge"),
            Line("sledge", Nub, Mood.Thinking, "A sledge came through, though! It had to pay our toll.", "buns"),
            Line("buns", Nub, Mood.Happy, "It paid in cinnamon buns. A whole dozen! They were still warm!", "still"),
            Line("still", Bramble, Mood.Worried, "Lots of people have buns. Buns are very common.", null, new SetFlag(Confession)),
        ]);

        private static Conversation LookAtTheLine() => new Conversation(Cart, "line",
        [
            Line("line", Grub, Mood.Neutral, "The driver put the sledge on our minecart, and off they rolled.", "where"),
            Line("where", Elf, Mood.Happy, "Where does the line go?", "globes"),
            Line("globes", Grub, Mood.Thinking, "Snow Globe Village. But the track's all in bits now.", "tansy"),
            Line("tansy", Tansy, Mood.Thinking, "Somebody turned every piece round. They didn't want us to follow!", "fix"),
            Line("fix", Elf, Mood.Happy, "Then we'll turn them all back!", null, new SetFlag(Cart)),
        ]);

        private static Conversation RideTheCart() => new Conversation(Ride, "room",
        [
            Line("room", Waddles, Mood.Happy, "Bagsy the front! I'm the most streamlined.", "bath"),
            Ask("bath", Nub, Mood.Worried, "Will Mrs Claus be cross about her bath?",
                KindChoice("\"Not if you say sorry. I'll come with you.\"", "come"),
                Choice("\"I would be.\"", "cross")),
            Line("come", Nub, Mood.Happy, "You would? Then I'll scrub it till it sparkles.", "all"),
            Line("cross", Nub, Mood.Worried, "Oh. I'd better scrub it, then.", "all"),
            Line("all", Grub, Mood.Happy, "All aboard! Keep your elbows in! And your ears!", "go"),
            Line("go", Elf, Mood.Surprised, "Here we gooooooo!", null, new SetFlag(Ride)),
        ]);
    }
}
