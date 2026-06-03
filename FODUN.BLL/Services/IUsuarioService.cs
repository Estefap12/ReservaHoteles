using FODUN.Entities;

namespace FODUN.BLL.Services
{
    public interface IUsuarioService
    {
        Task<Usuario> LoginAsync(string nroDocumento, string clave);
        Task<bool> RegistrarUsuarioAsync(Usuario usuario);
        Task<bool> ExisteDocumentoAsync(string nroDocumento);
        Task<bool> ExisteEmailAsync(string email);
        Task<Usuario> ObtenerPorDocumentoAsync(string nroDocumento);
        Task<Usuario> ObtenerPorEmailAsync(string email);

        Task<bool> GenerarTokenRecuperacionAsync(string email);
        Task<bool> CambiarClaveConTokenAsync(string token, string nuevaClave);
    }
}