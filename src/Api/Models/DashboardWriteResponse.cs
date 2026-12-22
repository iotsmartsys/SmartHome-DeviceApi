using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;

namespace Api.Models;

internal sealed class DashboardWriteResponse : IActionResult
{
    private readonly byte[] body;
    private readonly int status;
    private readonly string? location;

    internal DashboardWriteResponse(HttpContext context, object representation, int status, string? location = null)
    {
        var settings = context.RequestServices.GetRequiredService<IOptions<MvcNewtonsoftJsonOptions>>().Value.SerializerSettings;
        body = System.Text.Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(representation, settings));
        this.status = status;
        this.location = location;
    }

    public async Task ExecuteResultAsync(ActionContext context)
    {
        var response = context.HttpContext.Response;
        try
        {
            response.StatusCode = status;
            response.ContentType = "application/json; charset=utf-8";
            response.ContentLength = body.Length;
            if (location is not null) response.Headers.Location = location;
            await response.Body.WriteAsync(body.AsMemory(), context.HttpContext.RequestAborted);
        }
        catch (Exception exception)
        {
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<DashboardWriteResponse>>();
            logger.LogWarning("Escrita de Dashboard confirmada no banco; falha ao entregar a resposta HTTP. Tipo={ExceptionType}",
                exception.GetType().Name);
            throw;
        }
    }
}
