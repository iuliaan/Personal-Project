using ProjectLogistiXX.Application.Abstraction.Auth;
using ProjectLogistiXX.Application.Abstraction.Auth.Login;
using ProjectLogistiXX.Application.Abstraction.Messaging;
using ProjectLogistiXX.Presentation.Extensions;

namespace ProjectLogistiXX.Presentation.Endpoints.Auth
{
    public sealed class Login : IEndpoints
    {
        public void MapEndpoints(IEndpointRouteBuilder app)
        {
            app.MapPost("/auth/login",
                async (LoginRequest request,
                ICommandHandler<LoginCommand, AuthTokensResponse> handler,
                CancellationToken cancellationToken) =>
                {
                    var command = new LoginCommand(request.Username, request.Password);
                    var result = await handler.Handle(command, cancellationToken);
                    return result.IsFailure
                            ? result.Errors.ToProblem()
                            : Results.Ok(result.Value);
                })
                .WithTags("Auth")
                .AllowAnonymous();
        }
    }

    public record LoginRequest(string Username, string Password);
}
