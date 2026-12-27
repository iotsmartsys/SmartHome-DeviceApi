using Core.Entities;
using Dapper;

namespace Data.Repositories;

internal sealed class DeviceSettingsQueryBuilder(string deviceId)
{
    private IReadOnlyList<string> _scopes = ["devices"];
    private DeviceSettingFields _fields;
    private CancellationToken _cancellationToken;

    public DeviceSettingsQueryBuilder WithScopes(IReadOnlyList<string> scopes)
    {
        _scopes = scopes;
        return this;
    }

    public DeviceSettingsQueryBuilder WithFields(DeviceSettingFields fields)
    {
        _fields = fields;
        return this;
    }

    public DeviceSettingsQueryBuilder WithCancellationToken(CancellationToken cancellationToken)
    {
        _cancellationToken = cancellationToken;
        return this;
    }

    public CommandDefinition Build()
    {
        var custom = new List<string> { "custom.Name" };
        var defaults = new List<string> { "defaults.Name" };

        if (_fields.HasFlag(DeviceSettingFields.Description))
        {
            custom.Add("custom.Description");
            defaults.Add("defaults.Description");
        }
        if (_fields.HasFlag(DeviceSettingFields.Value))
        {
            custom.Add("custom.Value");
            defaults.Add("defaults.Value");
        }
        if (_fields.HasFlag(DeviceSettingFields.Type))
        {
            custom.Add("NULL AS Type");
            defaults.Add("defaults.Type");
        }

        var sql = string.Format(
            DeviceSettingsQuery.GetEffectiveDeviceSettings,
            string.Join(", ", custom),
            string.Join(", ", defaults));

        return new CommandDefinition(sql, new { DeviceId = deviceId, Scopes = _scopes },
            cancellationToken: _cancellationToken);
    }
}
