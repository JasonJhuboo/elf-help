using ElfHelp.Domain.Puzzles;

namespace ElfHelp.Application.Puzzles
{
    public sealed class PuzzleCatalogue : IPuzzleCatalogue
    {
        public IPuzzle Create(string puzzleId) => puzzleId switch
        {
            PuzzleIds.Gears => ChapterOneGears(),
            PuzzleIds.Toys => ChapterOneToys(),
            PuzzleIds.Note => ChapterTwoNote(),
            PuzzleIds.Slide => ChapterThreeSlide(),
            PuzzleIds.Flags => ChapterThreeFlags(),
            PuzzleIds.Light => ChapterFourLight(),
            PuzzleIds.Bells => ChapterFourBells(),
            PuzzleIds.Stalls => ChapterFiveStalls(),
            PuzzleIds.Trails => ChapterFiveTrails(),
            PuzzleIds.Riddles => ChapterSixRiddles(),
            PuzzleIds.Track => ChapterSixTrack(),
            PuzzleIds.Shrink => ChapterSevenShrink(),
            PuzzleIds.Turning => ChapterSevenTurning(),
            PuzzleIds.Stars => ChapterEightStars(),
            PuzzleIds.Reflections => ChapterEightReflections(),
            PuzzleIds.Alibis => ChapterNineAlibis(),
            PuzzleIds.Case => ChapterNineCase(),
            PuzzleIds.Lift => ChapterTenLift(),
            PuzzleIds.Milk => ChapterTenMilk(),
            _ => throw new ArgumentException($"There is no puzzle '{puzzleId}'.", nameof(puzzleId)),
        };

        // Three gears along the middle turn the machine the right way; two big ones over the top turn it backwards.
        private static GearPuzzle ChapterOneGears() => new GearPuzzle(
            PuzzleIds.Gears,
            "The jumbled gears",
            new GearBoard(
                new PlacedGear(new Peg("drive", 0, 0), GearSize.Medium),
                Spin.Clockwise,
                new PlacedGear(new Peg("machine", 12, 0), GearSize.Medium),
                Spin.Clockwise,
                [new Peg("a", 3, 0), new Peg("b", 6, 0), new Peg("c", 9, 0), new Peg("d", 3, -4), new Peg("e", 9, -4)],
                [GearSize.Small, GearSize.Small, GearSize.Medium, GearSize.Large, GearSize.Large]),
            new HintLadder(
                6,
                "Gears must just touch to turn each other. Follow the turning from the drive gear.",
                "The machine must turn the same way as the drive gear. Try three gears in a straight line.",
                "Along the middle row, put a small gear, then the medium one, then the other small one."));

        private static ToySequencePuzzle ChapterOneToys()
        {
            Toy drum = new Toy("drum", "Drum", "Red");
            Toy duck = new Toy("duck", "Duck", "Yellow");
            Toy boat = new Toy("boat", "Boat", "Blue");
            Toy robot = new Toy("robot", "Robot", "Green");
            Toy train = new Toy("train", "Train", "Purple");

            return new ToySequencePuzzle(
                PuzzleIds.Toys,
                "The toy parade",
                [robot, drum, train, duck, boat],
                [
                    new AtAnEnd("The purple train goes at one end.", train.Id),
                    new JustRightOf("The yellow duck is just to the right of the red drum.", duck.Id, drum.Id),
                    new NextTo("The green robot is next to the purple train.", robot.Id, train.Id),
                    new NextTo("The blue boat is next to the green robot.", boat.Id, robot.Id),
                    new LeftOf("The red drum is somewhere left of the blue boat.", drum.Id, boat.Id),
                ],
                new HintLadder(
                    5,
                    "Start with the train. There are only two places it can go.",
                    "Put the train on the far right. Who has to stand beside it?",
                    "From the left: drum, duck, boat, robot, train."));
        }

        // The signature spells the name wrongly, which is how the elf knows the note is a fake.
        private static TornNotePuzzle ChapterTwoNote() => new TornNotePuzzle(
            PuzzleIds.Note,
            "The torn note",
            3,
            [
                "Dear Santa,",
                "I have gone away for a long rest.",
                "Please do not look for me.",
                "Do not worry one little bit.",
                "Goodbye from",
                "Mrs Clause",
            ],
            [
                new NotePiece(4, 1),
                new NotePiece(2, 0),
                new NotePiece(5, 2),
                new NotePiece(0, 3),
                new NotePiece(3, 0),
                new NotePiece(1, 1),
            ],
            new HintLadder(
                8,
                "Turn each piece until its writing is the right way up.",
                "A letter starts with 'Dear', so find that piece for the top left corner.",
                "Top row: the starts of the first lines. The signature belongs on the bottom row."));

