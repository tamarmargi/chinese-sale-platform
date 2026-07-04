using System.Net;

namespace CatalogService.Middleware
{
    public class ContainerIdMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string _containerId;

        public ContainerIdMiddleware(RequestDelegate next)
        {
            _next = next;
            _containerId = Dns.GetHostName();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Append("X-Container-ID", _containerId);
                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}
