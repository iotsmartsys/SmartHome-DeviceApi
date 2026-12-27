using Api.Models;
using Core.Contracts.Repositories;
using DeviceSettingFields = Core.Entities.DeviceSettingFields;
using Microsoft.AspNetCore.Mvc;

namespace SmartHome_Api.Controllers;

[Route("api/v1/devices/{device_id}/settings")]
[ApiController]
public class DeviceSettingsController : ControllerBase
{
    [HttpGet()]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Settings))]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetDeviceSettingsAsync([FromRoute] string device_id, [FromQuery] DeviceSettingsQuery? query, [FromServices] IDeviceSettingsRepository repository, CancellationToken cancellationToken)
    {
        var keyValue = query?.use_key_value is "true" or "yes";
        var projection = new DeviceSettingsProjection(query?.fields);
        if (projection.UnknownFields.Count > 0)
            ModelState.AddModelError("fields", $"Unknown fields: {string.Join(", ", projection.UnknownFields)}.");
        if (projection.IsExplicit && !keyValue)
            ModelState.AddModelError("fields", "Field projection requires key/value format.");
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var scopes = query?.scopes?.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var columns = keyValue ? projection.Fields : DeviceSettingFields.Name | DeviceSettingFields.Value;
        var settings = await repository.GetByDeviceIdAsync(
            device_id, scopes is { Length: > 0 } ? scopes : ["devices"], columns, cancellationToken);

        if (settings.Count == 0)
            return NotFound($"No settings found for device with ID '{device_id}'.");

        if (keyValue)
        {
            if (projection.IsExplicit)
                return Ok(settings.Select(projection.ToJson));
            return Ok(settings.Select(setting => new Settings(setting.Name, setting.Value, setting.Description)));
        }

        var storedPrefixes = settings.FirstOrDefault(setting =>
            SettingsKeyTypes.prefix_auto_format_properies_json.Is(setting.Name))?.Value;
        var prefixes = query?.prefix_auto_format_properties_json?.Split(',') ?? storedPrefixes?.Split(',') ?? [];
        return Ok(DataParserHelper.ToDictionary(settings, prefixes));
    }

    [HttpPut()]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateDeviceSettingsAsync([FromRoute] string device_id, [FromBody] IEnumerable<Settings> settings, [FromServices] IDeviceSettingsRepository repository, CancellationToken cancellationToken)
    {
        if (settings == null || !settings.Any())
        {
            return BadRequest("Settings cannot be null or empty.");
        }

        await repository.SaveAsync(device_id, settings.Select(s => (Core.Entities.Settings)s), cancellationToken);

        return NoContent();
    }

    [HttpPut("reset")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResetDeviceSettingsAsync([FromRoute] string device_id, [FromServices] IDeviceSettingsRepository repository, CancellationToken cancellationToken)
    {
        var deviceFound = await repository.ResetAsync(device_id, cancellationToken);
        if (!deviceFound)
            return NotFound();

        return NoContent();
    }

}
public record class DeviceSettingsQuery(string? prefix_auto_format_properties_json, string? use_key_value, string? scopes = null, string? fields = null);