        // Nine slides at the least.
        private static SlidePuzzle ChapterThreeSlide() => new SlidePuzzle(
            PuzzleIds.Slide,
            "Slide home, Waddles!",
            [
                "..#..S.",
                ".....##",
                ".......",
                "...#...",
                ".#.....",
                "#......",
                "##..G.#",
            ],
            new HintLadder(
                12,
                "Look at the jetty and work backwards. Where could Waddles slide from to reach it?",
                "Waddles needs to slide right along the bottom row. First, get to the left-hand side.",
                "Start again, then go: left, down, left, up, right, down, right, down, right."));

        // Only one of the page words has its double letter in the middle, one has it at the end and one has none.
        private static SignalFlagPuzzle ChapterThreeFlags() => new SignalFlagPuzzle(
            PuzzleIds.Flags,
            "The signal flags",
            "SODTREL",
            "SLED TO TREES",
            ["TREE", "LOST", "DEER"],
            new HintLadder(
                9,
                "Look for two flags the same, side by side. Which words have a double letter?",
                "In DEER the double letter is in the middle. In TREE it is at the end.",
                "The top page is TREE, the middle one is LOST and the bottom one is DEER."));

        // Six of the eight mirrors are needed, and the light crosses its own path.
        private static BeamPuzzle ChapterFourLight() => new BeamPuzzle(
            PuzzleIds.Light,
            "The crooked mirrors",
            [
                @"/#.../",
                @".\./..",
                @"G*/*.#",
                @"*\...#",
                @"..\\..",
            ],
            3,
            new HintLadder(
                6,
                "Follow the light from the moon. Turn the first mirror it touches.",
                "The light should go up, then right, then down. It needs to come back to the crystal from the right.",
                "Turn both mirrors in the second row, the one in the crystal's row, the one in the moon's row, and the right-hand one in the fifth row."));

        // The tune the kidnapper hums. The forest music plays it too.
        private static MelodyPuzzle ChapterFourBells() => new MelodyPuzzle(
            PuzzleIds.Bells,
            "The moonbells",
            ["red", "yellow", "green", "blue", "purple"],
            [[0, 2, 3], [3, 4, 3, 2], [0, 1, 2, 3, 0]],
            new HintLadder(
                2,
                "Watch which bells light up. You can listen as many times as you like.",
                "Say the colours out loud as they light up, then ring them.",
                "This bit goes: {0}."));

        // Twelve moves at the least.
        private static StallPuzzle ChapterFiveStalls() => new StallPuzzle(
            PuzzleIds.Stalls,
            "The muddled stables",
            ["RGB", "YRY", "GBY", "BRG", ""],
            3,
            new HintLadder(
                14,
                "Use the empty stall to make some space. Look for two matching scarves at the front.",
                "The two yellow scarves at the front can go into the empty stall together.",
                "Start again. Move both front yellows to the empty stall, then blue from the first stall to the third."));

        // Only one way of sharing out the trails fits every clue.
        private static TrailPuzzle ChapterFiveTrails()
        {
            HoofTrail thistle = new HoofTrail(IsBig: true, IsFarApart: true, IsChipped: false);
            HoofTrail acorn = new HoofTrail(IsBig: true, IsFarApart: false, IsChipped: true);
            HoofTrail clover = new HoofTrail(IsBig: false, IsFarApart: true, IsChipped: true);
            HoofTrail juniper = new HoofTrail(IsBig: false, IsFarApart: false, IsChipped: false);

            return new TrailPuzzle(
                PuzzleIds.Trails,
                "Whose hooves?",
                [clover, thistle, juniper, acorn],
                [
                    new Reindeer("Thistle", "has big hooves with no chips.", thistle),
                    new Reindeer("Acorn", "has a chipped hoof.", acorn),
                    new Reindeer("Clover", "was running, so the prints are far apart.", clover),
                    new Reindeer("Juniper", "is small, and was tiptoeing.", juniper),
                ],
                new HintLadder(
                    5,
                    "Start with Thistle: big hooves and no chips. Only one trail fits.",
                    "Tiptoeing makes prints that are close together. Look for small ones.",
                    "From the top: Clover, Thistle, Juniper, Acorn."));
        }

