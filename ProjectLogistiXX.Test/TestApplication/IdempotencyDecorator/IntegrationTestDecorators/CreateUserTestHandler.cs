using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Domain.Abstraction;
using ProjectLogistiXX.Domain.Abstraction.Enums;
using ProjectLogistiXX.Domain.Entities;
using ProjectLogistiXX.Domain.ValueObjects;
using ProjectLogistiXX.Infrastructure.Persistence;

namespace ProjectLogistiXX.Test.TestApplication.IdempotencyDecorator.IntegrationTestDecorators
{
    public sealed record CreateUserTestCommand(string Email) : ICommand<TestResponse>;
    public sealed class CreateUserTestHandler(ApplicationDbContext dbContext)
        : ICommandHandler<CreateUserTestCommand, TestResponse>
    {
        public async Task<Result<TestResponse>> Handle(CreateUserTestCommand command, CancellationToken cancellationToken)
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];

            var userResult = User.Create(
                username: $"handler_{suffix}",
                email: Email.Create($"handler_{suffix}@example.com").Value,
                phoneNumber: PhoneNumber.Create($"07{Random.Shared.Next(10_000_000, 100_000_000)}").Value,
                password: "test-hash",
                address: Address.Create("strada florilor", null, null, "Bucuresti", "Ilfov", null, "Romania").Value,
                role: UserRole.Admin);

            dbContext.Users.Add(userResult.Value);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Result<TestResponse>.Success(new TestResponse(command.Email));
        }
    }
}
