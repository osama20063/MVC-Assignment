using System.Diagnostics;

namespace MVC_1.CustomMiddlewares
{
    public class RequestCustomMiddlware
    {
       private readonly RequestDelegate _next;

        public RequestCustomMiddlware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {

            var watch = Stopwatch.StartNew();


            await _next(context);

            watch.Stop();

            Console.WriteLine($"[[{context.Request.Path}]] :: {watch.ElapsedMilliseconds} ms");
        }
    }
}
