using ProjectLogistiXX.Application.Abstraction.Auth;
using ProjectLogistiXX.Application.Abstraction.Auth.Refresh;
using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Presentation.Extensions;

namespace ProjectLogistiXX.Presentation.Endpoints.Auth
{
    public sealed class Refresh : IEndpoints
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/refresh", async (RefreshRequest request,
                ICommandHandler<RefreshTokenCommand, AuthTokensResponse> handler,
                CancellationToken cancellationToken) =>
            {
                var command = new RefreshTokenCommand(request.Token);
                var result = await handler.Handle(command, cancellationToken);

                return result.IsSuccess
                    ? Results.Ok(result.Value)
                    : result.Errors.ToProblem();
            })
            .WithTags("Auth")
            .AllowAnonymous();
        }
    }

    public record RefreshRequest(string Token);
}
