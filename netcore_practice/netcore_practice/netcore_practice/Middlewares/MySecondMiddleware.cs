namespace netcore_practice.Middlewares
{
    public class MySecondMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("My second Middleware Executed\n");
            await next(context);
        }
    }
}
