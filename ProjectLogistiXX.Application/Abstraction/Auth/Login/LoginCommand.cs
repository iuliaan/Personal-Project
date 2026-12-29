using ProjectLogistiXX.Application.Abstraction.Messaging;

namespace ProjectLogistiXX.Application.Abstraction.Auth.Login
{
    public sealed record LoginCommand(
        string Username,
        string Password) : ICommand<AuthTokensResponse>;
}
