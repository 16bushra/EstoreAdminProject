using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace netcore_practice.Middlewares
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class MyFirstMiddleware
    {
        private readonly RequestDelegate _next;

        public MyFirstMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            await httpContext.Response.WriteAsync("Welcome to My First MiddleWare\n");
            await _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class MyFirstMiddlewareExtensions
    {
        public static IApplicationBuilder UseMyFirstMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<MyFirstMiddleware>();
        }
    }
}
