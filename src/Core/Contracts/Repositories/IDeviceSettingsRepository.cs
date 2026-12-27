using Core.Entities;

namespace Core.Contracts.Repositories;

public interface IDeviceSettingsRepository : IRepository
{
    Task SaveAsync(string deviceId, IEnumerable<Settings> settings, CancellationToken cancellationToken);
    Task<IReadOnlyList<EffectiveDeviceSetting>> GetByDeviceIdAsync(string deviceId, IReadOnlyList<string> scopes,
        DeviceSettingFields fields, CancellationToken cancellationToken);
    Task<bool> ResetAsync(string deviceId, CancellationToken cancellationToken);
}
