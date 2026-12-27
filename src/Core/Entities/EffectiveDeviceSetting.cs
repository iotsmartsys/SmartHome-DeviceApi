namespace Core.Entities;

public sealed class EffectiveDeviceSetting
{
    public string Name { get; init; } = default!;
    public string? Description { get; init; }
    public string? Value { get; init; }
    public string? Type { get; init; }
}

[Flags]
public enum DeviceSettingFields
{
    Name = 1,
    Description = 2,
    Value = 4,
    Type = 8
}
