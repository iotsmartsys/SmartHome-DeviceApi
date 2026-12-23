using Api.Models;
using Core.Exceptions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Text;
using System.Text.Json;
using Microsoft.Net.Http.Headers;

// Runs before ApiController's automatic 400/415 filters, only on Dashboard endpoints.
public sealed class DashboardRequestFilter : ActionFilterAttribute, IAsyncResourceFilter
{
    public DashboardRequestFilter() => Order = -3000;

    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        if (request.Query.Count != 0)
            throw new DashboardExceptionDomain("INVALID_REQUEST", "Esta rota não aceita filtros de consulta.");

        if (HttpMethods.IsPost(request.Method) || HttpMethods.IsPut(request.Method))
        {
            if (!MediaTypeHeaderValue.TryParse(request.ContentType, out var contentType))
                throw UnsupportedMediaType();

            var mediaType = contentType.MediaType.Value!;
            var isOrderRoute = context.ActionDescriptor.AttributeRouteInfo?.Name == DashboardWidgetController.OrderRouteName;
            var isJsonSuffix = mediaType.StartsWith("application/", StringComparison.OrdinalIgnoreCase) &&
                mediaType.EndsWith("+json", StringComparison.OrdinalIgnoreCase);
            if (!mediaType.Equals("application/json", StringComparison.OrdinalIgnoreCase) && (isOrderRoute || !isJsonSuffix))
                throw UnsupportedMediaType();

            var encoding = contentType.Encoding;
            if (contentType.Charset.HasValue && encoding?.CodePage is not (65001 or 1200))
                throw UnsupportedMediaType();

            // Newtonsoft's reader also accepts JavaScript syntax. Validate JSON syntax before binding,
            // then let the existing converter enforce case, member uniqueness, types and null semantics.
            request.EnableBuffering();
            try
            {
                using var reader = new StreamReader(request.Body, encoding ?? Encoding.UTF8, leaveOpen: true);
                using var document = JsonDocument.Parse(await reader.ReadToEndAsync(request.HttpContext.RequestAborted));
                if (document.RootElement.ValueKind != JsonValueKind.Object)
                    throw new DashboardExceptionDomain("INVALID_REQUEST", "O corpo deve ser um objeto JSON.");
            }
            catch (JsonException)
            {
                throw new DashboardExceptionDomain("INVALID_REQUEST", "O corpo deve usar sintaxe JSON válida.");
            }
            finally
            {
                request.Body.Position = 0;
            }
        }

        await next();
    }

    private static DashboardExceptionDomain UnsupportedMediaType() =>
        new("UNSUPPORTED_MEDIA_TYPE", "O corpo deve usar JSON em codificação suportada.");

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        foreach (var name in new[] { "dashboardId", "widgetId", "capabilityId" })
        {
            if (context.RouteData.Values.TryGetValue(name, out var value) &&
                (value?.ToString() is not { Length: > 0 } text || text.Any(character => character is < '0' or > '9')))
                context.ModelState.AddModelError(name, "Identificador inválido.");
        }
        if (!context.ModelState.IsValid)
        {
            var errors = context.ModelState.SelectMany(entry => entry.Value!.Errors.Select(error => (entry.Key, Error: error))).ToArray();
            var unsupported = errors.Any(entry => Find<UnsupportedContentTypeException>(entry.Error.Exception) is not null);
            var json = errors.Select(entry => Find<DashboardJsonException>(entry.Error.Exception)).FirstOrDefault(error => error is not null);
            var code = unsupported ? "UNSUPPORTED_MEDIA_TYPE" : json?.Code ?? "INVALID_REQUEST";
            var field = unsupported ? null : json?.Field ?? errors.FirstOrDefault().Key;
            throw new DashboardExceptionDomain(code, "Requisição inválida.", field);
        }
        foreach (var model in context.ActionArguments.Values.OfType<ISelfValidate>()) model.Validate();
    }

    private static T? Find<T>(Exception? exception) where T : Exception
    {
        for (var current = exception; current is not null; current = current.InnerException)
            if (current is T match) return match;
        return null;
    }
}
