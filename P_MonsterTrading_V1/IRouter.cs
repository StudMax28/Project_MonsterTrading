using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    internal interface IRouter
    {
        void RegisterRoute(string path, HttpMethodCode method, Func<HttpRequest, Task<HttpResponse>> handler);
        Task<HttpResponse> RouteRequest(HttpRequest request);
    }
}
