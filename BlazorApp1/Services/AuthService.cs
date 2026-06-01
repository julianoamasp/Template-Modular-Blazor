using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly ChatStateService _chatState;
        private readonly HistoricoLoginService _historicoLoginService;

        public AuthService(AppDbContext context, ChatStateService chatState, HistoricoLoginService historicoLoginService)
        {
            _context = context;
            _chatState = chatState;
            _historicoLoginService = historicoLoginService;
        }

        public async Task<Usuario?> ValidarLoginAsync(string login, string senha, string? userAgent = null, string? ip = null)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Perfil!)
                    .ThenInclude(p => p.PaginaPadrao)
                .FirstOrDefaultAsync(u => u.Login == login && u.Senha == senha);

            if (usuario?.Perfil != null)
            {
                var acoes = await _context.RelacionamentosAcaoPerfil
                    .Include(r => r.Acao!.Pagina!.Acoes)
                    .ThenInclude(a => a.AuxAcao)
                    .Include(r => r.Acao!.AuxAcao)
                    .Where(r => r.IdPerfil == usuario.Perfil.Id)
                    .ToListAsync();
                
                usuario.Perfil.AcoesPermitidas = acoes;
            }

            await CriarConfiguracoesPadraoSeNaoExistir(usuario?.Id ?? 0);

            if (usuario != null)
            {
                _chatState.EntrarOnline(usuario.Id);
                await _historicoLoginService.RegistrarLoginAsync(usuario.Id, ip, userAgent);
            }

            return usuario;
        }

        public async Task<Usuario?> RestaurarSessaoAsync(int idUsuario, string? userAgent = null, string? ip = null)
        {
            var usuario = await _context.Usuarios
                .Include(u => u.Perfil!)
                    .ThenInclude(p => p.PaginaPadrao)
                .FirstOrDefaultAsync(u => u.Id == idUsuario);

            if (usuario?.Perfil != null)
            {
                var acoes = await _context.RelacionamentosAcaoPerfil
                    .Include(r => r.Acao!.Pagina!.Acoes)
                    .ThenInclude(a => a.AuxAcao)
                    .Include(r => r.Acao!.AuxAcao)
                    .Where(r => r.IdPerfil == usuario.Perfil.Id)
                    .ToListAsync();

                usuario.Perfil.AcoesPermitidas = acoes;
            }

            if (usuario != null)
            {
                _chatState.EntrarOnline(usuario.Id);
                await _historicoLoginService.RegistrarLoginAsync(usuario.Id, ip, userAgent);
            }

            return usuario;
        }

        public async Task<Usuario?> CriarUsuarioAsync(string login, string senha)
        {
            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Login == login);
            if (existente != null)
                return null;

            var usuario = new Usuario { Login = login, Senha = senha, DataCadastro = DateTime.UtcNow, IdSysStatus = 1 };
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            await CriarConfiguracoesPadraoSeNaoExistir(usuario.Id);

            return usuario;
        }

        private async Task CriarConfiguracoesPadraoSeNaoExistir(int idUsuario)
        {
            if (idUsuario == 0) return;

            var config1 = await _context.Configuracoes.FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.Nome == "QuantidadeMesmaJanelaSimultanea");
            if (config1 == null)
            {
                _context.Configuracoes.Add(new Configuracao { IdUsuario = idUsuario, Nome = "QuantidadeMesmaJanelaSimultanea", Valor = "5" });
            }

            var config2 = await _context.Configuracoes.FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.Nome == "QuantidadeJanela");
            if (config2 == null)
            {
                _context.Configuracoes.Add(new Configuracao { IdUsuario = idUsuario, Nome = "QuantidadeJanela", Valor = "1" });
            }

            var config3 = await _context.Configuracoes.FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.Nome == "MostrarBarraJanelas");
            if (config3 == null)
            {
                _context.Configuracoes.Add(new Configuracao { IdUsuario = idUsuario, Nome = "MostrarBarraJanelas", Valor = "false" });
            }

            await _context.SaveChangesAsync();
        }
    }
}