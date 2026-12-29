using ProjectLogistiXX.Domain.Abstraction.Enums;

namespace ProjectLogistiXX.Presentation.Authorization
{
    public static class Policies
    {
        public const string AdminOnly = nameof(UserRole.Admin);
    }
}
