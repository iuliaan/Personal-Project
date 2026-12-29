using Microsoft.EntityFrameworkCore;
using ProjectLogistiXX.Application.Abstraction.Data;
using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Domain.Abstraction;
using ProjectLogistiXX.Domain.Entities;

namespace ProjectLogistiXX.Application.Abstraction.Auth.Refresh
{
    internal sealed class RefreshTokenCommandHandler(
        IApplicationDbContext dbContext,
        ITokenProvider tokenProvider,
        TimeProvider timeProvider) : ICommandHandler<RefreshTokenCommand, AuthTokensResponse>
    {
        public async Task<Result<AuthTokensResponse>> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
        {
            var now = timeProvider.GetUtcNow().UtcDateTime;

            var tokenResult = await GetValidRefreshTokenAsync(command.RefreshToken, now, cancellationToken);

            if (tokenResult.IsFailure)
            {
                return tokenResult.Error;
            }

            return await RotateTokenAsync(tokenResult.Value, now, cancellationToken);
        }

        private async Task<Result<RefreshToken>> GetValidRefreshTokenAsync(
            string rawRefreshToken,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var hashedRefreshToken = tokenProvider.HashRefreshToken(rawRefreshToken);

            var tokenEntity = await dbContext.RefreshTokens
                .FirstOrDefaultAsync(t => t.TokenHash == hashedRefreshToken, cancellationToken);

            if (tokenEntity is null)
            {
                return AuthErrors.InvalidRefreshToken;
            }

            if (tokenEntity.RevokedAtUtc is not null)
            {
                await RevokeAllActiveTokensAsync(tokenEntity.UserId, now, cancellationToken);
                return AuthErrors.InvalidRefreshToken;
            }

            return tokenEntity.IsActive(now)
                ? Result<RefreshToken>.Success(tokenEntity)
                : AuthErrors.InvalidRefreshToken;
        }

        private async Task<Result<AuthTokensResponse>> RotateTokenAsync(
            RefreshToken token,
            DateTime now,
            CancellationToken cancellationToken)
        {
            await using var transaction = await dbContext.BeginTransactionAsync(cancellationToken);

            var revoked = await TryRevokeTokenAsync(token, now, cancellationToken);

            var user = revoked
                ? await dbContext.Users.FirstOrDefaultAsync(u => u.Id == token.UserId, cancellationToken)
                : null;

            if (user is null)
            {
                await transaction.CommitAsync(cancellationToken);
                return AuthErrors.InvalidRefreshToken;
            }

            var response = await IssueNewTokensAsync(user, now, cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return Result<AuthTokensResponse>.Success(response);
        }

        private async Task<bool> TryRevokeTokenAsync(
            RefreshToken token,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var revoked = await dbContext.RefreshTokens
                .Where(rt => rt.Id == token.Id && rt.RevokedAtUtc == null)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(rt => rt.RevokedAtUtc, now),
                    cancellationToken);

            if (revoked > 0)
            {
                return true;
            }

            await RevokeAllActiveTokensAsync(token.UserId, now, cancellationToken);
            return false;
        }

        private async Task RevokeAllActiveTokensAsync(UserId userId, DateTime now, CancellationToken cancellationToken)
        {
            await dbContext.RefreshTokens
                .Where(rt => rt.UserId == userId && rt.RevokedAtUtc == null)
                .ExecuteUpdateAsync(
                    setter => setter.SetProperty(rt => rt.RevokedAtUtc, now),
                    cancellationToken);
        }

        private async Task<AuthTokensResponse> IssueNewTokensAsync(
            User user,
            DateTime now,
            CancellationToken cancellationToken)
        {
            var accessToken = tokenProvider.CreateAccessToken(user);
            var newRefreshToken = tokenProvider.CreateRefreshToken();

            var refreshTokenEntity = RefreshToken.Create(
                newRefreshToken.Hash,
                user.Id,
                newRefreshToken.ExpiresAt,
                now);

            dbContext.RefreshTokens.Add(refreshTokenEntity);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new AuthTokensResponse(
                accessToken.Token,
                newRefreshToken.Token,
                accessToken.ExpiresAt);
        }
    }
}
