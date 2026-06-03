using FODUN.DAL.Repositories;
using FODUN.Entities;

namespace FODUN.BLL.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<Usuario> LoginAsync(string nroDocumento, string clave)
        {
            if (string.IsNullOrEmpty(nroDocumento) || string.IsNullOrEmpty(clave))
                throw new ArgumentException("Documento y clave son requeridos.");

            var usuario = await _repository.ObtenerPorDocumentoAsync(nroDocumento);

            if (usuario == null)
                throw new Exception("Usuario no encontrado con documento: " + nroDocumento);

            if (string.IsNullOrEmpty(usuario.Clave))
                throw new Exception("La clave del usuario está vacía en BD.");

            bool claveValida = BCrypt.Net.BCrypt.Verify(clave, usuario.Clave);

            if (!claveValida)
                throw new Exception("Clave incorrecta.");

            return usuario;
        }

        public async Task<bool> RegistrarUsuarioAsync(Usuario usuario)
        {
            if (await _repository.ExisteDocumentoAsync(usuario.NroDocumento))
                throw new Exception("Ya existe un usuario con ese número de documento.");
            if (await _repository.ExisteEmailAsync(usuario.DireccionEmail))
                throw new Exception("Ya existe un usuario con ese correo electrónico.");

            usuario.Clave = BCrypt.Net.BCrypt.HashPassword(usuario.Clave);
            usuario.RespuestaSecreta = BCrypt.Net.BCrypt.HashPassword(usuario.RespuestaSecreta);
            usuario.FechaRegistro = DateTime.Now;
            usuario.Activo = true;

            return await _repository.RegistrarUsuarioAsync(usuario);
        }

        public async Task<bool> ExisteDocumentoAsync(string nroDocumento)
        {
            return await _repository.ExisteDocumentoAsync(nroDocumento);
        }

        public async Task<bool> ExisteEmailAsync(string email)
        {
            return await _repository.ExisteEmailAsync(email);
        }

        public async Task<Usuario> ObtenerPorDocumentoAsync(string nroDocumento)
        {
            return await _repository.ObtenerPorDocumentoAsync(nroDocumento);
        }
        public async Task<Usuario> ObtenerPorEmailAsync(string email)
        {
            return await _repository.ObtenerPorEmailAsync(email);
        }

        public async Task<bool> GenerarTokenRecuperacionAsync(string email)
        {
            var usuario = await _repository.ObtenerPorEmailAsync(email);
            if (usuario == null) return false;

            usuario.TokenRecuperacion = Guid.NewGuid().ToString();
            usuario.TokenExpiracion = DateTime.Now.AddHours(2);

            return await _repository.ActualizarTokenAsync(usuario);
        }

        public async Task<bool> CambiarClaveConTokenAsync(string token, string nuevaClave)
        {
            var usuario = await _repository.ObtenerPorTokenAsync(token);
            if (usuario == null) return false;
            if (usuario.TokenExpiracion < DateTime.Now) return false;

            usuario.Clave = BCrypt.Net.BCrypt.HashPassword(nuevaClave);
            usuario.TokenRecuperacion = null;
            usuario.TokenExpiracion = null;

            return await _repository.ActualizarClaveAsync(usuario);
        }
    }
}
