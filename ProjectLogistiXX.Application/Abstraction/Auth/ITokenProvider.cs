using ProjectLogistiXX.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectLogistiXX.Application.Abstraction.Auth
{

    public sealed record AccessToken(
        string Token,
        DateTime ExpiresAt
    );

    public sealed record RefreshTokenValue(
        string Token,
        string Hash,
        DateTime ExpiresAt
    );
    public interface ITokenProvider
    {
        AccessToken CreateAccessToken(User user);
        RefreshTokenValue CreateRefreshToken();
        string HashRefreshToken(string refreshToken);
    }
}
