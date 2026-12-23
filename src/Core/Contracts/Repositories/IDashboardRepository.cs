using Core.Contracts.Services;
using Core.Entities;

namespace Core.Contracts.Repositories;

public interface IDashboardRepository : IRepository
{
    Task<IEnumerable<Dashboard>> GetAllAsync(CancellationToken cancellationToken);
    Task<Dashboard?> GetByIdAsync(long id, CancellationToken cancellationToken);
    Task AddAsync(Dashboard dashboard, CancellationToken cancellationToken);
    Task<TResult> UpdateAsync<TResult>(long id, DashboardRequest request,
        Func<Dashboard, IReadOnlyDictionary<int, DashboardCapability>, TResult> prepareResponse, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);
    Task<TResult> AddWidgetAsync<TResult>(long dashboardId, DashboardWidgetRequest request,
        Func<DashboardWidget, DashboardCapability, TResult> prepareResponse, CancellationToken cancellationToken);
    Task<TResult> UpdateWidgetAsync<TResult>(long dashboardId, long widgetId, DashboardWidgetRequest request,
        Func<DashboardWidget, DashboardCapability, TResult> prepareResponse, CancellationToken cancellationToken);
    Task<bool> DeleteWidgetAsync(long dashboardId, long widgetId, CancellationToken cancellationToken);
    Task<TResult> UpdateWidgetOrderAsync<TResult>(long dashboardId, IReadOnlyList<long> widgetIds,
        Func<IReadOnlyList<long>, TResult> prepareResponse, CancellationToken cancellationToken);
    Task<IEnumerable<DashboardWidgetType>> GetWidgetTypesAsync(CancellationToken cancellationToken);
    Task<IEnumerable<DashboardCapability>> GetCapabilitiesAsync(CancellationToken cancellationToken);
    Task<DashboardCapability?> GetCapabilityByIdAsync(int id, CancellationToken cancellationToken);
}
