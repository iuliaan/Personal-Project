using ProjectLogistiXX.Domain.Abstraction;

namespace ProjectLogistiXX.Domain.Entities
{
    public sealed class RefreshToken
    {
        public Guid Id { get; private set; }

        public string TokenHash { get; private set; } = string.Empty;

        public UserId UserId { get; private set; } = null!;

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime ExpiresAtUtc { get; private set; }

        public DateTime? RevokedAtUtc { get; private set; }

        private RefreshToken() { }

        public static RefreshToken Create(string tokenHash, UserId userId, DateTime expiresAtUtc, DateTime nowUtc)
        {
            if (string.IsNullOrWhiteSpace(tokenHash))
            {
                throw new DomainException("Token hash cannot be null or empty.");
            }

            if (expiresAtUtc <= nowUtc)
            {
                throw new DomainException("Expiration time must be strictly after creation time.");
            }

            return new RefreshToken
            {
                Id = Guid.NewGuid(),
                TokenHash = tokenHash,
                UserId = userId,
                ExpiresAtUtc = expiresAtUtc,
                CreatedAtUtc = nowUtc
            };
        }

        public bool IsActive(DateTime nowUtc)
            => RevokedAtUtc is null && nowUtc < ExpiresAtUtc;

        public void Revoke(DateTime nowUtc) => RevokedAtUtc ??= nowUtc;
    }
}
