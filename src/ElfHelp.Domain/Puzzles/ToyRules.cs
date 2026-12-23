namespace ElfHelp.Domain.Puzzles
{
    public sealed record Toy(string Id, string Name, string Colour);

    // Order lists toy ids from left to right.
    public abstract record ToyRule(string Text)
    {
        public abstract bool IsMetBy(IReadOnlyList<string> order);

        protected static int PlaceOf(IReadOnlyList<string> order, string toyId) => order.TakeWhile(id => id != toyId).Count();
    }

    public sealed record AtAnEnd(string Text, string ToyId) : ToyRule(Text)
    {
        public override bool IsMetBy(IReadOnlyList<string> order) => order[0] == ToyId || order[^1] == ToyId;
    }

    public sealed record NextTo(string Text, string FirstId, string SecondId) : ToyRule(Text)
    {
        public override bool IsMetBy(IReadOnlyList<string> order) => Math.Abs(PlaceOf(order, FirstId) - PlaceOf(order, SecondId)) == 1;
    }

    public sealed record JustRightOf(string Text, string ToyId, string OtherId) : ToyRule(Text)
    {
        public override bool IsMetBy(IReadOnlyList<string> order) => PlaceOf(order, ToyId) == PlaceOf(order, OtherId) + 1;
    }

    public sealed record LeftOf(string Text, string ToyId, string OtherId) : ToyRule(Text)
    {
        public override bool IsMetBy(IReadOnlyList<string> order) => PlaceOf(order, ToyId) < PlaceOf(order, OtherId);
    }
}
