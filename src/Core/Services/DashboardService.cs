using Core.Contracts.Repositories;
using Core.Contracts.Services;
using Core.Entities;
using Core.Exceptions;
using Microsoft.Extensions.Logging;

namespace Core.Services;

internal class DashboardService(ILogger<DashboardService> logger, IDashboardRepository repository) : IDashboardService
{
    public Task<IEnumerable<Dashboard>> GetAllAsync(CancellationToken cancellationToken) => repository.GetAllAsync(cancellationToken);
    public async Task<Dashboard> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        ValidateId(id, "dashboardId");
        return await repository.GetByIdAsync(id, cancellationToken) ?? throw Missing("DASHBOARD_NOT_FOUND");
    }
    public async Task<Dashboard> AddAsync(DashboardRequest request, CancellationToken cancellationToken)
    {
        Dashboard dashboard = new();
        dashboard.Update(request, create: true);
        await repository.AddAsync(dashboard, cancellationToken);
        logger.LogInformation("Dashboard {DashboardId} criado", dashboard.Id);
        return dashboard;
    }
    public async Task<TResult> UpdateAsync<TResult>(long id, DashboardRequest request,
        Func<Dashboard, IReadOnlyDictionary<int, DashboardCapability>, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        ValidateId(id, "dashboardId");
        var response = await repository.UpdateAsync(id, request, prepareResponse, cancellationToken);
        logger.LogInformation("Dashboard {DashboardId} atualizado", id);
        return response;
    }
    public async Task DeleteAsync(long id, CancellationToken cancellationToken)
    {
        ValidateId(id, "dashboardId");
        if (!await repository.DeleteAsync(id, cancellationToken)) throw Missing("DASHBOARD_NOT_FOUND");
        logger.LogInformation("Dashboard {DashboardId} excluído", id);
    }
    public Task<TResult> AddWidgetAsync<TResult>(long dashboardId, DashboardWidgetRequest request,
        Func<DashboardWidget, DashboardCapability, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        ValidateId(dashboardId, nameof(dashboardId));
        return repository.AddWidgetAsync(dashboardId, request, prepareResponse, cancellationToken);
    }
    public Task<TResult> UpdateWidgetAsync<TResult>(long dashboardId, long widgetId, DashboardWidgetRequest request,
        Func<DashboardWidget, DashboardCapability, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        ValidateId(dashboardId, nameof(dashboardId));
        ValidateId(widgetId, nameof(widgetId));
        return repository.UpdateWidgetAsync(dashboardId, widgetId, request, prepareResponse, cancellationToken);
    }
    public async Task DeleteWidgetAsync(long dashboardId, long widgetId, CancellationToken cancellationToken)
    {
        ValidateId(dashboardId, nameof(dashboardId));
        ValidateId(widgetId, nameof(widgetId));
        if (!await repository.DeleteWidgetAsync(dashboardId, widgetId, cancellationToken)) throw Missing("WIDGET_NOT_FOUND");
    }
    public Task<TResult> UpdateWidgetOrderAsync<TResult>(long dashboardId, IReadOnlyList<long> widgetIds,
        Func<IReadOnlyList<long>, TResult> prepareResponse, CancellationToken cancellationToken)
    {
        ValidateId(dashboardId, nameof(dashboardId));
        var seen = new HashSet<long>();
        foreach (var id in widgetIds)
        {
            if (id <= 0 || !seen.Add(id))
                throw new DashboardExceptionDomain("INVALID_REQUEST", "widgetIds deve conter identificadores positivos e únicos.", nameof(widgetIds));
        }
        return repository.UpdateWidgetOrderAsync(dashboardId, widgetIds, prepareResponse, cancellationToken);
    }

    public Task<IEnumerable<DashboardWidgetType>> GetWidgetTypesAsync(CancellationToken cancellationToken) => repository.GetWidgetTypesAsync(cancellationToken);
    public Task<IEnumerable<DashboardCapability>> GetCapabilitiesAsync(CancellationToken cancellationToken) => repository.GetCapabilitiesAsync(cancellationToken);
    public async Task<DashboardCapability> GetCapabilityByIdAsync(int id, CancellationToken cancellationToken)
    {
        ValidateId(id, "capabilityId");
        return await repository.GetCapabilityByIdAsync(id, cancellationToken) ?? throw Missing("CAPABILITY_NOT_FOUND");
    }
    private static void ValidateId(long id, string field)
    {
        if (id <= 0) throw new DashboardExceptionDomain("INVALID_REQUEST", "O id deve ser positivo.", field);
    }
    private static DashboardExceptionDomain Missing(string code) => new(code, "Recurso não encontrado.");
}
