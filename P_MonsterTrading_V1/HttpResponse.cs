using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    internal class HttpResponse
    {
        /*
         * First Line Http-Version and HttpStatusCode
         * Second Line HttpHEaders until empty line
         * empty line
         * http content
         */
        public HttpStatusCode StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public string Body { get; set; } 

        public HttpResponse(HttpStatusCode statusCode)
        {
            StatusCode = statusCode;
            StatusMessage = StatusCodes.GetMessage(statusCode);
            Headers = new Dictionary<string, string>();
            Body = string.Empty;
        }
        public HttpResponse(HttpStatusCode statusCode, string body)
        {
            StatusCode = statusCode;
            StatusMessage = StatusCodes.GetMessage(statusCode);
            Headers = new Dictionary<string, string>();
            Body = body;
        }

        public void AddHeader(string key, string value)
        {
            Headers[key] = value;
        }

        public void SetBody(string bodyContent)
        {
            Body = bodyContent;
        }

        public async Task SendHttpResponse(StreamTracer writer)
        {
            await writer.WriteLineAsync($"HTTP/1.0 {(int)this.StatusCode} {this.StatusCode}: {this.StatusMessage}");
            string header = "";
            foreach (var head in Headers)
            {
                header += $"{head.Key}: {head.Value}\n";
            }
            await writer.WriteLineAsync(header);
            await writer.WriteLineAsync("");
            await writer.WriteLineAsync(Body);
            Console.WriteLine("========================================");
        }

    }
}
