using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class PaginaService
    {
        private readonly AppDbContext _context;

        public PaginaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Pagina>> GetTodasPaginasAsync()
        {
            return await _context.Paginas
                .Include(p => p.Acoes)
                .ThenInclude(a => a.AuxAcao)
                .Include(p => p.PaginaPai)
                .ToListAsync();
        }

        public async Task<List<Pagina>> GetPaginasComPermissaoAsync(int idPerfil)
        {
            var acoesPermitidas = await _context.RelacionamentosAcaoPerfil
                .Where(r => r.IdPerfil == idPerfil)
                .Select(r => r.IdAcao)
                .ToListAsync();

            var paginas = await _context.Paginas
                .Include(p => p.Acoes.Where(a => acoesPermitidas.Contains(a.Id)))
                .ThenInclude(a => a.AuxAcao)
                .ToListAsync();

            return paginas;
        }

        public async Task<List<string>> GetAcoesPermitidasAsync(int idPerfil, string nomePagina)
        {
            var pagina = await _context.Paginas
                .Include(p => p.Acoes)
                .ThenInclude(a => a.AuxAcao)
                .FirstOrDefaultAsync(p => p.Nome == nomePagina);

            if (pagina == null) return new List<string>();

            var acoesIds = await _context.RelacionamentosAcaoPerfil
                .Where(r => r.IdPerfil == idPerfil)
                .Select(r => r.IdAcao)
                .ToListAsync();

            return pagina.Acoes
                .Where(a => acoesIds.Contains(a.Id))
                .Select(a => a.AuxAcao!.Nome)
                .ToList();
        }

        public async Task<bool> TemPermissaoAsync(int idPerfil, string nomePagina, string nomeAcao)
        {
            var pagina = await _context.Paginas
                .Include(p => p.Acoes)
                .ThenInclude(a => a.AuxAcao)
                .FirstOrDefaultAsync(p => p.Nome == nomePagina);

            if (pagina == null) return false;

            var acao = pagina.Acoes.FirstOrDefault(a => a.AuxAcao!.Nome == nomeAcao);
            if (acao == null) return false;

            return await _context.RelacionamentosAcaoPerfil
                .AnyAsync(r => r.IdPerfil == idPerfil && r.IdAcao == acao.Id);
        }

        public async Task<Perfil?> GetPerfilAsync(int idPerfil)
        {
            return await _context.Perfis
                .Include(p => p.AcoesPermitidas)
                .ThenInclude(r => r.Acao)
                .FirstOrDefaultAsync(p => p.Id == idPerfil);
        }

        public async Task<List<AuxAcoesPagina>> GetTodasAuxAcoesAsync()
        {
            return await _context.AuxAcoesPagina.OrderBy(a => a.Id).ToListAsync();
        }

        public async Task<bool> CreatePaginaAsync(string nome, string titulo, int? idPaginaPai, string? componente = null)
        {
            var existente = await _context.Paginas.FirstOrDefaultAsync(p => p.Nome == nome);
            if (existente != null) return false;

            var pagina = new Pagina
            {
                Nome = nome,
                Titulo = titulo,
                IdPaginaPai = idPaginaPai,
                Componente = componente,
                DataCadastro = DateTime.UtcNow,
                IdSysStatus = 1
            };
            _context.Paginas.Add(pagina);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdatePaginaAsync(int id, string nome, string titulo, int? idPaginaPai, string? componente = null)
        {
            var pagina = await _context.Paginas.FindAsync(id);
            if (pagina == null) return false;

            pagina.Nome = nome;
            pagina.Titulo = titulo;
            pagina.IdPaginaPai = idPaginaPai;
            pagina.Componente = componente;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePaginaAsync(int id)
        {
            var pagina = await _context.Paginas
                .Include(p => p.SubPaginas)
                .Include(p => p.Acoes)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (pagina == null) return false;
            if (pagina.SubPaginas.Count > 0) return false;

            var acoesIds = pagina.Acoes.Select(a => a.Id).ToList();
            var rels = await _context.RelacionamentosAcaoPerfil
                .Where(r => acoesIds.Contains(r.IdAcao))
                .ToListAsync();
            _context.RelacionamentosAcaoPerfil.RemoveRange(rels);
            _context.AcoesPagina.RemoveRange(pagina.Acoes);
            _context.Paginas.Remove(pagina);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CreateAcaoAsync(int idPagina, int idAuxAcao)
        {
            var existente = await _context.AcoesPagina
                .FirstOrDefaultAsync(a => a.IdPagina == idPagina && a.IdAuxAcao == idAuxAcao);
            if (existente != null) return false;

            var acao = new AcaoPagina { IdPagina = idPagina, IdAuxAcao = idAuxAcao };
            _context.AcoesPagina.Add(acao);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAcaoAsync(int id, int idAuxAcao)
        {
            var acao = await _context.AcoesPagina.FindAsync(id);
            if (acao == null) return false;

            acao.IdAuxAcao = idAuxAcao;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CreateAuxAcaoAsync(string nome, string descricao)
        {
            var existente = await _context.AuxAcoesPagina.FirstOrDefaultAsync(a => a.Nome == nome);
            if (existente != null) return false;

            var aux = new AuxAcoesPagina { Nome = nome, Descricao = descricao, DataCadastro = DateTime.UtcNow, IdSysStatus = 1 };
            _context.AuxAcoesPagina.Add(aux);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateAuxAcaoAsync(int id, string nome, string descricao)
        {
            var aux = await _context.AuxAcoesPagina.FindAsync(id);
            if (aux == null) return false;

            aux.Nome = nome;
            aux.Descricao = descricao;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAuxAcaoAsync(int id)
        {
            var aux = await _context.AuxAcoesPagina
                .Include(a => a.AcoesPagina)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (aux == null) return false;
            if (aux.AcoesPagina.Count > 0) return false;

            _context.AuxAcoesPagina.Remove(aux);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAcaoAsync(int id)
        {
            var acao = await _context.AcoesPagina
                .Include(a => a.Relacionamentos)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (acao == null) return false;

            _context.RelacionamentosAcaoPerfil.RemoveRange(acao.Relacionamentos);
            _context.AcoesPagina.Remove(acao);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleSysStatusAuxAcaoAsync(int id)
        {
            var aux = await _context.AuxAcoesPagina.FindAsync(id);
            if (aux == null) return false;

            aux.IdSysStatus = aux.IdSysStatus == 1 ? 2 : 1;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ToggleSysStatusPaginaAsync(int id)
        {
            var pagina = await _context.Paginas.FindAsync(id);
            if (pagina == null) return false;

            pagina.IdSysStatus = pagina.IdSysStatus == 1 ? 2 : 1;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
