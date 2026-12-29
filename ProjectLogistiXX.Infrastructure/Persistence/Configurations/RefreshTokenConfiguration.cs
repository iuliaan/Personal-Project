using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProjectLogistiXX.Domain.Abstraction;
using ProjectLogistiXX.Domain.Entities;

namespace ProjectLogistiXX.Infrastructure.Persistence.Configurations
{
    internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            builder.Property(refreshToken => refreshToken.UserId)
                .HasConversion(
                    userId => userId.Value,
                    value => new UserId(value))
                .IsRequired();

            builder.Property(rt => rt.TokenHash)
                .HasMaxLength(64)
                .IsRequired();

            builder.HasIndex(rt => rt.TokenHash)
                .IsUnique();

            builder.HasOne<User>()
                .WithMany()
                .HasForeignKey(rt => rt.UserId);
        }
    }
}
