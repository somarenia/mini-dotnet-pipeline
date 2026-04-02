using MiniPipeline;

class Program
{
    static void Main(string[] args)
    {
        var context = new HttpContext();

        context.Request.Path = "/hello";
        context.Request.Method = "GET";

        context.Response.Body = "Initial response";

        Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
        Console.WriteLine($"Response: {context.Response.Body}");
    }
}