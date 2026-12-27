
using App.Application.ResponseMdls;
using System.Net;
using System.Text.Json;

namespace Application.Middleware
{
    public class ExceptionMiddleware
    {
        private RequestDelegate _next;
        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("----------------------------------");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error:{e}");
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("----------------------------------");
                Console.ResetColor();
                var response = new ErrorResponseMdl()
                {
                    ErrorMessage = e.Message,
                    ErrorCode = (int)HttpStatusCode.InternalServerError
                };
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
