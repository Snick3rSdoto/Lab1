using LibraryManagementSystem.ViewModels;

namespace LibraryManagementSystem.Services;

public interface IDashboardService
{
    Task<DashboardViewModel> GetDashboardDataAsync();
}
