using System.Data;
using System.Text.Json;
using Core.Contracts.Repositories;
using Core.Contracts.Services;
using Core.Entities;
using Core.Exceptions;
using Dapper;
using Microsoft.Extensions.Logging;

namespace Data.Repositories;

internal class DashboardRepository(ILogger<DashboardRepository> logger, IDbConnection connection) : IDashboardRepository
{
    private static readonly JsonSerializerOptions ConfigJsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private IDbTransaction? transaction;

    public async Task<IEnumerable<Dashboard>> GetAllAsync(CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(DashboardQuery.GetAllDashboards, transaction: transaction, cancellationToken: cancellationToken);
        var dashboards = (await connection.QueryAsync<Dashboard>(command)).ToArray();
        var widgets = await connection.QueryAsync<DashboardWidgetRow>(new CommandDefinition(
            DashboardWidgetQuery.GetAllWidgets, transaction: transaction, cancellationToken: cancellationToken));
        var grouped = widgets.Select(MapWidget).ToLookup(widget => widget.DashboardId);
        foreach (var dashboard in dashboards) dashboard.Widgets = grouped[dashboard.Id].ToArray();
        return dashboards;
    }

    public async Task<Dashboard?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(DashboardQuery.GetById, new { id }, transaction: transaction, cancellationToken: cancellationToken);
        logger.LogDebug("Querying MySQL for dashboard {DashboardId} using {Query}", id, nameof(DashboardQuery.GetById));
        var dashboard = await connection.QuerySingleOrDefaultAsync<Dashboard>(command);
        if (dashboard is null) return null;
        logger.LogDebug("Querying MySQL widgets for dashboard {DashboardId} using {Query}", id, nameof(DashboardWidgetQuery.GetByDashboardId));
        var widgets = await connection.QueryAsync<DashboardWidgetRow>(new CommandDefinition(
            DashboardWidgetQuery.GetByDashboardId, new { dashboardId = id }, transaction: transaction, cancellationToken: cancellationToken));
        dashboard.Widgets = widgets.Select(MapWidget).ToArray();
        return dashboard;
    }

    public async Task AddAsync(Dashboard dashboard, CancellationToken cancellationToken)
    {
        using var current = await BeginWriteAsync(cancellationToken);
        try
        {
            await ClearDefaultAsync(dashboard, cancellationToken);
            var command = new CommandDefinition(DashboardQuery.Insert, dashboard, transaction: current, cancellationToken: cancellationToken);
            dashboard.Id = await connection.ExecuteScalarAsync<long>(command);
            current.Commit();
        }
        catch (Exception exception)
        {
            Rollback(current);
            logger.LogError(exception, "Erro ao persistir Dashboard");
            throw;
        }
        finally
        {
            transaction = null;
            connection.Close();
        }
    }

    public async Task<TResult> UpdateAsync<TResult>(long id, DashboardRequest request,
        Func<Dashboard, IReadOnlyDictionary<int, DashboardCapability>, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        using var current = await BeginWriteAsync(cancellationToken);
        var phase = "mutation";
        try
        {
            var dashboard = await GetByIdAsync(id, cancellationToken) ?? throw Missing("DASHBOARD_NOT_FOUND");
            if (dashboard.Update(request))
            {
                await ClearDefaultAsync(dashboard, cancellationToken);
                var command = new CommandDefinition(DashboardQuery.Update, dashboard, transaction: current, cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }
            phase = "preparation";
            var capabilities = new Dictionary<int, DashboardCapability>();
            var ids = dashboard.Widgets.Select(widget => widget.CapabilityId).Distinct().ToArray();
            if (ids.Length > 0)
            {
                var command = new CommandDefinition(DashboardCapabilityQuery.GetByIds, new { ids },
                    transaction: current, cancellationToken: cancellationToken);
                var sources = await connection.QueryAsync<DashboardCapability>(command);
                capabilities = sources.ToDictionary(source => source.CapabilityId);
            }
            var response = prepareResponse(dashboard, capabilities);
            cancellationToken.ThrowIfCancellationRequested();
            phase = "commit";
            current.Commit();
            return response;
        }
        catch (Exception exception)
        {
            var rolledBack = Rollback(current);
            logger.LogError("Falha em {Operation} na fase {Phase}; tipo={ExceptionType}; rollback retornou={RollbackReturned}; commit incerto={CommitUncertain}",
                nameof(UpdateAsync), phase, exception.GetType().Name, rolledBack, phase == "commit");
            throw;
        }
        finally
        {
            transaction = null;
            connection.Close();
        }
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        using var current = await BeginWriteAsync(cancellationToken);
        try
        {
            var command = new CommandDefinition(DashboardQuery.Delete, new { id }, transaction: current, cancellationToken: cancellationToken);
            var affectedRows = await connection.ExecuteAsync(command);
            current.Commit();
            return affectedRows > 0;
        }
        catch (Exception exception)
        {
            Rollback(current);
            logger.LogError(exception, "Erro ao persistir Dashboard");
            throw;
        }
        finally
        {
            transaction = null;
            connection.Close();
        }
    }

    public async Task<TResult> AddWidgetAsync<TResult>(long dashboardId, DashboardWidgetRequest request,
        Func<DashboardWidget, DashboardCapability, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        using var current = await BeginWriteAsync(cancellationToken);
        var phase = "mutation";
        try
        {
            var (widget, source, _) = await PrepareWidgetAsync(dashboardId, null, request, cancellationToken);
            var command = new CommandDefinition(DashboardWidgetQuery.Insert, WidgetParameters(widget), transaction: current, cancellationToken: cancellationToken);
            widget.Id = await connection.ExecuteScalarAsync<long>(command);
            phase = "preparation";
            var response = prepareResponse(widget, source);
            cancellationToken.ThrowIfCancellationRequested();
            phase = "commit";
            current.Commit();
            return response;
        }
        catch (Exception exception)
        {
            var rolledBack = Rollback(current);
            logger.LogError("Falha em {Operation} na fase {Phase}; tipo={ExceptionType}; rollback retornou={RollbackReturned}; commit incerto={CommitUncertain}",
                nameof(AddWidgetAsync), phase, exception.GetType().Name, rolledBack, phase == "commit");
            throw;
        }
        finally
        {
            transaction = null;
            connection.Close();
        }
    }

    public async Task<TResult> UpdateWidgetAsync<TResult>(long dashboardId, long widgetId, DashboardWidgetRequest request,
        Func<DashboardWidget, DashboardCapability, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        using var current = await BeginWriteAsync(cancellationToken);
        var phase = "mutation";
        try
        {
            var (widget, source, changed) = await PrepareWidgetAsync(dashboardId, widgetId, request, cancellationToken);
            if (changed || request.ConfigSpecified)
            {
                var command = new CommandDefinition(DashboardWidgetQuery.Update, WidgetParameters(widget, request.ConfigSpecified),
                    transaction: current, cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }
            phase = "preparation";
            var response = prepareResponse(widget, source);
            cancellationToken.ThrowIfCancellationRequested();
            phase = "commit";
            current.Commit();
            return response;
        }
        catch (Exception exception)
        {
            var rolledBack = Rollback(current);
            logger.LogError("Falha em {Operation} na fase {Phase}; tipo={ExceptionType}; rollback retornou={RollbackReturned}; commit incerto={CommitUncertain}",
                nameof(UpdateWidgetAsync), phase, exception.GetType().Name, rolledBack, phase == "commit");
            throw;
        }
        finally
        {
            transaction = null;
            connection.Close();
        }
    }

    public async Task<bool> DeleteWidgetAsync(long dashboardId, long widgetId, CancellationToken cancellationToken)
    {
        using var current = await BeginWriteAsync(cancellationToken);
        try
        {
            if (await GetByIdAsync(dashboardId, cancellationToken) is null) throw Missing("DASHBOARD_NOT_FOUND");
            var command = new CommandDefinition(DashboardWidgetQuery.Delete, new { dashboardId, widgetId }, transaction: current, cancellationToken: cancellationToken);
            var affectedRows = await connection.ExecuteAsync(command);
            current.Commit();
            return affectedRows > 0;
        }
        catch (Exception exception)
        {
            Rollback(current);
            logger.LogError(exception, "Erro ao persistir Dashboard");
            throw;
        }
        finally
        {
            transaction = null;
            connection.Close();
        }
    }

    public async Task<TResult> UpdateWidgetOrderAsync<TResult>(long dashboardId, IReadOnlyList<long> widgetIds,
        Func<IReadOnlyList<long>, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        using var current = await BeginWriteAsync(cancellationToken);
        var phase = "validation";
        try
        {
            var dashboard = await connection.QuerySingleOrDefaultAsync<Dashboard>(new CommandDefinition(
                DashboardQuery.GetById, new { id = dashboardId }, transaction: current, cancellationToken: cancellationToken));
            if (dashboard is null) throw Missing("DASHBOARD_NOT_FOUND");

            var rows = await connection.QueryAsync<(long Id, int DisplayOrder)>(new CommandDefinition(
                DashboardWidgetQuery.GetOrderByDashboardId, new { dashboardId }, transaction: current, cancellationToken: cancellationToken));
            var ranks = rows.ToDictionary(row => row.Id, row => row.DisplayOrder);
            if (widgetIds.Count != ranks.Count || widgetIds.Any(id => !ranks.ContainsKey(id)))
                throw new DashboardExceptionDomain("WIDGET_ORDER_CONFLICT", "A lista não corresponde aos widgets do Dashboard.");

            phase = "mutation";
            var updatedAt = DateTime.UtcNow;
            for (var displayOrder = 0; displayOrder < widgetIds.Count; displayOrder++)
            {
                var widgetId = widgetIds[displayOrder];
                if (ranks[widgetId] == displayOrder) continue;
                var command = new CommandDefinition(DashboardWidgetQuery.UpdateOrder,
                    new { dashboardId, widgetId, displayOrder, updatedAt }, transaction: current, cancellationToken: cancellationToken);
                await connection.ExecuteAsync(command);
            }

            phase = "preparation";
            var response = prepareResponse(widgetIds);
            cancellationToken.ThrowIfCancellationRequested();
            phase = "commit";
            current.Commit();
            return response;
        }
        catch (Exception exception)
        {
            var rolledBack = Rollback(current);
            logger.LogError("Falha em {Operation} na fase {Phase}; tipo={ExceptionType}; rollback retornou={RollbackReturned}; commit incerto={CommitUncertain}",
                nameof(UpdateWidgetOrderAsync), phase, exception.GetType().Name, rolledBack, phase == "commit");
            throw;
        }
        finally
        {
            transaction = null;
            connection.Close();
        }
    }

    private async Task<(DashboardWidget Widget, DashboardCapability Source, bool Changed)> PrepareWidgetAsync(long dashboardId, long? widgetId, DashboardWidgetRequest request, CancellationToken cancellationToken)
    {
        var dashboard = await GetByIdAsync(dashboardId, cancellationToken) ?? throw Missing("DASHBOARD_NOT_FOUND");
        var widget = widgetId.HasValue
            ? dashboard.Widgets.SingleOrDefault(widget => widget.Id == widgetId.Value) ?? throw Missing("WIDGET_NOT_FOUND")
            : new DashboardWidget { DashboardId = dashboardId };
        var capabilityId = !widgetId.HasValue || request.CapabilityIdSpecified ? request.CapabilityId : widget.CapabilityId;
        var widgetType = !widgetId.HasValue || request.WidgetTypeSpecified ? request.WidgetType : widget.WidgetType;
        if (capabilityId is null or <= 0) throw new DashboardExceptionDomain("INVALID_REQUEST", "capabilityId deve ser positivo.", "capabilityId");
        if (string.IsNullOrEmpty(widgetType)) throw new DashboardExceptionDomain("INVALID_REQUEST", "widgetType é obrigatório.", "widgetType");
        var type = (await GetWidgetTypesAsync(cancellationToken)).SingleOrDefault(type => type.Code == widgetType) ?? throw Missing("WIDGET_TYPE_NOT_FOUND");
        if (!type.Enabled) throw new DashboardExceptionDomain("WIDGET_TYPE_DISABLED", "Tipo de widget desabilitado.", "widgetType");
        var source = await GetCapabilityByIdAsync(capabilityId.Value, cancellationToken) ?? throw Missing("CAPABILITY_NOT_FOUND");
        if (request.DeviceIdSpecified && request.DeviceId is not null)
        {
            var command = new CommandDefinition(DashboardCapabilityQuery.DeviceExists, new { deviceId = request.DeviceId }, transaction: transaction, cancellationToken: cancellationToken);
            if (!await connection.ExecuteScalarAsync<bool>(command)) throw Missing("DEVICE_NOT_FOUND");
            if (!string.Equals(request.DeviceId, source.DeviceId, StringComparison.Ordinal))
                throw new DashboardExceptionDomain("DEVICE_CAPABILITY_MISMATCH", "Device não pertence à capability.", "deviceId");
        }
        var changed = widget.Update(request, type, source, create: !widgetId.HasValue);
        if (!widgetId.HasValue && !request.DisplayOrderSpecified)
        {
            var maximum = dashboard.Widgets.Select(existing => existing.DisplayOrder).DefaultIfEmpty(-1).Max();
            if (maximum == int.MaxValue)
                throw new DashboardExceptionDomain("DISPLAY_ORDER_LIMIT_REACHED", "Limite da ordenação automática atingido.");
            widget.DisplayOrder = maximum + 1;
        }
        return (widget, source, changed);
    }

    private async Task<IDbTransaction> BeginWriteAsync(CancellationToken cancellationToken)
    {
        if (connection.State != ConnectionState.Open) connection.Open();
        transaction = connection.BeginTransaction(IsolationLevel.ReadCommitted);
        try
        {
            var command = new CommandDefinition(DashboardQuery.GetWriteLock, transaction: transaction, cancellationToken: cancellationToken);
            await connection.QuerySingleAsync<int>(command);
            return transaction;
        }
        catch (Exception exception)
        {
            var rolledBack = Rollback(transaction);
            logger.LogError("Falha ao adquirir a trava de escrita do Dashboard; tipo={ExceptionType}; rollback retornou={RollbackReturned}",
                exception.GetType().Name, rolledBack);
            transaction.Dispose();
            transaction = null;
            connection.Close();
            throw;
        }
    }

    private static bool Rollback(IDbTransaction current)
    {
        try
        {
            current.Rollback();
            return true;
        }
        catch (Exception exception) when (exception is System.Data.Common.DbException or InvalidOperationException)
        {
            return false;
        }
    }

    private async Task ClearDefaultAsync(Dashboard dashboard, CancellationToken cancellationToken)
    {
        if (!dashboard.IsDefault) return;
        var command = new CommandDefinition(DashboardQuery.RemoveDefault,
            new { id = dashboard.Id, updatedAt = dashboard.UpdatedAt ?? dashboard.CreatedAt }, transaction: transaction, cancellationToken: cancellationToken);
        await connection.ExecuteAsync(command);
    }

    public async Task<IEnumerable<DashboardWidgetType>> GetWidgetTypesAsync(CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(DashboardWidgetTypeQuery.GetAllWidgetTypes, transaction: transaction, cancellationToken: cancellationToken);
        logger.LogDebug("Querying MySQL widget types using {Query}", nameof(DashboardWidgetTypeQuery.GetAllWidgetTypes));
        var rows = await connection.QueryAsync<DashboardWidgetTypeRow>(command);
        return rows.Select(row =>
        {
            row.CompatibleDataTypes = JsonSerializer.Deserialize<string[]>(row.CompatibleDataTypesJson)!;
            row.DefaultConfig = ReadConfig(row.DefaultConfigJson, row.Code, catalogDefaults: true);
            return (DashboardWidgetType)row;
        }).OrderBy(type => type.Code, StringComparer.Ordinal).ToArray();
    }

    public Task<IEnumerable<DashboardCapability>> GetCapabilitiesAsync(CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(DashboardCapabilityQuery.GetOrdered, transaction: transaction, cancellationToken: cancellationToken);
        logger.LogDebug("Querying MySQL current readings from Capabilities.Value and Capabilities.UpdatedAt using {Query}", nameof(DashboardCapabilityQuery.GetOrdered));
        return connection.QueryAsync<DashboardCapability>(command);
    }

    public Task<DashboardCapability?> GetCapabilityByIdAsync(int id, CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(transaction is null ? DashboardCapabilityQuery.GetById : DashboardCapabilityQuery.GetByIdForUpdate,
            new { id }, transaction: transaction, cancellationToken: cancellationToken);
        return connection.QuerySingleOrDefaultAsync<DashboardCapability>(command);
    }

    private static DashboardExceptionDomain Missing(string code) => new(code, "Recurso não encontrado.");

    private DashboardWidget MapWidget(DashboardWidgetRow row)
    {
        try
        {
            row.Config = ReadConfig(row.ConfigJson, row.WidgetType);
            // An empty legacy object is readable. Validate the scale when a Gauge stores one or any threshold.
            var config = row.Config;
            if (row.WidgetType == "gauge" && (config.Min.HasValue || config.Max.HasValue ||
                config.DangerBelow.HasValue || config.WarningBelow.HasValue ||
                config.WarningFrom.HasValue || config.DangerFrom.HasValue))
                config.ValidateGauge();
        }
        catch (Exception exception) when (exception is JsonException or DashboardExceptionDomain or
            ArgumentException or InvalidOperationException or FormatException or OverflowException)
        {
            row.Config = new DashboardWidgetConfig();
            row.ConfigurationInvalid = true;
            logger.LogWarning(exception, "DASH-DATA-001: Stored configuration for dashboard {DashboardId} widget {WidgetId} is unreadable; continuing with an empty configuration and configUnreadable=true",
                row.DashboardId, row.Id);
        }
        return row;
    }

    private static object WidgetParameters(DashboardWidget widget, bool replaceConfig = true) => new
    {
        widget.Id, widget.DashboardId, widget.CapabilityId, widget.Title, widget.WidgetType, widget.DataMode,
        widget.X, widget.Y, widget.Width, widget.Height, ConfigJson = replaceConfig ? WriteConfig(widget.Config) : null,
        widget.RefreshIntervalSeconds, widget.DisplayOrder, widget.CreatedAt, widget.UpdatedAt
    };

    private static string WriteConfig(DashboardWidgetConfig config) => JsonSerializer.Serialize(
        config.Fields.ToDictionary(field => JsonNamingPolicy.CamelCase.ConvertName(field.ToString()), field => config.GetValue(field)),
        ConfigJsonOptions);

    private static DashboardWidgetConfig ReadConfig(string json, string widgetType, bool catalogDefaults = false)
    {
        using var document = JsonDocument.Parse(json);
        var config = new DashboardWidgetConfig();
        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (string.Equals(property.Name, "showLastUpdated", StringComparison.OrdinalIgnoreCase)) continue;
            if (!Enum.TryParse<DashboardConfigField>(property.Name, ignoreCase: true, out var field) ||
                !string.Equals(property.Name, field.ToString(), StringComparison.OrdinalIgnoreCase) ||
                config.Fields.Contains(field) ||
                (field == DashboardConfigField.Appearance && !DashboardWidgetConfig.SupportsAppearance(widgetType)) ||
                (field is DashboardConfigField.DangerBelow or DashboardConfigField.WarningBelow && widgetType != "gauge"))
                throw new JsonException("Campo de configuração armazenado inválido.");
            object? value = property.Value.ValueKind == JsonValueKind.Null ? null : field switch
            {
                DashboardConfigField.Min or DashboardConfigField.Max or DashboardConfigField.DangerBelow or
                    DashboardConfigField.WarningBelow or DashboardConfigField.WarningFrom or DashboardConfigField.DangerFrom => property.Value.GetDouble(),
                DashboardConfigField.Decimals => property.Value.GetInt32(),
                DashboardConfigField.InvertState => property.Value.GetBoolean(),
                DashboardConfigField.Appearance => ReadAppearance(property.Value),
                _ => property.Value.GetString()
            };
            if (value is double number && !double.IsFinite(number))
                throw new JsonException("Valor numérico armazenado inválido.");
            config.SetValue(field, value);
        }
        config.ApplyAppearanceDefaults(widgetType, catalogDefaults);
        return config;
    }

    private static DashboardWidgetAppearance ReadAppearance(JsonElement element)
    {
        var fields = new HashSet<string>(StringComparer.Ordinal);
        var appearance = new DashboardWidgetAppearance();
        foreach (var property in element.EnumerateObject())
        {
            if (!fields.Add(property.Name)) throw new JsonException("Campo de aparência armazenado duplicado.");
            appearance = property.Name switch
            {
                "symbol" => appearance with { Symbol = property.Value.GetString() },
                "primaryColor" => appearance with { PrimaryColor = property.Value.GetString() },
                "warningColor" => appearance with { WarningColor = property.Value.GetString() },
                "dangerColor" => appearance with { DangerColor = property.Value.GetString() },
                "inactiveColor" => appearance with { InactiveColor = property.Value.GetString() },
                "style" => appearance with { Style = property.Value.GetString() ?? DashboardWidgetAppearance.DefaultStyle },
                "showLastUpdated" => appearance with
                {
                    ShowLastUpdated = property.Value.ValueKind == JsonValueKind.Null || property.Value.GetBoolean()
                },
                _ => throw new JsonException("Campo de aparência armazenado inválido.")
            };
        }
        appearance.Validate();
        return appearance;
    }

    private class DashboardWidgetRow : DashboardWidget
    {
        public string ConfigJson { get; set; } = "{}";
    }
    private class DashboardWidgetTypeRow : DashboardWidgetType
    {
        public string CompatibleDataTypesJson { get; set; } = "[]";
        public string DefaultConfigJson { get; set; } = "{}";
    }
}
