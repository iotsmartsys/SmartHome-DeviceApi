using Microsoft.Extensions.Logging;
using System.Globalization;
using Core.Contracts.Services;
using System.Text.RegularExpressions;
using Core.Entities;

namespace Core.Services;

public class DashboardDataResolver(string? sourceTimeZone, ILogger<DashboardDataResolver>? logger = null) : IDashboardDataResolver
{
    private static readonly Regex Numeric = new(@"^[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)(?:[eE][+-]?[0-9]+)?$", RegexOptions.CultureInvariant);
    private static readonly Regex Integer = new(@"^[+-]?[0-9]+$", RegexOptions.CultureInvariant);
    private static readonly Regex Instant = new(@"^[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}(?:\.[0-9]+)?(?:Z|[+-][0-9]{2}:[0-9]{2})$", RegexOptions.CultureInvariant);

    public DashboardReading Resolve(DashboardCapability? source, DashboardWidget? widget,
        IEnumerable<DashboardWidgetType> types, DateTimeOffset now)
    {
        var log = widget is null ? null : logger;
        using var scope = log?.BeginScope("Dashboard {DashboardId} widget {WidgetId} capability {CapabilityId}",
            widget?.DashboardId, widget?.Id, widget?.CapabilityId);
        if (source is null)
        {
            log?.LogInformation("Capability absent from current MySQL rows; returning capability_missing with null value");
            return new(null, null, null, null, "capability_missing", null);
        }
        var unit = string.IsNullOrEmpty(source.Unit) ? null : source.Unit;
        DateTimeOffset? updated = null;
        try
        {
            log?.LogInformation("Resolving the MySQL current reading for device {DeviceId}: source type {SourceDataType}, stored timestamp {StoredTimestamp}, DateTime kind {DateTimeKind}, value present={HasValue}",
                source.DeviceId, source.SourceDataType, source.UpdatedAt, source.UpdatedAt?.Kind, !string.IsNullOrWhiteSpace(source.Value));
            var config = widget?.Config;
            unit = config?.Unit ?? unit;
            var timeStatus = ReadTime(source.UpdatedAt, out updated, log);
            if (widget?.ConfigurationInvalid == true) return Empty("error", "Stored configuration is unreadable");
            if (timeStatus == "error") return Empty("error", "Timestamp normalization failed");
            if (!source.DeviceExists || !source.DeviceActive || !source.Active ||
                string.Equals(source.DeviceState?.Trim(), "offline", StringComparison.OrdinalIgnoreCase))
            {
                log?.LogInformation("Device {DeviceId} exists={DeviceExists}, device active={DeviceActive}, capability active={CapabilityActive}, device offline={DeviceOffline}",
                    source.DeviceId, source.DeviceExists, source.DeviceActive, source.Active,
                    string.Equals(source.DeviceState?.Trim(), "offline", StringComparison.OrdinalIgnoreCase));
                return Empty("offline", "Device is missing, inactive or offline, or capability is inactive");
            }
            if (string.IsNullOrWhiteSpace(source.Value) || !source.UpdatedAt.HasValue || source.UpdatedAt == default(DateTime)) return Empty("no_data", "Current row has a blank value or no usable stored timestamp");
            if (timeStatus == "invalid_value") return Empty("invalid_value", "Stored local timestamp is invalid or ambiguous");
            if (updated > now) return Empty("invalid_value", "Normalized timestamp is in the future");
            var visual = source.DataType;
            var type = widget is null ? null : types.SingleOrDefault(t => t.Code == widget.WidgetType);
            if (visual is null || widget is not null && (type is null || !type.Enabled ||
                    !type.CompatibleDataTypes.Contains(visual, StringComparer.Ordinal) || widget.DataMode != "current_value"))
            {
                log?.LogInformation("Compatibility check failed: widget type {WidgetType}, type found={TypeFound}, type enabled={TypeEnabled}, data mode {DataMode}, capability visual type {VisualType}",
                    widget?.WidgetType, type is not null, type?.Enabled, widget?.DataMode, visual);
                return Empty("invalid_value", "Widget type, data mode or capability data type is incompatible");
            }
            if (!Convert(source, out var value))
                return Empty("invalid_value", "Stored value failed conversion for the source type");
            log?.LogDebug("Converted reading from {SourceType} to {ValueType}; normalized timestamp {ReadingAt}",
                source.NormalizedSourceType, value!.GetType().Name, updated);
            if (value is double or long or bool)
                log?.LogDebug("Validated scalar current reading {Value}", value);
            var status = (now - updated!.Value).TotalSeconds > 300 ? "stale" : "ok";
            var (label, icon) = Present(source, value!, config, unit);
            log?.LogInformation("Returning widget status {WidgetStatus}; reading at {ReadingAt}, age {ReadingAgeSeconds}s, stale threshold 300s",
                status, updated, (now - updated.Value).TotalSeconds);
            return new(value, unit, label, icon, status, updated);
        }
        catch (Exception ex) when (ex is not OutOfMemoryException and not OperationCanceledException)
        {
            // Corrupt data/configuration in a single widget must not remove the other widgets.
            log?.LogError(ex, "Reading resolution failed for device {DeviceId}; returning status error with null value and continuing the dashboard response", source.DeviceId);
            return new(null, unit, null, null, "error", updated);
        }
        DashboardReading Empty(string status, string reason)
        {
            log?.LogInformation("Returning widget status {WidgetStatus} with null value and reading timestamp {ReadingAt}. {Reason}",
                status, updated, reason);
            return new(null, unit, null, null, status, updated);
        }
    }

