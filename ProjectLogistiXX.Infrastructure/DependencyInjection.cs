using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectLogistiXX.Application.Abstraction.Data;
using ProjectLogistiXX.Domain.Abstraction;
using ProjectLogistiXX.Domain.Interfaces;
using ProjectLogistiXX.Infrastructure.Persistence;
using ProjectLogistiXX.Infrastructure.Security;
using ProjectLogistiXX.Infrastructure.Persistence.Services;
using System.Text;
using ProjectLogistiXX.Application.Abstraction.Auth;
namespace ProjectLogistiXX.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database")
            ?? throw new InvalidOperationException("Connection string 'Database' was not found.");

        services.AddScoped<IRequestContext, ContextRequest.RequestContext>();

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddDbContext<ApplicationDbContext>(
            options => options.UseSqlServer(connectionString),
            contextLifetime: ServiceLifetime.Scoped,
            optionsLifetime: ServiceLifetime.Singleton);

        services.AddDbContextFactory<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped(typeof(IIdempotencyService<>), typeof(IdempotencyService<>));
        services.AddSingleton(TimeProvider.System);
        services.Configure<IdempotencyOptions>(options =>
            configuration.GetSection(IdempotencyOptions.SectionName).Bind(options));

        services.AddSingleton<IPasswordHash, PasswordHash>();
        services.Configure<PasswordHashOptions>(options =>
            configuration.GetSection("PasswordHash").Bind(options));
        services.AddHostedService<IdempotencyCleanupService>();

        services.AddOptions<JwtOptions>()
            .Configure(options => configuration.GetSection(JwtOptions.SectionName).Bind(options))
            .Validate(o => Encoding.UTF8.GetByteCount(o.SecretKey) >= 32,
            "Jwt:SecretKey must be at least 32 bytes long.")
            .Validate(o => !string.IsNullOrWhiteSpace(o.Issuer) && !string.IsNullOrWhiteSpace(o.Audience),
            "Jwt:Issuer and Jwt:Audience are required")
            .Validate(o => o.AccessTokenLifetime > TimeSpan.Zero && o.RefreshTokenLifetime > TimeSpan.Zero,
            "Jwt:AccessTokenLifetime and Jwt:RefreshTokenLifetime must be greater than zero.")
            .ValidateOnStart();

        services.AddSingleton<ITokenProvider, TokenProvider>();

        return services;
    }
}
