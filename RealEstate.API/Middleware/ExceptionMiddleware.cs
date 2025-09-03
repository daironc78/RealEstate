using System.Net;
using System.Text.Json;

namespace RealEstate.API.Middleware
{
    /// <summary>
    /// Middleware para manejar excepciones globalmente en la aplicación.
    /// Captura excepciones no manejadas y devuelve una respuesta JSON con el mensaje de error.
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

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
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                var response = new { success = false, error = ex.Message };
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}