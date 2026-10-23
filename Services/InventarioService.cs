using VANI.Dto;
using VANI.Repositories.Interfaces;
using VANI.Services.Interfaces;

namespace VANI.Services
{
    public class InventarioService : IInventarioService
    {
        private readonly IInventarioRepository _repository;

        public InventarioService(IInventarioRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<StockControlDto> GetControlStock()
        {
            return _repository.GetControlStock();
        }
    }
}