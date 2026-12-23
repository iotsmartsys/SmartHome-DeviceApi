using System.Text.RegularExpressions;

namespace Core.Entities;

public sealed record DashboardWidgetAppearance(
    string? Symbol = null,
    string? PrimaryColor = null,
    string? WarningColor = null,
    string? DangerColor = null,
    string? InactiveColor = null,
    bool ShowLastUpdated = true)
{
    private static readonly Regex SymbolSyntax = new(@"\Asf:[A-Za-z0-9]+(?:\.[A-Za-z0-9]+)*\z", RegexOptions.NonBacktracking);
    private static readonly Regex ColorSyntax = new(@"\A#[0-9A-Fa-f]{6}\z", RegexOptions.NonBacktracking);

    public void Validate()
    {
        Validate(Symbol, SymbolSyntax, "symbol");
        Validate(PrimaryColor, ColorSyntax, "primaryColor");
        Validate(WarningColor, ColorSyntax, "warningColor");
        Validate(DangerColor, ColorSyntax, "dangerColor");
        Validate(InactiveColor, ColorSyntax, "inactiveColor");
    }

    private static void Validate(string? value, Regex syntax, string field)
    {
        if (value is not null && !syntax.IsMatch(value))
            throw DashboardValidation.Invalid("INVALID_WIDGET_CONFIG", "config.appearance." + field);
    }
}
