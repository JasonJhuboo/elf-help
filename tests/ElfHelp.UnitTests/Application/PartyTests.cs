using ElfHelp.Application.Movement;
using ElfHelp.Domain;
using FakeItEasy;

namespace ElfHelp.UnitTests.Application
{
    public sealed class PartyTests
    {
        private readonly IWalkableArea area = A.Fake<IWalkableArea>();
        private readonly Party party;

        public PartyTests()
        {
            A.CallTo(() => area.KeepClear(A<GroundVector>._, A<double>._)).ReturnsLazily((GroundVector position, double _) => position);
            party = new Party(area, GroundVector.Zero,
            [
                new Companion("Bramble", new GroundVector(1.2, 0.3), 1.9),
                new Companion("Waddles", new GroundVector(-1.2, 0.3), 2.8),
            ]);
        }

        [Theory]
        [InlineData(1, 0)]
        [InlineData(-1, 0)]
        [InlineData(0, 1)]
        [InlineData(0, -1)]
        public void Advance_ElfWalksAndStops_FriendsFollowWithoutOverlappingOrHidingTheElf(double x, double z)
        {
            GroundVector elf = GroundVector.Zero;
            IReadOnlyList<FriendPose> poses = [];
            for (int frame = 0; frame < 120; frame++)
            {
                elf += frame < 70 ? new GroundVector(x, z) * 0.15 : GroundVector.Zero;
                poses = party.Advance(new View(elf, null, []), 0.05);
            }

            GroundVector[] places = [.. poses.Select(friend => new GroundVector(friend.Pose.X, friend.Pose.Z))];
            Assert.Equal(["Bramble", "Waddles"], poses.Select(friend => friend.Name));
            Assert.True(places[0].DistanceTo(places[1]) > 0.8, $"{places[0]} and {places[1]} overlap");
            Assert.All(places, place => Assert.InRange(place.DistanceTo(elf), 1, 4.5));
            Assert.DoesNotContain(places, place => place.Z > elf.Z + 0.2 && Math.Abs(place.X - elf.X) < 0.9);
        }

        [Fact]
        public void Settle_SomebodyStandsNearby_FriendsStartInPlaceAndStayThere()
        {
            View view = new View(GroundVector.Zero, null, []) { People = [new GroundVector(1.4, -0.4)] };

            party.Settle(view);

            GroundVector[] first = Places(party.Advance(view, 0.05));
            GroundVector[] last = Enumerable.Range(0, 60).Select(_ => Places(party.Advance(view, 0.05))).ToArray()[^1];
            Assert.All(first.Zip(last), pair => Assert.InRange(pair.First.DistanceTo(pair.Second), 0, 0.3));
            Assert.All(first, place => Assert.True(place.DistanceTo(view.People[0]) > 0.9, $"Started at {place}, on top of somebody"));
        }

        private static GroundVector[] Places(IReadOnlyList<FriendPose> poses) => [.. poses.Select(friend => new GroundVector(friend.Pose.X, friend.Pose.Z))];
    }
}
