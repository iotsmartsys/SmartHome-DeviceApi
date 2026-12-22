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

    public async Task<Dashboard?> GetByIdAsync(long id, CancellationToken cancellationToken, bool logDataQuery = false)
    {
        var command = new CommandDefinition(DashboardQuery.GetById, new { id }, transaction: transaction, cancellationToken: cancellationToken);
        if (logDataQuery) logger.LogInformation("Querying MySQL for dashboard {DashboardId} using {Query}", id, nameof(DashboardQuery.GetById));
        var dashboard = await connection.QuerySingleOrDefaultAsync<Dashboard>(command);
        if (logDataQuery) logger.LogInformation("MySQL dashboard {DashboardId} found={DashboardFound}", id, dashboard is not null);
        if (dashboard is null) return null;
        if (logDataQuery) logger.LogInformation("Querying MySQL widgets for dashboard {DashboardId} using {Query}", id, nameof(DashboardWidgetQuery.GetByDashboardId));
        var widgets = await connection.QueryAsync<DashboardWidgetRow>(new CommandDefinition(
            DashboardWidgetQuery.GetByDashboardId, new { dashboardId = id }, transaction: transaction, cancellationToken: cancellationToken));
        dashboard.Widgets = widgets.Select(row => MapWidget(row, logDataQuery)).ToArray();
        if (logDataQuery) logger.LogInformation("Loaded {WidgetCount} widgets for dashboard {DashboardId}", dashboard.Widgets.Count(), id);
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
            if (changed)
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
        catch
        {
            Rollback(transaction);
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

    public async Task<IEnumerable<DashboardWidgetType>> GetWidgetTypesAsync(CancellationToken cancellationToken, bool logDataQuery = false)
    {
        var command = new CommandDefinition(DashboardWidgetTypeQuery.GetAllWidgetTypes, transaction: transaction, cancellationToken: cancellationToken);
        if (logDataQuery) logger.LogInformation("Querying MySQL widget types using {Query}", nameof(DashboardWidgetTypeQuery.GetAllWidgetTypes));
        var rows = await connection.QueryAsync<DashboardWidgetTypeRow>(command);
        return rows.Select(row =>
        {
            row.CompatibleDataTypes = JsonSerializer.Deserialize<string[]>(row.CompatibleDataTypesJson)!;
            row.DefaultConfig = ReadConfig(row.DefaultConfigJson);
            return (DashboardWidgetType)row;
        }).OrderBy(type => type.Code, StringComparer.Ordinal).ToArray();
    }

    public async Task<IEnumerable<DashboardCapability>> GetCapabilitiesAsync(CancellationToken cancellationToken, bool logDataQuery = false)
    {
        var command = new CommandDefinition(DashboardCapabilityQuery.GetOrdered, transaction: transaction, cancellationToken: cancellationToken);
        if (logDataQuery) logger.LogInformation("Querying MySQL current readings from Capabilities.Value and Capabilities.UpdatedAt using {Query}", nameof(DashboardCapabilityQuery.GetOrdered));
        return await connection.QueryAsync<DashboardCapability>(command);
    }

    public Task<DashboardCapability?> GetCapabilityByIdAsync(int id, CancellationToken cancellationToken)
    {
        var command = new CommandDefinition(transaction is null ? DashboardCapabilityQuery.GetById : DashboardCapabilityQuery.GetByIdForUpdate,
            new { id }, transaction: transaction, cancellationToken: cancellationToken);
        return connection.QuerySingleOrDefaultAsync<DashboardCapability>(command);
    }

    private static DashboardExceptionDomain Missing(string code) => new(code, "Recurso não encontrado.");

    private DashboardWidget MapWidget(DashboardWidgetRow row) => MapWidget(row, false);

    private DashboardWidget MapWidget(DashboardWidgetRow row, bool logDataQuery)
    {
        try { row.Config = ReadConfig(row.ConfigJson); }
        catch (Exception exception) when (exception is JsonException or ArgumentException or InvalidOperationException or FormatException or OverflowException)
        {
            row.Config = new DashboardWidgetConfig();
            row.ConfigurationInvalid = true;
            if (logDataQuery)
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
        config.Fields.ToDictionary(field => JsonNamingPolicy.CamelCase.ConvertName(field.ToString()), field => config.GetValue(field)));

    private static DashboardWidgetConfig ReadConfig(string json)
    {
        using var document = JsonDocument.Parse(json);
        var config = new DashboardWidgetConfig();
        foreach (var property in document.RootElement.EnumerateObject())
        {
            if (!Enum.TryParse<DashboardConfigField>(property.Name, ignoreCase: true, out var field) ||
                !string.Equals(property.Name, field.ToString(), StringComparison.OrdinalIgnoreCase) ||
                config.Fields.Contains(field))
                throw new JsonException("Campo de configuração armazenado inválido.");
            object? value = property.Value.ValueKind == JsonValueKind.Null ? null : field switch
            {
                DashboardConfigField.Min or DashboardConfigField.Max or DashboardConfigField.WarningFrom or DashboardConfigField.DangerFrom => property.Value.GetDouble(),
                DashboardConfigField.Decimals => property.Value.GetInt32(),
                DashboardConfigField.ShowLastUpdated or DashboardConfigField.InvertState => property.Value.GetBoolean(),
                _ => property.Value.GetString()
            };
            if (value is double number && !double.IsFinite(number))
                throw new JsonException("Valor numérico armazenado inválido.");
            config.SetValue(field, value);
        }
        return config;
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
