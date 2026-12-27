using System.Data;
using Core.Contracts.Repositories;
using Core.Entities;
using Dapper;
using Microsoft.Extensions.Logging;

namespace Data.Repositories;

internal class DeviceSettingsRepository(ILogger<DeviceSettingsRepository> logger, IDbConnection connection) : IDeviceSettingsRepository
{
    public async Task SaveAsync(string deviceId, IEnumerable<Settings> settings, CancellationToken cancellationToken)
    {
        connection.Open();
        var transaction = connection.BeginTransaction();
        try
        {
            logger.LogInformation("Salvando settings");
            foreach (var setting in settings)
            {
                var command = new CommandDefinition(DeviceSettingsQuery.InsertOrUpdateDeviceSettingsByDeviceId, new
                {
                    DeviceId = deviceId,
                    Name = setting.Name,
                    Value = setting.Value,
                    Description = setting.Description
                }, transaction: transaction, cancellationToken: cancellationToken);

                await connection.ExecuteAsync(command);
                logger.LogInformation("Settings salvas com sucesso");
            }

            transaction.Commit();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao salvar settings");
            transaction.Rollback();
            throw;
        }
        finally
        {
            if (connection.State != ConnectionState.Closed)
                connection.Close();
        }
    }

    public async Task<IReadOnlyList<EffectiveDeviceSetting>> GetByDeviceIdAsync(string deviceId, IReadOnlyList<string> scopes,
        DeviceSettingFields fields, CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Buscando settings do device {DeviceId}", deviceId);
            var command = new DeviceSettingsQueryBuilder(deviceId)
                .WithScopes(scopes)
                .WithFields(fields)
                .WithCancellationToken(cancellationToken)
                .Build();

            var result = await connection.QueryAsync<EffectiveDeviceSetting>(command);
            logger.LogInformation("Settings do device {DeviceId} buscadas com sucesso", deviceId);
            return result.AsList();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao buscar settings do device {DeviceId}", deviceId);
            throw;
        }
        finally
        {
            if (connection.State != ConnectionState.Closed)
                connection.Close();
        }
    }

    public async Task<bool> ResetAsync(string deviceId, CancellationToken cancellationToken)
    {
        try
        {
            var getDeviceKeyCommand = new CommandDefinition(DeviceSettingsQuery.GetDeviceKeyByDeviceId, new
            {
                DeviceId = deviceId
            }, cancellationToken: cancellationToken);

            var deviceKey = await connection.QuerySingleOrDefaultAsync<long?>(getDeviceKeyCommand);
            if (!deviceKey.HasValue)
                return false;

            var deleteCommand = new CommandDefinition(DeviceSettingsQuery.DeleteDeviceSettingsByDeviceKey, new
            {
                DeviceKey = deviceKey.Value
            }, cancellationToken: cancellationToken);

            await connection.ExecuteAsync(deleteCommand);
            return true;
        }
        finally
        {
            if (connection.State != ConnectionState.Closed)
                connection.Close();
        }
    }
}
