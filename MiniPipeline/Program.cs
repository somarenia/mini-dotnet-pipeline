using MiniPipeline;

class Program
{
    static async Task Main(string[] args)
    {
        //Day 1 Add HttpContext, Request, Response
        var context = new HttpContext();

        context.Request.Path = "/hello";
        //context.Request.Method = "GET";

        //context.Response.Body = "Initial response";
        //context.Response.StatusCode = 200;

        //Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
        //Console.WriteLine($"Response: {context.Response.Body}");
        //Console.WriteLine($"Response Status Code: {context.Response.StatusCode}");

        //Day 2: Add Middleware delegate and basic pipeline

        Func<Task> end = () =>
        {
            Console.WriteLine("End of pipeline");
            return Task.CompletedTask;
        };

        var middleware = new Middleware(async (context, next) =>
        {
            Console.WriteLine("Middleware 1: Before");

            await next();

            Console.WriteLine("Middleware 1: After");
        });

        var middleware2 = new Middleware(async (context, next) =>
        {
            Console.WriteLine("Middleware 2: Before");

            await next();

            Console.WriteLine("Middleware 2: After");
        });


        // Chain manually
        Func<Task> pipeline = () =>
            middleware(context, () =>
                middleware2(context, end)
            );

        // Run it
        await pipeline();
    }
}