using Core.Entities;
using Newtonsoft.Json.Linq;

namespace Api.Models;

internal sealed class DeviceSettingsProjection
{
    private static readonly (string Name, DeviceSettingFields Flag, Func<EffectiveDeviceSetting, string?> Read)[] Columns =
    [
        ("name", DeviceSettingFields.Name, setting => setting.Name),
        ("description", DeviceSettingFields.Description, setting => setting.Description),
        ("value", DeviceSettingFields.Value, setting => setting.Value),
        ("type", DeviceSettingFields.Type, setting => setting.Type)
    ];

    public DeviceSettingsProjection(string? fields)
    {
        if (string.IsNullOrWhiteSpace(fields))
            return;

        IsExplicit = true;
        Fields = 0;
        var requested = fields.Split(',', StringSplitOptions.TrimEntries).ToHashSet(StringComparer.Ordinal);
        foreach (var column in Columns)
        {
            if (requested.Remove(column.Name))
                Fields |= column.Flag;
        }
        UnknownFields = requested.ToArray();
    }

    public bool IsExplicit { get; }
    public DeviceSettingFields Fields { get; } =
        DeviceSettingFields.Name | DeviceSettingFields.Description | DeviceSettingFields.Value;
    public IReadOnlyList<string> UnknownFields { get; } = [];

    public JObject ToJson(EffectiveDeviceSetting setting)
    {
        var result = new JObject();
        foreach (var column in Columns)
        {
            if (Fields.HasFlag(column.Flag))
                result.Add(column.Name, new JValue(column.Read(setting)));
        }
        return result;
    }
}
