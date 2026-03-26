using MedSchedule.Domain.Shared;
using System.Net;
using System.Text.Json;

namespace MedSchedule.Api.Middleware
{
    public sealed class DomainExceptionMiddleware(
    RequestDelegate next,
    ILogger<DomainExceptionMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (DomainException ex)
            {
                logger.LogWarning("Regra de negócio violada: {Message}", ex.Message);

                context.Response.StatusCode = (int)HttpStatusCode.UnprocessableEntity;
                context.Response.ContentType = "application/problem+json";

                var problem = new
                {
                    type = "https://medschedule.io/errors/domain-rule-violation",
                    title = "Regra de negócio violada",
                    status = 422,
                    detail = ex.Message
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
            }
        }
    }
}
