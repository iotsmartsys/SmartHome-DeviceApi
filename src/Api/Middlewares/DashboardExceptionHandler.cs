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
    private static readonly Regex DataRoute = new(@"^/api/v1/dashboards/[^/]+/data/?$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public async Task InvokeAsync(HttpContext context)
    {
        if (!Routes.IsMatch(context.Request.Path.Value ?? "")) { await next(context); return; }
        var isDataQuery = HttpMethods.IsGet(context.Request.Method) && DataRoute.IsMatch(context.Request.Path.Value ?? "");
        using var scope = isDataQuery ? logger.BeginScope("Dashboard data request {RequestId}", context.TraceIdentifier) : null;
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
                {
                    if (isDataQuery) logger.LogInformation("Dashboard data request rejected with {DashboardErrorCode} and HTTP {StatusCode}", code, context.Response.StatusCode);
                    await WriteAsync(context, code);
                }
            }
        }
        catch (DashboardExceptionDomain ex) when (!context.Response.HasStarted)
        {
            if (isDataQuery) logger.LogInformation("Dashboard data request ended with {DashboardErrorCode}; field {Field}", ex.Code, ex.Field);
            await WriteAsync(context, ex.Code, ex.Field);
        }
        catch (BadHttpRequestException ex) when (!context.Response.HasStarted && ex.StatusCode == 400)
        {
            await WriteAsync(context, "INVALID_REQUEST");
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            if (isDataQuery) logger.LogInformation("Dashboard data request stopped because the caller cancelled it");
        }
        catch (Exception ex) when (!context.Response.HasStarted)
        {
            var unavailable = ex is TimeoutException || ex is MySqlException sql &&
                (sql.IsTransient || sql.Number is 1040 or 1042 or 1043 or 2002 or 2003 or 2006 or 2013 or 1205 or 1213 or -1);
            var code = unavailable ? "DATA_SOURCE_UNAVAILABLE" : "INTERNAL_ERROR";
            if (isDataQuery)
                logger.LogError(ex, "Dashboard data request failed; returning {DashboardErrorCode} with HTTP {StatusCode}; MySQL error number {MySqlErrorNumber}",
                    code, unavailable ? 503 : 500, (ex as MySqlException)?.Number);
            else
                logger.LogError("Dashboard request failed ({ExceptionType}); unavailable={Unavailable}", ex.GetType().Name, unavailable);
            await WriteAsync(context, code);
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
