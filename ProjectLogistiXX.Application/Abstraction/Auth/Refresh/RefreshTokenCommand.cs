using ProjectLogistiXX.Application.Abstraction.Messaging;

namespace ProjectLogistiXX.Application.Abstraction.Auth.Refresh
{
    public sealed record RefreshTokenCommand(string RefreshToken) : ICommand<AuthTokensResponse>;
}
