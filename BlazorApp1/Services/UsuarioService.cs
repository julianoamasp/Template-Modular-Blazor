using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class UsuarioService
    {
        private readonly AppDbContext _context;

        public UsuarioService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Usuario>> GetAllAsync()
        {
            return await _context.Usuarios
                .Include(u => u.Perfil)
                .ToListAsync();
        }

        public async Task<Usuario?> GetByIdAsync(int id)
        {
            return await _context.Usuarios
                .Include(u => u.Perfil)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> CreateAsync(Usuario usuario)
        {
            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Login == usuario.Login);
            if (existente != null) return false;

            usuario.DataCadastro = DateTime.UtcNow;
            usuario.IdSysStatus = 1;
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(Usuario usuario)
        {
            var existente = await _context.Usuarios.FindAsync(usuario.Id);
            if (existente == null) return false;

            existente.Login = usuario.Login;
            if (!string.IsNullOrWhiteSpace(usuario.Senha))
                existente.Senha = usuario.Senha;
            existente.IdPerfil = usuario.IdPerfil;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleSysStatusAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return false;

            usuario.IdSysStatus = usuario.IdSysStatus == 1 ? 2 : 1;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return false;

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Perfil>> GetPerfisAsync()
        {
            return await _context.Perfis.ToListAsync();
        }

        public async Task<bool> AlterarSenhaAsync(int id, string senhaAtual, string novaSenha)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null || usuario.Senha != senhaAtual) return false;

            usuario.Senha = novaSenha;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateImagemPathAsync(int id, string? imagemPath)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return false;

            usuario.ImagemPath = imagemPath;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