    private string? ReadTime(DateTime? stored, out DateTimeOffset? updated, ILogger? log)
    {
        updated = null;
        if (!stored.HasValue || stored.Value == default) return null;
        var time = stored.Value;
        if (time.Kind == DateTimeKind.Utc) { updated = new DateTimeOffset(time); return null; }
        if (time.Kind == DateTimeKind.Local) { updated = new DateTimeOffset(time).ToUniversalTime(); return null; }
        TimeZoneInfo zone;
        try
        {
            if (string.IsNullOrWhiteSpace(sourceTimeZone))
            {
                log?.LogWarning("DASH-DATA-002: Stored timestamp has unspecified DateTime kind and Dashboard:SourceTimeZone is missing; timestamp normalization failed");
                return "error";
            }
            zone = TimeZoneInfo.FindSystemTimeZoneById(sourceTimeZone);
            if (!zone.HasIanaId)
            {
                log?.LogWarning("DASH-DATA-003: Dashboard:SourceTimeZone resolved to a non-IANA zone; timestamp normalization failed");
                return "error";
            }
            log?.LogDebug("Normalizing unspecified stored timestamp using IANA zone {TimeZoneId}", zone.Id);
        }
        catch (Exception ex) when (ex is TimeZoneNotFoundException or InvalidTimeZoneException)
        {
            log?.LogWarning(ex, "DASH-DATA-003: Dashboard:SourceTimeZone could not be loaded; timestamp normalization failed");
            return "error";
        }
        if (zone.IsAmbiguousTime(time) || zone.IsInvalidTime(time)) return "invalid_value";
        try { updated = new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(time, zone)); }
        catch (ArgumentException ex)
        {
            log?.LogWarning(ex, "Timestamp conversion failed for stored time {StoredTimestamp} in IANA zone {TimeZoneId}; reading is invalid",
                time, zone.Id);
            return "invalid_value";
        }
        return null;
    }

    private static bool Convert(DashboardCapability source, out object? value)
    {
        value = null;
        var raw = source.Value!.Trim();
        var token = raw.ToLowerInvariant();
        switch (source.NormalizedSourceType)
        {
            case "float":
                if (!Numeric.IsMatch(raw) || !double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || !double.IsFinite(number)) return false;
                value = number; return true;
            case "integer":
                if (!Integer.IsMatch(raw) || !long.TryParse(raw, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var integer)) return false;
                value = integer; return true;
            case "boolean":
                if (token is not ("true" or "false")) return false;
                value = token == "true"; return true;
            case "detection":
                if (token is not ("true" or "false" or "detected" or "undetected")) return false;
                value = token is "true" or "detected"; return true;
            case "open_closed":
                value = token switch { "true" or "closed" => "closed", "false" or "open" => "open", _ => null }; break;
            case "on_off": case "power":
                value = token switch { "true" or "on" => "on", "false" or "off" => "off", _ => null }; break;
            case "press":
                value = token switch { "true" or "pressed" => "pressed", "false" or "released" => "released", _ => null }; break;
            case "text": value = source.Value; break;
            case "time":
                if (!Instant.IsMatch(raw) || !DateTimeOffset.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out var instant)) return false;
                value = instant.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'", CultureInfo.InvariantCulture); break;
        }
        return value is not null;
    }

    private static (string? Label, string? Icon) Present(DashboardCapability source, object value, DashboardWidgetConfig? config, string? unit)
    {
        var visual = source.DataType;
        if (visual == "numeric")
        {
            var decimals = config?.Decimals ?? 1;
            var format = "F" + decimals.ToString(CultureInfo.InvariantCulture);
            // Decimal source text preserves decimal midpoint rounding (e.g. 1.005 -> 1.01).
            // The double fallback retains the full finite range of float readings.
            var label = value is long integer ? integer.ToString(format, CultureInfo.InvariantCulture)
                : decimal.TryParse(source.Value!.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var precise)
                    ? Math.Round(precise, decimals, MidpointRounding.AwayFromZero).ToString(format, CultureInfo.InvariantCulture)
                    : Math.Round((double)value, decimals, MidpointRounding.AwayFromZero).ToString(format, CultureInfo.InvariantCulture);
            return (label + (unit is null ? "" : " " + unit), null);
        }
        if (visual is "text" or "event") return ((string)value, null);
        if (config is null) return (value.ToString(), null); // Metadata list does not expose presentation fields.
        var invert = config.InvertState!.Value;
        string key;
        if (visual == "logical") key = (bool)value ^ invert ? "on" : "off";
        else
        {
            key = (string)value;
            if (invert) key = key switch
            {
                "open" => "closed", "closed" => "open", "on" => "off", "off" => "on",
                "pressed" => "released", "released" => "pressed", _ => key
            };
        }
        return key switch
        {
            "on" => (config.OnLabel, config.OnIcon), "off" => (config.OffLabel, config.OffIcon),
            "open" => (config.OpenLabel, config.OpenIcon), "closed" => (config.ClosedLabel, config.ClosedIcon),
            "pressed" => (config.PressedLabel, config.PressedIcon), "released" => (config.ReleasedLabel, config.ReleasedIcon),
            _ => (null, null)
        };
    }
}
