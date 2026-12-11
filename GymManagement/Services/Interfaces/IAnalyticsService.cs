using GymManagement.ViewModels.Analytics;

namespace GymManagement.Services.Interfaces;

public interface IAnalyticsService
{
     Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default);
}
