using ProjectLogistiXX.Application.Abstraction.Users.Register;
using ProjectLogistiXX.Domain.Abstraction.Enums;

namespace ProjectLogistiXX.Test.TestApplication.IdempotencyDecorator.IntegrationTestDecorators
{
    public class TestIntegrationDecorators
    {
        public static RegisterUserCommand CreateValidCommand()
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];

            return new RegisterUserCommand(
                Username: $"user_{suffix}",
                FirstName: "Test",
                LastName: "User",
                Email: $"user_{suffix}@example.com",
                PhoneNumber: $"07{Random.Shared.Next(10_000_000, 100_000_000)}",
                Password: "TestPassword123!",
                Address: new AddressDto("strada florilor", "Bucuresti", "Ilfov", "Romania"),
                Role: UserRole.User);
        }
    }
}
