using ProjectLogistiXX.Application.Abstraction.Auth.Logout;
using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Presentation.Extensions;

namespace ProjectLogistiXX.Presentation.Endpoints.Auth
{
    public sealed class Logout : IEndpoints
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/logout", async (LogoutRequest request,
                ICommandHandler<LogoutCommand, Unit> handler,
                CancellationToken cancellationToken) =>
            {
                var command = new LogoutCommand(request.Token);
                var result = await handler.Handle(command, cancellationToken);

                return result.IsSuccess
                    ? Results.NoContent()
                    : result.Errors.ToProblem();
            })
            .WithTags("Auth")
            .RequireAuthorization();

        }
    }
    public sealed record LogoutRequest(string Token);
}
