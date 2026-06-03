using FODUN.DAL.Context;
using FODUN.Entities;
using Microsoft.EntityFrameworkCore;

namespace FODUN.DAL.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly FodunDbContext _context;

        public UsuarioRepository(FodunDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> ObtenerPorDocumentoAsync(string nroDocumento)
        {
            return await _context.Usuarios
                .Where(u => u.NroDocumento == nroDocumento)
                .Select(u => new Usuario
                {
                    UsuarioId = u.UsuarioId,
                    NroDocumento = u.NroDocumento,
                    NombreCompleto = u.NombreCompleto,
                    Clave = u.Clave,
                    Activo = u.Activo
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Usuario> ObtenerPorEmailAsync(string email)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.DireccionEmail == email && u.Activo);
        }

        public async Task<Usuario> ObtenerPorTokenAsync(string token)
        {
            return await _context.Usuarios
                .FirstOrDefaultAsync(u => u.TokenRecuperacion == token && u.Activo);
        }

        public async Task<bool> ExisteDocumentoAsync(string nroDocumento)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.NroDocumento == nroDocumento);
        }

        public async Task<bool> ExisteEmailAsync(string email)
        {
            return await _context.Usuarios
                .AnyAsync(u => u.DireccionEmail == email);
        }

        public async Task<bool> RegistrarUsuarioAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ActualizarTokenAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ActualizarClaveAsync(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}