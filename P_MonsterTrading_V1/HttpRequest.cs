using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    internal class HttpRequest
    {
        public HttpMethodCode HttpMethod { get; set; }
        public string Path { get; set; }
        public Dictionary<string, string> Headers { get; set; }
        public StringBuilder Body { get; set; }
        public Dictionary<string, string> RouteParameters { get; set; }

        public HttpRequest()
        {
            this.HttpMethod = new HttpMethodCode();
            this.Path = string.Empty;   
            this.Headers = new Dictionary<string, string>();
            this.Body = new StringBuilder();
            this.RouteParameters = new Dictionary<string, string>();
        }

        public string? GetToken()
        {
            if(Headers.Count == 0)
                return null;
            if (!Headers.ContainsKey("Authorization"))
                throw new Exception("Header does not contain key"); 

            string authorizationHeader = Headers["Authorization"];

            if (!authorizationHeader.StartsWith(" Bearer "))
                throw new Exception("Starts not with Bearer");   

            return authorizationHeader.Substring(" Bearer ".Length);
        }
        
        public void AddRouteParameter(string key, string value)
        {
            if (!RouteParameters.ContainsKey(key))
            {
                RouteParameters.Add(key, value);
            }
            else
            {
                RouteParameters[key] = value; 
            }
        }

        public string? GetRouteParameter(string key)
        {
            if (RouteParameters.ContainsKey(key))
            {
                return RouteParameters[key];
            }
            return null;
        }
    }
}
