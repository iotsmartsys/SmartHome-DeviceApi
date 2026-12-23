using System.Text.RegularExpressions;

namespace Core.Entities;

public sealed record DashboardWidgetAppearance(
    string? Symbol = null,
    string? PrimaryColor = null,
    string? WarningColor = null,
    string? DangerColor = null,
    string? InactiveColor = null,
    bool ShowLastUpdated = true,
    string Style = DashboardWidgetAppearance.DefaultStyle)
{
    public const string DefaultStyle = "arc";

    private static readonly Regex SymbolSyntax = new(@"\Asf:[A-Za-z0-9]+(?:\.[A-Za-z0-9]+)*\z", RegexOptions.NonBacktracking);
    private static readonly Regex ColorSyntax = new(@"\A#[0-9A-Fa-f]{6}\z", RegexOptions.NonBacktracking);

    public void Validate()
    {
        Validate(Symbol, SymbolSyntax, "symbol");
        Validate(PrimaryColor, ColorSyntax, "primaryColor");
        Validate(WarningColor, ColorSyntax, "warningColor");
        Validate(DangerColor, ColorSyntax, "dangerColor");
        Validate(InactiveColor, ColorSyntax, "inactiveColor");
        ValidateStyle();
    }

    public void ValidateStyle()
    {
        if (Style is not (DefaultStyle or "bar"))
            throw DashboardValidation.Invalid("INVALID_WIDGET_CONFIG", "config.appearance.style");
    }

    private static void Validate(string? value, Regex syntax, string field)
    {
        if (value is not null && !syntax.IsMatch(value))
            throw DashboardValidation.Invalid("INVALID_WIDGET_CONFIG", "config.appearance." + field);
    }
}
