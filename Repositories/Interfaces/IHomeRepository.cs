using VANI.Dto;

namespace VANI.Repositories.Interfaces
{
    public interface IHomeRepository
    {
        DashboardDto GetDashboardData();
    }
}