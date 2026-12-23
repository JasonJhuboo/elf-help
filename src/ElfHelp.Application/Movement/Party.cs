using ElfHelp.Domain;

namespace ElfHelp.Application.Movement
{
    // Name matches the friend's model in wwwroot/js/cast.js. Those further back trail by a longer way.
    public sealed record Companion(string Name, GroundVector StartBesideElf, double TrailDistance);

    public sealed record FriendPose(string Name, ElfPose Pose);

    // Everyone who walks with the elf. Each keeps clear of the friends before them in the line.
    public sealed class Party
    {
        private readonly List<(string Name, Follower Follower)> friends = [];

        public Party(IWalkableArea area, GroundVector elf, IEnumerable<Companion> companions)
        {
            foreach (Companion companion in companions)
            {
                IWalkableArea room = new RoomBesideFriends(area, [.. friends.Select(friend => friend.Follower)]);
                GroundVector start = room.KeepClear(elf + companion.StartBesideElf, Follower.Radius);
                friends.Add((companion.Name, new Follower(room, start, companion.TrailDistance)));
            }
        }

        public IReadOnlyList<FriendPose> Advance(View view, double elapsedSeconds) =>
            [.. friends.Select((friend, place) => new FriendPose(friend.Name, friend.Follower.Advance(WithFriendsBefore(place, view), elapsedSeconds)))];

        public void Settle(View view)
        {
            for (int place = 0; place < friends.Count; place++)
            {
                friends[place].Follower.Settle(WithFriendsBefore(place, view));
            }
        }

        private View WithFriendsBefore(int place, View view) =>
            view with { People = [.. view.People, .. friends.Take(place).Select(friend => friend.Follower.Position)] };

        private sealed class RoomBesideFriends : IWalkableArea
        {
            private const double FriendRadius = 0.6;

            private readonly IWalkableArea area;
            private readonly IReadOnlyList<Follower> friends;

            public RoomBesideFriends(IWalkableArea area, IReadOnlyList<Follower> friends)
            {
                this.area = area;
                this.friends = friends;
            }

            public GroundVector KeepClear(GroundVector position, double walkerRadius) =>
                area.KeepClear(friends.Aggregate(position, (current, friend) => PushAwayFrom(friend.Position, current, FriendRadius + walkerRadius)), walkerRadius);

            private static GroundVector PushAwayFrom(GroundVector friend, GroundVector position, double closest)
            {
                GroundVector offset = position - friend;
                return offset.Length >= closest ? position : friend + (offset.DirectionOr(new GroundVector(-1, 0)) * closest);
            }
        }
    }
}
