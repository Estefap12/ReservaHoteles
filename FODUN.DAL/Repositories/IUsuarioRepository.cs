using FODUN.Entities;

namespace FODUN.DAL.Repositories
{
    public interface IUsuarioRepository
    {
        Task<Usuario> ObtenerPorDocumentoAsync(string nroDocumento);
        Task<Usuario> ObtenerPorEmailAsync(string email);
        Task<Usuario> ObtenerPorTokenAsync(string token);
        Task<bool> ExisteDocumentoAsync(string nroDocumento);
        Task<bool> ExisteEmailAsync(string email);
        Task<bool> RegistrarUsuarioAsync(Usuario usuario);
        Task<bool> ActualizarTokenAsync(Usuario usuario);
        Task<bool> ActualizarClaveAsync(Usuario usuario);
    }
}