        private static RiddlePuzzle ChapterSixRiddles() => new RiddlePuzzle(
            PuzzleIds.Riddles,
            "Nub's best riddles",
            [
                new Riddle("What gets wetter the more it dries?", ["A towel", "A turnip", "A snowflake", "A fish"], 0),
                new Riddle("The more of these you take, the more you leave behind. What are they?", ["Cookies", "Socks", "Footsteps", "Fish"], 2),
                new Riddle("I copy all you do, but I run away when the lights go out. What am I?", ["A penguin", "Your shadow", "Your best friend", "A fish"], 1),
                new Riddle("I have two hands, but I can't scratch my nose. What am I?", ["A troll", "A mitten", "A fish", "A clock"], 3),
            ],
            [
                "You need one after a bath.",
                "Walk through the snow, then look behind you.",
                "It's stuck to your feet whenever it's sunny.",
                "It goes tick, tock.",
            ],
            new HintLadder(
                2,
                "Say the riddle out loud, nice and slowly.",
                "Cross out the silliest answers first. (Sorry, Waddles.)",
                "{0}"));

        // Every piece of track is used.
        private static TrackPuzzle ChapterSixTrack() => new TrackPuzzle(
            PuzzleIds.Track,
            "The muddled minecart line",
            [
                "LILLIL",
                "LLLL.L",
                ".LL...",
                ".LL...",
                "IL....",
            ],
            [3, 1, 2, 0, 1, 1, 0, 1, 2, 2, 0, 3, 0, 0, 3, 0, 1],
            4,
            1,
            new HintLadder(
                30,
                "Start beside the cart. Turn one piece at a time, so the cart rolls a bit further.",
                "The cart needs to roll over every piece. Go up to the top first, then along to the right.",
                "Right, up, right, up, left, up, left, up, right, right, down, right, up, right, right, down, out."));

        // Eleven steps at the least, changing size three times.
        private static ShrinkPuzzle ChapterSevenShrink() => new ShrinkPuzzle(
            PuzzleIds.Shrink,
            "Big and small",
            [
                ".#..#s~",
                "..s..S#",
                ".#~p~p.",
                "##.s#..",
                "#p..~#.",
                "Gs#.#.#",
            ],
            new HintLadder(
                16,
                "Look at the gate, and work backwards. What size must you be to reach it?",
                "Get small, then big again to step over the crack. Then find one more mushroom.",
                "Start again, then go: down, up, left, left, down, left, down, down, left, down, left."));

        // Eleven turns at the least.
        private static TurningPuzzle ChapterSevenTurning() => new TurningPuzzle(
            PuzzleIds.Turning,
            "Turn the world",
            [
                ".#..#G.",
                "#..#...",
                "#....##",
                ".#.....",
                ".#..##.",
                "......#",
                "....#K.",
            ],
            new HintLadder(
                14,
                "Before you turn, think which side will be at the bottom.",
                "Get the key into the corner beside the keyhole first. Then one more turn drops it in.",
                "Start again. Turn left twice, right four times, left, right, left, then right twice."));

        // Only the tail and the chest have an odd number of lines, so the drawing must run from one to the other.
        private static StarMapPuzzle ChapterEightStars() => new StarMapPuzzle(
            PuzzleIds.Stars,
            "The Great Reindeer",
            [
                new Star(32, 36),
                new Star(15, 11),
                new Star(32, 20),
                new Star(50, 9),
                new Star(9, 47),
                new Star(38, 58),
                new Star(77, 54),
                new Star(92, 40),
                new Star(29, 91),
                new Star(85, 91),
                new Star(59, 68),
            ],
            [
                new StarLine(0, 1),
                new StarLine(1, 2),
                new StarLine(2, 3),
                new StarLine(3, 0),
                new StarLine(0, 4),
                new StarLine(4, 5),
                new StarLine(5, 0),
                new StarLine(5, 6),
                new StarLine(6, 10),
                new StarLine(10, 5),
                new StarLine(5, 8),
                new StarLine(8, 10),
                new StarLine(10, 9),
                new StarLine(9, 6),
                new StarLine(6, 7),
            ],
            new HintLadder(
                3,
                "Count the lines at each star. Which one has only one line?",
                "Start at star 8, the tip of the tail, and finish at star 6, the chest.",
                "8, 7, 10, 11, 7, 6, 11, 9, 6, 1, 2, 3, 4, 1, 5, 6."));

        // One frozen pane from every set of reflections, so there is only one answer.
        private static ReflectionPuzzle ChapterEightReflections() => new ReflectionPuzzle(
            PuzzleIds.Reflections,
            "The ice window",
            [
                "....B.",
                "..P.Y.",
                ".P.Y.G",
                "B.....",
                "..G..P",
            ],
            new HintLadder(
                2,
                "Pretend to fold the window down the middle. Panes that touch must match.",
                "Now fold it top to bottom as well. All four corners must be the same colour.",
                "Top row: pink, blue, green, green, blue, pink. Next: blue, yellow, pink, pink, yellow, blue."));

