using ProjectLogistiXX.Application.Abstraction.Messaging;

namespace ProjectLogistiXX.Application.Abstraction.Auth.Logout
{
    public sealed record LogoutCommand(string RefreshToken) : ICommand<Unit>;
}
