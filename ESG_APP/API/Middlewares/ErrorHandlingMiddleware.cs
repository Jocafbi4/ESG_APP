using System.Net;
using System.Text.Json;

namespace Api.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        public ErrorHandlingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context); // tenta rodar a requisição
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex); // captura erros
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Define retorno padrão de erro
            var response = new
            {
                Message = "Ocorreu um erro inesperado.",
                Error = ex.Message
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
app.UseMiddleware<ErrorHandlingMiddleware>();