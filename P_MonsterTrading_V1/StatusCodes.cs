using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public enum HttpStatusCode
    {
        OK = 200,
        Created = 201,
        NoContent = 204,
        BadRequest = 400,
        Unauthorized = 401,
        Forbidden = 403,
        NotFound = 404,
        InternalServerError = 500,
        BadGateway = 502,
        ServiceUnavailable = 503
    }
    public class StatusCodes
    {
        public static string GetMessage(HttpStatusCode statusCode)
        {
            switch (statusCode)
            {
                case HttpStatusCode.OK:
                    return "Request was successful.";
                case HttpStatusCode.Created:
                    return "Resource was created successfully.";
                case HttpStatusCode.NoContent:
                    return "No content to return.";
                case HttpStatusCode.BadRequest:
                    return "The request was invalid.";
                case HttpStatusCode.Unauthorized:
                    return "Authentication is required.";
                case HttpStatusCode.Forbidden:
                    return "Access is forbidden.";
                case HttpStatusCode.NotFound:
                    return "The requested resource was not found.";
                case HttpStatusCode.InternalServerError:
                    return "An internal server error occurred.";
                case HttpStatusCode.BadGateway:
                    return "The server received an invalid response from an upstream server.";
                case HttpStatusCode.ServiceUnavailable:
                    return "The server is currently unavailable.";
                default:
                    return "Unknown status code.";
            }
        }
        //asynchron machen?
        public void SendResponse(HttpStatusCode statusCode)
        {
            string message = StatusCodes.GetMessage(statusCode);
            Console.WriteLine($"{(int)statusCode} {message}");
        }

    }
}
