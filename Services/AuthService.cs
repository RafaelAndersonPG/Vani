using VANI.Dto;
using VANI.Models;
using VANI.Repositories.Interfaces;
using VANI.Services.Interfaces;

namespace VANI.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUsuarioRepository usuarioRepository, ILogger<AuthService> logger)
        {
            _usuarioRepository = usuarioRepository;
            _logger = logger;
        }

        public Usuario? ValidateUser(LoginDto dto)
        {
            var user = _usuarioRepository.GetByEmail(dto.Email);

            if (user == null)
            {
                _logger.LogWarning(
                    "Login fallido: no se encontró el usuario por email.");
                return null;
            }

            _logger.LogInformation(
                "Usuario encontrado. Id: {IdUsuario}, Activo: {Activo}, Hash presente: {HashPresente}",
                user.IdUsuario,
                user.Activo,
                !string.IsNullOrWhiteSpace(user.PasswordHash));

            bool passwordCorrect;

            try
            {
                passwordCorrect = BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verificando el hash de contraseña.");
                return null;
            }

            if (!passwordCorrect)
            {
                _logger.LogWarning(
                    "Login fallido: la verificación de contraseña no coincidió.");
                return null;
            }

            return user;
        }
    }
}
