using ClinicAppointment.Aplication.Exceptions;
using System.Text.Json;

namespace ClinicAppointments.Api.Middleware
{
    public sealed class ExceptionHandlingMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception exception)
            {
                await HandleExceptionAsync(context, exception);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = exception switch
            {
                RequestValidationException validationException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Message = validationException.Message,
                    TraceId = context.TraceIdentifier,
                    Errors = validationException.Errors
                },
                NotFoundException notFoundException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Message = notFoundException.Message,
                    TraceId = context.TraceIdentifier
                },
                ConflictException conflictException => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status409Conflict,
                    Message = conflictException.Message,
                    TraceId = context.TraceIdentifier
                },
                _ => new ErrorResponse
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An unexpected error occurred.",
                    TraceId = context.TraceIdentifier
                }
            };

            context.Response.StatusCode = response.StatusCode;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
