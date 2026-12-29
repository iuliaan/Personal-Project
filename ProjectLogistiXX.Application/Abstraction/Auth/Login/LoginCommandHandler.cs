using Microsoft.EntityFrameworkCore;
using ProjectLogistiXX.Application.Abstraction.Data;
using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Domain.Abstraction;
using ProjectLogistiXX.Domain.Entities;
using ProjectLogistiXX.Domain.Interfaces;

namespace ProjectLogistiXX.Application.Abstraction.Auth.Login
{
    internal sealed class LoginCommandHandler(
        IApplicationDbContext dbContext,
        IPasswordHash passwordHash,
        ITokenProvider tokenProvider,
        TimeProvider timeProvider) : ICommandHandler<LoginCommand, AuthTokensResponse>
    {
        public async Task<Result<AuthTokensResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == command.Username, cancellationToken);

            if (user is null)
            {
                _ = passwordHash.HashPassword(command.Password);
                return AuthErrors.InvalidCredentials;

            }

            if (!passwordHash.VerifyPassword(user.Password, command.Password))
            {
                return AuthErrors.InvalidCredentials;
            }

            var now = timeProvider.GetUtcNow().UtcDateTime;

            var accessToken = tokenProvider.CreateAccessToken(user);
            var refreshToken = tokenProvider.CreateRefreshToken();

            var refreshTokenEntity = RefreshToken.Create(
                refreshToken.Hash,
                user.Id,
                refreshToken.ExpiresAt,
                now);

            dbContext.RefreshTokens.Add(refreshTokenEntity);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Result<AuthTokensResponse>.Success(new AuthTokensResponse(
                accessToken.Token,
                refreshToken.Token,
                accessToken.ExpiresAt));
        }
    }
}
