using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    internal class Router : IRouter
    {
        private readonly Dictionary<string, Dictionary<HttpMethodCode, Func<HttpRequest, Task<HttpResponse>>>> routes;

        public Router()
        {
            routes = new Dictionary<string, Dictionary<HttpMethodCode, Func<HttpRequest, Task<HttpResponse>>>>();
        }
        public void RegisterRoute(string path, HttpMethodCode method, Func<HttpRequest, Task<HttpResponse>> handler)
        {
            if (!this.routes.ContainsKey(path))
            {
                this.routes[path] = new Dictionary<HttpMethodCode, Func<HttpRequest, Task<HttpResponse>>>();
            }

            this.routes[path][method] = handler;
        }
        public async Task<HttpResponse> RouteRequest(HttpRequest request)
        {
            foreach (var route in routes)
            {
                string routePattern = route.Key; 
                if (MatchRoute(request.Path, routePattern, out var parameters))
                {
                    foreach (var parameter in parameters)
                    {
                        request.AddRouteParameter(parameter.Key, parameter.Value);
                    }

                    if (route.Value.TryGetValue(request.HttpMethod, out var handler))
                    {
                        return await handler(request);
                    }
                }
            }

            return new HttpResponse(HttpStatusCode.NotFound, $"Received request for path: {request.Path}");
        }
        private bool MatchRoute(string path, string routePattern, out Dictionary<string, string> parameters)
        {
            parameters = new Dictionary<string, string>();

            var routeParts = routePattern.Trim('/').Split('/');
            var pathParts = path.Trim('/').Split('/');

            if (routeParts.Length != pathParts.Length)
            {
                return false;
            }

            for (int i = 0; i < routeParts.Length; i++)
            {
                if (routeParts[i].StartsWith("{") && routeParts[i].EndsWith("}"))
                {
                    string paramName = routeParts[i].Trim('{', '}');
                    parameters[paramName] = pathParts[i];
                }
                else if (routeParts[i] != pathParts[i])
                {
                    return false;
                }
            }

            return true;
        }
        
    }
}
