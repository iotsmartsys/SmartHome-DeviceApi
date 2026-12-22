using Api.Models;
using Newtonsoft.Json;
using System.Text.RegularExpressions;
using Core.Exceptions;
using MySqlConnector;

// Restricted to Dashboard routes. Existing endpoints retain ExceptionHandler and MVC defaults.
public sealed class DashboardExceptionHandler(RequestDelegate next, ILogger<DashboardExceptionHandler> logger)
{
    private static readonly Regex Routes = new(@"^/api/v1/(?:dashboards(?:/[^/]+(?:/data|/widgets(?:/[^/]+)?)?)?|dashboard-widget-types|dashboard-capabilities(?:/[^/]+/compatible-widgets)?)/?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    public async Task InvokeAsync(HttpContext context)
    {
        if (!Routes.IsMatch(context.Request.Path.Value ?? "")) { await next(context); return; }
        try
        {
            await next(context);
            if (!context.Response.HasStarted)
            {
                var code = context.Response.StatusCode switch
                {
                    400 => "INVALID_REQUEST",
                    405 => "METHOD_NOT_ALLOWED",
                    415 => "UNSUPPORTED_MEDIA_TYPE",
                    _ => null
                };
                if (code is not null)
                    await WriteAsync(context, code);
            }
        }
        catch (DashboardExceptionDomain ex) when (!context.Response.HasStarted)
        {
            await WriteAsync(context, ex.Code, ex.Field);
        }
        catch (BadHttpRequestException ex) when (!context.Response.HasStarted && ex.StatusCode == 400)
        {
            await WriteAsync(context, "INVALID_REQUEST");
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The caller disconnected; do not manufacture an HTTP success or an operational failure.
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var unavailable = ex is TimeoutException || ex is MySqlException sql &&
                (sql.IsTransient || sql.Number is 1040 or 1042 or 1043 or 2002 or 2003 or 2006 or 2013 or 1205 or 1213 or -1);
            logger.LogError("Dashboard request failed ({ExceptionType}); unavailable={Unavailable}", ex.GetType().Name, unavailable);
            await WriteAsync(context, unavailable ? "DATA_SOURCE_UNAVAILABLE" : "INTERNAL_ERROR");
        }
    }
    private static Task WriteAsync(HttpContext context, string code, string? field = null)
    {
        var problem = DashboardErrorResponse.Create(code, field);
        context.Response.StatusCode = problem.status;
        context.Response.ContentType = DashboardErrorResponse.MediaType;
        context.Response.ContentLength = null;
        // No response/body from a previously failed write should be advertised as a created resource.
        context.Response.Headers.Remove("Location");
        return context.Response.WriteAsync(JsonConvert.SerializeObject(problem), context.RequestAborted);
    }
}
