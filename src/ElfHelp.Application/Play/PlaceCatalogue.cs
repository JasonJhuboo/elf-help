using ElfHelp.Application.Areas;
using ElfHelp.Domain;

namespace ElfHelp.Application.Play
{
    public sealed class PlaceCatalogue : IPlaceCatalogue
    {
        private static readonly Spot Bramble = new Spot(AreaIds.Square, new GroundVector(2.0, -0.7), 1.9, 2.95, "Talk to Bramble");
        private static readonly Spot ToyMachine = new Spot(AreaIds.Workshop, new GroundVector(-3.6, -1.1), 2.4, 2.75, "Use the toy machine");
        private static readonly Spot Jetty = new Spot(AreaIds.Harbour, new GroundVector(1.0, -3.6), 1.7, 2.2, "Call to the penguin");
        private static readonly Spot TeaTable = new Spot(AreaIds.Cottage, new GroundVector(0, 0.2), 1.6, 1.9, "Look at the tea table");

        private static readonly Spot FlagMast = new Spot(AreaIds.Harbour, new GroundVector(3.6, -0.5), 1.7, 3.9, "Read the signal flags");

        private static readonly Spot Crystal = new Spot(AreaIds.Forest, new GroundVector(-0.6, -2.9), 2.0, 3.3, "Talk to Tansy");
        private static readonly Spot Moonbells = new Spot(AreaIds.Grove, new GroundVector(0, -1.4), 1.8, 2.9, "Listen to the moonbells");
        private static readonly Spot Thistle = new Spot(AreaIds.Stables, new GroundVector(0.5, -0.3), 1.9, 2.6, "Talk to Thistle");

        private static readonly Spot TrollDoor = new Spot(AreaIds.Tunnels, new GroundVector(0.9, -2.0), 1.8, 2.0, "Talk to the troll");
        private static readonly Spot Minecart = new Spot(AreaIds.TrollHall, new GroundVector(3.7, -1.9), 2.1, 2.2, "Look at the minecart line");
        private static readonly Spot Flurry = new Spot(AreaIds.Globes, new GroundVector(2.9, -1.3), 1.9, 2.5, "Talk to Flurry");
        private static readonly Spot ClockTower = new Spot(AreaIds.GlobeVillage, new GroundVector(0, -3.6), 2.4, 4.2, "Look at the clock tower");
        private static readonly Spot Hoot = new Spot(AreaIds.Peak, new GroundVector(-0.2, -1.2), 1.7, 2.3, "Talk to Professor Hoot");
        private static readonly Spot IceWindow = new Spot(AreaIds.Peak, new GroundVector(3.1, -2.6), 2.3, 3.7, "Colour in the ice window");

        private static readonly Spot CouncilFire = new Spot(AreaIds.Council, new GroundVector(0, -0.6), 2.4, 2.7, "Join the council");
        private static readonly Spot FlourLift = new Spot(AreaIds.Square, new GroundVector(3.2, 0.1), 2.0, 2.6, "Look under the stall");
        private static readonly Spot MrsClaus = new Spot(AreaIds.Bakery, new GroundVector(2.4, -0.7), 1.8, 2.8, "Talk to Mrs Claus");

