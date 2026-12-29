using Microsoft.EntityFrameworkCore;
using ProjectLogistiXX.Application.Abstraction.Data;
using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Domain.Abstraction;

namespace ProjectLogistiXX.Application.Abstraction.Auth.Logout
{
    internal sealed class LogoutCommandHandler(
        IApplicationDbContext dbContext,
        ITokenProvider tokenProvider,
        IRequestContext requestContext,
        TimeProvider timeProvider) : ICommandHandler<LogoutCommand, Unit>
    {
        public async Task<Result<Unit>> Handle(LogoutCommand command, CancellationToken cancellationToken)
        {
            if (requestContext.UserId is not { } userId)
            {
                return Result<Unit>.Failure(AuthErrors.Unauthorized);
            }

            var now = timeProvider.GetUtcNow().UtcDateTime;

            string tokenHash = tokenProvider.HashRefreshToken(command.RefreshToken);

            await RevokeTokenAsync(tokenHash, userId, now, cancellationToken);

            return Result<Unit>.Success(Unit.Value);
        }
        private async Task RevokeTokenAsync(string tokenHash, UserId userId, DateTime now, CancellationToken cancellationToken)
        {
            await dbContext.RefreshTokens
                .Where(rt => rt.TokenHash == tokenHash
                             && rt.UserId == userId
                             && rt.RevokedAtUtc == null)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(rt => rt.RevokedAtUtc, now), cancellationToken);

        }
    }
}
