using VANI.Dto;
using VANI.Repositories.Interfaces;
using VANI.Services.Interfaces;

namespace VANI.Services
{
    public class HomeService : IHomeService
    {
        private readonly IHomeRepository _repository;
        
        public HomeService(IHomeRepository repository)
        {
            _repository = repository;
        }

        public DashboardDto GetDashboardData()
        {
            return _repository.GetDashboardData();
        }
    }
}
