using Newtonsoft.Json;

namespace Api.Models;

[JsonObject(ItemNullValueHandling = NullValueHandling.Include)]
[JsonConverter(typeof(DashboardRequestConverter))]
public sealed record DashboardWidgetAppearance
{
    public string? symbol { get; set; }
    public string? primaryColor { get; set; }
    public string? warningColor { get; set; }
    public string? dangerColor { get; set; }
    public string? inactiveColor { get; set; }
    public bool? showLastUpdated { get; set; }
    public string? style { get; set; }

    public Core.Entities.DashboardWidgetAppearance ToEntity()
    {
        var appearance = new Core.Entities.DashboardWidgetAppearance(
            symbol, primaryColor, warningColor, dangerColor, inactiveColor, showLastUpdated ?? true,
            style ?? Core.Entities.DashboardWidgetAppearance.DefaultStyle);
        appearance.ValidateStyle();
        return appearance;
    }

    public static DashboardWidgetAppearance FromEntity(Core.Entities.DashboardWidgetAppearance entity) => new()
    {
        symbol = entity.Symbol,
        primaryColor = entity.PrimaryColor,
        warningColor = entity.WarningColor,
        dangerColor = entity.DangerColor,
        inactiveColor = entity.InactiveColor,
        showLastUpdated = entity.ShowLastUpdated,
        style = entity.Style
    };
}
