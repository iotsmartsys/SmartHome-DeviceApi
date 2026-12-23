using System.Diagnostics;
using Newtonsoft.Json;

namespace Api.Models;

[JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
public sealed record DashboardErrorResponse(string type, string title, int status, string code, string? field, string? traceId)
{
    public const string MediaType = "application/problem+json";

    private static readonly HashSet<string> PublicFields = new(StringComparer.Ordinal)
    {
        "id", "dashboardId", "widgetId", "widgetIds", "capabilityId", "deviceId", "name", "description", "layoutType",
        "isDefault", "displayOrder", "title", "widgetType", "dataMode", "refreshIntervalSeconds",
        "position", "position.x", "position.y", "position.width", "position.height",
        "config", "config.unit", "config.min", "config.max", "config.warningFrom", "config.dangerFrom",
        "config.dangerBelow", "config.warningBelow", "config.appearance", "config.appearance.symbol",
        "config.appearance.primaryColor", "config.appearance.warningColor", "config.appearance.dangerColor",
        "config.appearance.inactiveColor", "config.appearance.showLastUpdated", "config.appearance.style",
        "config.decimals", "config.showLastUpdated", "config.invertState", "config.onLabel", "config.onIcon",
        "config.offLabel", "config.offIcon", "config.openLabel", "config.openIcon", "config.closedLabel",
        "config.closedIcon", "config.pressedLabel", "config.pressedIcon", "config.releasedLabel", "config.releasedIcon"
    };

    public static DashboardErrorResponse Create(string code, string? field = null)
    {
        var status = GetStatusCode(code);
        var slug = code.ToLowerInvariant().Replace('_', '-');
        var trace = Activity.Current;
        return new($"https://docs.iotsmartsys.tech/applications/devices-api/problems/dashboard/{slug}/",
            GetTitle(code), status, code, field is not null && PublicFields.Contains(field) ? field : null,
            trace?.IdFormat == ActivityIdFormat.W3C ? trace.TraceId.ToString() : null);
    }

    private static string GetTitle(string code) => code switch
    {
        "INVALID_DASHBOARD_NAME" => "Nome de dashboard inválido",
        "INVALID_DASHBOARD_DESCRIPTION" => "Descrição de dashboard inválida",
        "INVALID_LAYOUT_TYPE" => "Tipo de layout inválido",
        "INVALID_DISPLAY_ORDER" => "Ordem de exibição inválida",
        "INVALID_WIDGET_TITLE" => "Título de widget inválido",
        "INVALID_WIDGET_POSITION" => "Posição de widget inválida",
        "INVALID_WIDGET_CONFIG" => "Configuração de widget inválida",
        "INVALID_DATA_MODE" => "Modo de dados inválido",
        "INVALID_REFRESH_INTERVAL" => "Intervalo de atualização inválido",
        "DASHBOARD_NOT_FOUND" => "Dashboard não encontrado",
        "WIDGET_NOT_FOUND" => "Widget não encontrado",
        "CAPABILITY_NOT_FOUND" => "Capability não encontrada",
        "DEVICE_NOT_FOUND" => "Dispositivo não encontrado",
        "WIDGET_TYPE_NOT_FOUND" => "Tipo de widget não encontrado",
        "WIDGET_ORDER_CONFLICT" => "A lista não corresponde aos widgets do Dashboard",
        "DISPLAY_ORDER_LIMIT_REACHED" => "Limite da ordenação automática atingido",
        "METHOD_NOT_ALLOWED" => "Método não permitido",
        "UNSUPPORTED_MEDIA_TYPE" => "Tipo de mídia não suportado",
        "WIDGET_TYPE_DISABLED" => "Tipo de widget desabilitado",
        "INVALID_WIDGET_FOR_CAPABILITY" => "Visualização incompatível",
        "UNSUPPORTED_CAPABILITY_DATA_TYPE" => "Tipo de dado da capability não suportado",
        "DEVICE_CAPABILITY_MISMATCH" => "Capability incompatível com o dispositivo",
        "DATA_SOURCE_UNAVAILABLE" => "Fonte de dados indisponível",
        "INTERNAL_ERROR" => "Falha ao processar a requisição",
        _ => "Requisição inválida"
    };

    public static int GetStatusCode(string code) => code switch
    {
        "DASHBOARD_NOT_FOUND" or "WIDGET_NOT_FOUND" or "CAPABILITY_NOT_FOUND" or "DEVICE_NOT_FOUND" or "WIDGET_TYPE_NOT_FOUND" => 404,
        "WIDGET_TYPE_DISABLED" or "INVALID_WIDGET_FOR_CAPABILITY" or "UNSUPPORTED_CAPABILITY_DATA_TYPE" or "DEVICE_CAPABILITY_MISMATCH" => 422,
        "WIDGET_ORDER_CONFLICT" or "DISPLAY_ORDER_LIMIT_REACHED" => 409,
        "METHOD_NOT_ALLOWED" => 405,
        "UNSUPPORTED_MEDIA_TYPE" => 415,
        "DATA_SOURCE_UNAVAILABLE" => 503,
        "INTERNAL_ERROR" => 500,
        _ => 400
    };
}
