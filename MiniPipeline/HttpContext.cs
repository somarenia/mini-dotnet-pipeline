using MiniPipeline.Models;

namespace MiniPipeline
{
    public class HttpContext
    {
        public Request Request { get; set; }
        public Response Response { get; set; }

        public HttpContext()
        {
            Request = new Request();
            Response = new Response();
        }
    }
}
