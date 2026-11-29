namespace netcore_practice.Middlewares
{
    public class MyThirdMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("This is My third Middleware Executed\n");
            await next(context);
        }
    }
}