        // Only one way of sharing out the places fits every rule.
        private static AlibiPuzzle ChapterNineAlibis()
        {
            const string bath = "In the bath";
            const string bay = "On the frozen bay";
            const string peak = "On Aurora Peak";
            const string bells = "By the moonbells";
            const string globes = "Polishing globes";

            return new AlibiPuzzle(
                PuzzleIds.Alibis,
                "Who was where?",
                ["Waddles", "Tansy", "Grub", "Hoot", "Flurry"],
                [bath, bay, peak, bells, globes],
                [
                    new AlibiRule("Nobody with wings went near the bath.", ["Waddles", "Tansy", "Hoot"], [bath]),
                    new AlibiRule("Flurry is made of snow, so no hot baths, and no ice that sticks.", ["Flurry"], [bath, bay]),
                    new AlibiRule("Whoever was on Aurora Peak flew there. Penguins can't fly.", ["Waddles", "Grub", "Flurry"], [peak]),
                    new AlibiRule("Tansy hates the cold, so no mountains and no ice.", ["Tansy"], [peak, bay]),
                    new AlibiRule("Only a fairy can find the moonbells in the dark.", ["Waddles", "Grub", "Hoot", "Flurry"], [bells]),
                ],
                new HintLadder(
                    2,
                    "Start with the bath. Who hasn't got wings, and won't melt?",
                    "Grub was in the bath. Now, who could fly up a mountain and not mind the cold?",
                    "Grub: bath. Hoot: Aurora Peak. Tansy: moonbells. Waddles: the bay. Flurry: polishing."));
        }

        private static CasePuzzle ChapterNineCase() => new CasePuzzle(
            PuzzleIds.Case,
            "Name the driver",
            [
                new CaseClue("Cinnamon crumbs by Santa's chair"),
                new CaseClue("Giant boot prints", "Those were the trolls, carrying the bath."),
                new CaseClue("A page torn from the recipe book"),
                new CaseClue("Fairy glitter on the window", "That was Tansy, saying good night."),
                new CaseClue("A trail of flour"),
                new CaseClue("Somebody big and round, hurrying"),
                new CaseClue("A penguin's secret parcel", "That was Waddles, hiding a present."),
                new CaseClue("A tall, puffy shape on a head"),
                new CaseClue("A flight at midnight", "That was Professor Hoot, going to Star Club."),
                new CaseClue("Knowing about the note too soon"),
            ],
            [
                new Suspect("Waddles", "Waddles was spinning on the ice, and is much too small."),
                new Suspect("Tansy", "Tansy is tiny! She'd fit in the driver's pocket."),
                new Suspect("Hoot", "Professor Hoot was up on Aurora Peak, drawing stars."),
                new Suspect("Bramble"),
                new Suspect("Grub", "Grub is big and round, but was stuck in the bath all night."),
                new Suspect("Nub", "Nub was busy pulling Grub out of the bath."),
                new Suspect("Flurry", "Flurry is big and round, but would melt beside an oven."),
                new Suspect("Thistle", "Thistle has hooves. You can't stir cinnamon buns with hooves."),
                new Suspect("Juniper", "Juniper SAW the driver go past."),
            ],
            new HintLadder(
                3,
                "Four of the clues have been explained already. Think back to everybody's stories.",
                "Flour, cinnamon, a recipe. What does this person do all day?",
                "Big and round, with a tall, puffy hat. And at the cottage door, before you found the note."));

        // Seven rides at the least.
        private static LiftPuzzle ChapterTenLift() => new LiftPuzzle(
            PuzzleIds.Lift,
            "The flour lift",
            [new Rider("Bramble", 6), new Rider("You", 4), new Rider("Waddles", 3), new Rider("Tansy", 1, false)],
            7,
            new HintLadder(
                8,
                "Somebody has to bring the lift back up. So send two down, and let one come back.",
                "Bramble is so heavy that nearly everybody else must wait. Somebody else must already be down there.",
                "You and Waddles down. Waddles up. Bramble down. You up. You and Waddles down. Waddles up, then down with Tansy."));

        // Six moves at the least.
        private static MeasurePuzzle ChapterTenMilk() => new MeasurePuzzle(
            PuzzleIds.Milk,
            "Moonlight milk",
            5,
            3,
            4,
            new HintLadder(
                8,
                "Fill the big jug, then pour from it into the little one. What's left behind?",
                "Now you have 2 cups. Empty the little jug, and keep those 2 cups in it.",
                "Fill big, pour into little, empty little, pour into little, fill big, pour into little."));
    }
}
