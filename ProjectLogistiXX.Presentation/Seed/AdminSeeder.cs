using Microsoft.EntityFrameworkCore;
using ProjectLogistiXX.Application.Abstraction.Data;
using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Application.Abstraction.Users.Register;
using ProjectLogistiXX.Domain.Abstraction;
using ProjectLogistiXX.Domain.Abstraction.Enums;

namespace ProjectLogistiXX.Presentation.Seed
{
    public static class AdminSeeder
    {
        public static async Task SeedAdminAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<IApplicationDbContext>();

            if (await dbContext.Users.AnyAsync(u => u.Role == UserRole.Admin))
            {
                return;
            }

            var config = app.Configuration;

            var command = CreateSeedCommand(config);

            var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<RegisterUserCommand, UserId>>();

            var result = await handler.Handle(command, CancellationToken.None);

            if (result.IsFailure)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Message));
                throw new InvalidOperationException($"Failed to seed admin user: {errors}");
            }
        }

        private static RegisterUserCommand CreateSeedCommand(IConfiguration config)
        {
            var section = config.GetSection("SeedAdmin");

            string Required(string key) =>
                !string.IsNullOrWhiteSpace(section[key])
                    ? section[key]!
                    : throw new InvalidOperationException($"Missing required configuration key: '{section.Path}.{key}'.");

            var address = new AddressDto(
                Street: Required("Address:Street"),
                City: Required("Address:City"),
                County: Required("Address:County"),
                Country: Required("Address:Country"));

            return new RegisterUserCommand(
                Username: Required("Username"),
                FirstName: Required("FirstName"),
                LastName: Required("LastName"),
                Email: Required("Email"),
                PhoneNumber: Required("PhoneNumber"),
                Password: Required("Password"),
                Address: address,
                Role: UserRole.Admin);
        }
    }
}
