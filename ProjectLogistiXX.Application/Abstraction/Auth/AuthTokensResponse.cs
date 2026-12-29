namespace ProjectLogistiXX.Application.Abstraction.Auth
{
    public sealed record AuthTokensResponse(
        string AccessToken,
        string RefreshToken,
        DateTime AccessTokenExpiration);
}
