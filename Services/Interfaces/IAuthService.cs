using VANI.Dto;
using VANI.Models;

namespace VANI.Services.Interfaces
{
    public interface IAuthService
    {
        Usuario ValidateUser(LoginDto dto);
    }
}
