namespace ProjectLogistiXX.Application.Abstraction.Messaging
{
    public sealed record Unit
    {
        public static Unit Value { get; } = new();

        private Unit() { }
    }
}
