using ProjectLogistiXX.Domain.Abstraction;

namespace ProjectLogistiXX.Presentation.Middleware
{
    public class CurrentUserMiddleware
    {
        private readonly RequestDelegate _next;

        public CurrentUserMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, IRequestContext requestContext)
        {
            if (httpContext.User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = httpContext.User.FindFirst("sub");
                if (userIdClaim != null && Guid.TryParse(userIdClaim.Value, out var userId))
                {
                    requestContext.UserId = new UserId(userId);
                }
            }
            await _next(httpContext);
        }
    }
}