        private static readonly IReadOnlyDictionary<string, Spot> Spots = new Dictionary<string, Spot>
        {
            ["ch1-bakery"] = Bramble,
            ["ch1-santa"] = new Spot(AreaIds.Workshop, new GroundVector(2.9, -1.1), 1.9, 2.95, "Wake Santa up"),
            ["ch1-alarm"] = Bramble,
            ["ch1-gears"] = ToyMachine,
            ["ch1-machine"] = ToyMachine,
            ["ch1-toys"] = ToyMachine,
            ["ch1-lantern"] = ToyMachine,
            ["ch2-knock"] = new Spot(AreaIds.Garden, new GroundVector(0.4, -1.9), 1.2, 2.7, "Knock on the door"),
            ["ch2-search"] = TeaTable,
            ["ch2-note"] = TeaTable with { Prompt = "Mend the torn note" },
            ["ch2-read"] = TeaTable with { Prompt = "Read the note" },
            ["ch2-recipe"] = new Spot(AreaIds.Cottage, new GroundVector(2.9, -2.4), 1.5, 2.7, "Look at the recipe book"),
            ["ch2-trail"] = new Spot(AreaIds.Garden, new GroundVector(4.6, 0.6), 1.5, 1.5, "Look at the white trail"),
            ["ch3-hello"] = Jetty with { Prompt = "Call to the penguin" },
            ["ch3-slide"] = Jetty with { Prompt = "Help Waddles slide home" },
            ["ch3-waddles"] = new Spot(AreaIds.Harbour, new GroundVector(2.5, 0.2), 1.7, 1.7, "Talk to Waddles"),
            ["ch3-flags"] = FlagMast,
            ["ch3-skates"] = FlagMast with { Prompt = "Read out the message" },
            ["ch3-tracks"] = new Spot(AreaIds.Bay, new GroundVector(-4.4, -4.4), 1.6, 1.4, "Look at the tracks"),
            ["ch4-tansy"] = new Spot(AreaIds.Forest, new GroundVector(0.9, -1.4), 1.9, 1.9, "Talk to the fairy"),
            ["ch4-light"] = Crystal with { Prompt = "Turn the mirrors" },
            ["ch4-path"] = Crystal,
            ["ch4-bells"] = Moonbells,
            ["ch4-dust"] = Moonbells with { Prompt = "Talk about the tune" },
            ["ch4-log"] = new Spot(AreaIds.Forest, new GroundVector(-6.6, -0.6), 2.4, 1.9, "Sprinkle fairy dust"),
            ["ch5-panic"] = Thistle,
            ["ch5-stalls"] = Thistle with { Prompt = "Sort out the reindeer" },
            ["ch5-missing"] = Thistle,
            ["ch5-trails"] = new Spot(AreaIds.Ridge, new GroundVector(1.4, 1.4), 1.6, 1.3, "Look at the hoofprints"),
            ["ch5-juniper"] = new Spot(AreaIds.Ridge, new GroundVector(-7.2, 3.1), 2.0, 2.6, "Talk to Juniper"),
            ["ch5-tunnel"] = new Spot(AreaIds.Ridge, new GroundVector(4.8, -4.8), 1.6, 3.6, "Look into the tunnel"),
            ["ch6-door"] = TrollDoor,
            ["ch6-riddles"] = TrollDoor with { Prompt = "Answer the riddles" },
            ["ch6-grub"] = new Spot(AreaIds.TrollHall, new GroundVector(-0.5, -1.3), 1.9, 2.7, "Talk to Grub"),
            ["ch6-cart"] = Minecart,
            ["ch6-track"] = Minecart with { Prompt = "Mend the track" },
            ["ch6-ride"] = Minecart with { Prompt = "Climb into the minecart" },
            ["ch7-flurry"] = Flurry,
            ["ch7-shrink"] = new Spot(AreaIds.Globes, new GroundVector(-2.3, -0.6), 1.6, 1.4, "Use the magic mushrooms"),
            ["ch7-village"] = ClockTower,
            ["ch7-turning"] = ClockTower with { Prompt = "Turn the globe" },
            ["ch7-replay"] = ClockTower with { Prompt = "Watch the memory" },
            ["ch7-gift"] = Flurry,
            ["ch8-hoot"] = Hoot,
            ["ch8-stars"] = new Spot(AreaIds.Peak, new GroundVector(-1.7, 0.2), 1.5, 2.0, "Look at the star map"),
            ["ch8-lens"] = Hoot,
            ["ch8-reflections"] = IceWindow,
            ["ch8-lights"] = new Spot(AreaIds.Peak, new GroundVector(0.7, -5.6), 1.6, 1.6, "Watch the Northern Lights"),
            ["ch8-home"] = new Spot(AreaIds.Peak, new GroundVector(5.4, 1.4), 1.6, 1.5, "Look over the edge"),
            ["ch9-gather"] = CouncilFire,
            ["ch9-alibis"] = CouncilFire with { Prompt = "Work out who was where" },
            ["ch9-stories"] = CouncilFire with { Prompt = "Listen to the stories" },
            ["ch9-echo"] = new Spot(AreaIds.Garden, new GroundVector(0.4, -1.9), 1.3, 2.7, "Shake the snow globe"),
            ["ch9-case"] = CouncilFire with { Prompt = "Name the driver" },
            ["ch9-truth"] = CouncilFire with { Prompt = "Talk to Bramble" },
            ["ch10-hatch"] = FlourLift,
            ["ch10-lift"] = FlourLift with { Prompt = "Use the flour lift" },
            ["ch10-found"] = MrsClaus,
            ["ch10-milk"] = new Spot(AreaIds.Bakery, new GroundVector(-1.7, -0.5), 1.8, 2.3, "Measure the milk"),
            ["ch10-wake"] = new Spot(AreaIds.Workshop, new GroundVector(2.9, -1.1), 2.0, 2.95, "Give Santa the cookie"),
            ["ch10-launch"] = new Spot(AreaIds.Council, new GroundVector(0.4, -1.1), 3.0, 3.0, "Wave the sleigh off"),
            ["find-owl"] = new Spot(AreaIds.Forest, new GroundVector(6.6, 1.4), 1.8, 2.3, "Talk to Professor Hoot"),
            ["find-birthday"] = new Spot(AreaIds.Square, new GroundVector(6.1, -2.7), 1.6, 1.5, "Lift the sacks with fairy dust"),
            ["find-letter"] = new Spot(AreaIds.Stables, new GroundVector(-4.1, 0.9), 1.6, 1.3, "Lift the hay with fairy dust"),
            ["find-pawprint"] = new Spot(AreaIds.Square, new GroundVector(5.0, -0.9), 1.1, 0.6, "What's this?"),
            ["find-glitter"] = new Spot(AreaIds.Cottage, new GroundVector(0.75, -2.6), 1.2, 1.6, "Look at the window"),
            ["find-frame"] = new Spot(AreaIds.Cottage, new GroundVector(-0.95, -2.6), 1.2, 1.9, "Look at the picture frame"),
            ["find-boot-prints"] = new Spot(AreaIds.Garden, new GroundVector(-4.2, 3.2), 1.2, 0.6, "What's this?"),
            ["find-parcel"] = new Spot(AreaIds.Harbour, new GroundVector(-1.5, 0.5), 1.2, 1.3, "Look behind the crates"),
            ["find-receipt"] = new Spot(AreaIds.Bay, new GroundVector(5.4, 3.0), 1.2, 0.6, "What's this?"),
            ["find-ribbon"] = new Spot(AreaIds.Square, new GroundVector(-5.3, 3.8), 1.2, 0.6, "What's this?"),
        };

        public Spot Find(string targetId) => Spots[targetId];
    }
}
