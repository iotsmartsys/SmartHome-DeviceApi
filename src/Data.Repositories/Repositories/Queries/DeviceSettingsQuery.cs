internal class DeviceSettingsQuery
{
    public const string InsertOrUpdateDeviceSettingsByDeviceId = @"
        INSERT INTO DeviceSettings (DeviceId, Name, Value, Description)
        VALUES (
            (SELECT Id FROM Devices WHERE DeviceId = @DeviceId),
            @Name,
            @Value,
            @Description
        ) AS new
        ON DUPLICATE KEY UPDATE
            Value = new.Value,
            Description = CASE
                WHEN new.Description IS NOT NULL AND TRIM(new.Description) <> '' THEN new.Description
                ELSE DeviceSettings.Description
            END;
        ";

    public const string GetEffectiveDeviceSettings = @"
        WITH RequestedDevice AS (
            SELECT Id FROM Devices WHERE DeviceId = @DeviceId
        )
        SELECT {0}
        FROM RequestedDevice device
        INNER JOIN DeviceSettings custom ON custom.DeviceId = device.Id
        UNION ALL
        SELECT {1}
        FROM RequestedDevice device
        CROSS JOIN Settings defaults
        WHERE defaults.Scopes IN @Scopes
          AND NOT EXISTS (
              SELECT 1
              FROM DeviceSettings custom
              WHERE custom.DeviceId = device.Id AND custom.Name = defaults.Name
          )
        ORDER BY Name;
        ";

    public const string GetDeviceKeyByDeviceId = @"
        SELECT Id
        FROM Devices
        WHERE DeviceId = @DeviceId;
        ";

    public const string DeleteDeviceSettingsByDeviceKey = @"
        DELETE FROM DeviceSettings
        WHERE DeviceId = @DeviceKey;
        ";
}
