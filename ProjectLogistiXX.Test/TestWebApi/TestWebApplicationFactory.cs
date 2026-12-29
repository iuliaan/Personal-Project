using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using ProjectLogistiXX.Application.Abstraction.Auth;
using ProjectLogistiXX.Domain.Abstraction.Enums;
using ProjectLogistiXX.Domain.Entities;
using ProjectLogistiXX.Domain.ValueObjects;
using ProjectLogistiXX.Infrastructure.Persistence;

namespace ProjectLogistiXX.Test.TestWebApi
{
    public class TestWebApplicationFactory : WebApplicationFactory<Program>
    {
        private SqliteConnection? _connection;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ConfigureTestSettings(builder);

            builder.ConfigureServices(services =>
            {
                services.RemoveAll<ApplicationDbContext>();
                services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
                services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
                services.RemoveAll<IDbContextFactory<ApplicationDbContext>>();

                _connection = new SqliteConnection("DataSource=:memory:");
                _connection.Open();

                services.AddDbContext<ApplicationDbContext>(
                    options => options.UseSqlite(_connection),
                    contextLifetime: ServiceLifetime.Scoped,
                    optionsLifetime: ServiceLifetime.Singleton);

                services.AddDbContextFactory<ApplicationDbContext>(
                    options => options.UseSqlite(_connection));

                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated();
                //db.Database.EnsureDeleted();

            });
        }

        public HttpClient CreateClientWithRole(UserRole role)
        {
            var client = CreateClient();

            using var scope = Services.CreateScope();
            var tokenProvider = scope.ServiceProvider.GetRequiredService<ITokenProvider>();

            var user = User.Create(
                username: "testuser",
                email: Email.Create("testuser@example.com").Value,
                phoneNumber: PhoneNumber.Create("0722000000").Value,
                password: "TestPassword123!",
                address: null,
                role: role).Value;

            var accessToken = tokenProvider.CreateAccessToken(user);
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken.Token);

            return client;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                _connection?.Dispose();
            }
        }

        private static void ConfigureTestSettings(IWebHostBuilder builder)
        {
            builder.UseSetting("Jwt:SecretKey", "TestSecretKey_Minimum32CharactersLong_123456!");
            builder.UseSetting("SeedAdmin:Username", "seed_admin");
            builder.UseSetting("SeedAdmin:FirstName", "Seed");
            builder.UseSetting("SeedAdmin:LastName", "Admin");
            builder.UseSetting("SeedAdmin:Email", "seed.admin@example.com");
            builder.UseSetting("SeedAdmin:PhoneNumber", "0722000001");
            builder.UseSetting("SeedAdmin:Password", "SeedAdmin123!");
            builder.UseSetting("SeedAdmin:Address:Street", "Str. Test 1");
            builder.UseSetting("SeedAdmin:Address:City", "Bucuresti");
            builder.UseSetting("SeedAdmin:Address:County", "Bucuresti");
            builder.UseSetting("SeedAdmin:Address:Country", "Romania");
        }
    }
}
