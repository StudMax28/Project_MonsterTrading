namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Task.Run(async () =>
            {
                IRouter router = new Router();
                HttpServer httpserver = new HttpServer(router);
                await httpserver.CreateHttpServerAsync();
            }).GetAwaiter().GetResult();
        }
    }
}
