using MiniPipeline;

public delegate Task Middleware(HttpContext context, Func<Task> next);