using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{ 
        public enum HttpMethodCode
        {      
            GET,
            POST,
            PUT,
            DELETE    
        }

    internal static class HttpMethod
    {
        public static HttpMethodCode Parse(string conv)
        {
            switch (conv)
            {
                case "GET":
                    return HttpMethodCode.GET;
                case "POST":
                    return HttpMethodCode.POST;
                case "PUT":
                    return HttpMethodCode.PUT;
                case "DELETE":
                    return HttpMethodCode.DELETE;
                default:
                    return HttpMethodCode.GET;
            }
        }

    }
}
