using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class PerfilService
    {
        private readonly AppDbContext _context;

        public PerfilService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Perfil>> GetAllAsync()
        {
            return await _context.Perfis
                .Include(p => p.PaginaPadrao)
                .Include(p => p.AcoesPermitidas)
                .ThenInclude(r => r.Acao)
                .ThenInclude(a => a!.Pagina)
                .ToListAsync();
        }

        public async Task<Perfil?> GetByIdAsync(int id)
        {
            return await _context.Perfis
                .Include(p => p.PaginaPadrao)
                .Include(p => p.AcoesPermitidas)
                .ThenInclude(r => r.Acao)
                .ThenInclude(a => a!.Pagina)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> CreateAsync(string nome, int? idPaginaPadrao, List<int> idAcoes)
        {
            var existente = await _context.Perfis.FirstOrDefaultAsync(p => p.Nome == nome);
            if (existente != null) return false;

            var perfil = new Perfil { Nome = nome, IdPaginaPadrao = idPaginaPadrao, DataCadastro = DateTime.UtcNow, IdSysStatus = 1 };
            _context.Perfis.Add(perfil);
            await _context.SaveChangesAsync();

            foreach (var idAcao in idAcoes)
            {
                _context.RelacionamentosAcaoPerfil.Add(new RelacionamentoAcaoPerfil
                {
                    IdPerfil = perfil.Id,
                    IdAcao = idAcao
                });
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAsync(int id, string nome, int? idPaginaPadrao, List<int> idAcoes)
        {
            var perfil = await _context.Perfis.FindAsync(id);
            if (perfil == null) return false;

            perfil.Nome = nome;
            perfil.IdPaginaPadrao = idPaginaPadrao;

            var existentes = await _context.RelacionamentosAcaoPerfil
                .Where(r => r.IdPerfil == id)
                .ToListAsync();
            _context.RelacionamentosAcaoPerfil.RemoveRange(existentes);

            foreach (var idAcao in idAcoes)
            {
                _context.RelacionamentosAcaoPerfil.Add(new RelacionamentoAcaoPerfil
                {
                    IdPerfil = id,
                    IdAcao = idAcao
                });
            }
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleSysStatusAsync(int id)
        {
            var perfil = await _context.Perfis.FindAsync(id);
            if (perfil == null) return false;

            perfil.IdSysStatus = perfil.IdSysStatus == 1 ? 2 : 1;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var perfil = await _context.Perfis
                .Include(p => p.Usuarios)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (perfil == null) return false;
            if (perfil.Usuarios.Count > 0) return false;

            var rels = await _context.RelacionamentosAcaoPerfil
                .Where(r => r.IdPerfil == id)
                .ToListAsync();
            _context.RelacionamentosAcaoPerfil.RemoveRange(rels);
            _context.Perfis.Remove(perfil);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<AcaoPagina>> GetTodasAcoesAsync()
        {
            return await _context.AcoesPagina
                .Include(a => a.Pagina)
                .Include(a => a.AuxAcao)
                .OrderBy(a => a.Pagina!.Titulo)
                .ThenBy(a => a.AuxAcao!.Nome)
                .ToListAsync();
        }
    }
}
