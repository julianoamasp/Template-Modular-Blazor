using BlazorApp1.Data;
using BlazorApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorApp1.Services
{
    public class ConfiguracaoService
    {
        private readonly AppDbContext _db;

        public ConfiguracaoService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Configuracao?> BuscarPorUsuarioENome(int idUsuario, string nome)
        {
            return await _db.Configuracoes
                .FirstOrDefaultAsync(c => c.IdUsuario == idUsuario && c.Nome == nome);
        }

        public async Task<List<Configuracao>> BuscarPorUsuario(int idUsuario)
        {
            return await _db.Configuracoes
                .Where(c => c.IdUsuario == idUsuario)
                .ToListAsync();
        }

        public async Task<Configuracao> Salvar(Configuracao configuracao)
        {
            var existente = await _db.Configuracoes
                .FirstOrDefaultAsync(c => c.IdUsuario == configuracao.IdUsuario && c.Nome == configuracao.Nome);

            if (existente != null)
            {
                existente.Valor = configuracao.Valor;
                _db.Configuracoes.Update(existente);
            }
            else
            {
                _db.Configuracoes.Add(configuracao);
            }

            await _db.SaveChangesAsync();
            return configuracao;
        }

        public async Task<int> GetQuantidadeMesmaJanelaSimultanea(int idUsuario)
        {
            var config = await BuscarPorUsuarioENome(idUsuario, "QuantidadeMesmaJanelaSimultanea");
            if (config != null && int.TryParse(config.Valor, out int valor))
            {
                return valor;
            }
            return 5;
        }

        public async Task<int> GetQuantidadeJanela(int idUsuario)
        {
            var config = await BuscarPorUsuarioENome(idUsuario, "QuantidadeJanela");
            if (config != null && int.TryParse(config.Valor, out int valor))
            {
                return valor;
            }
            return 1;
        }

        public async Task<bool> GetMostrarBarraJanelas(int idUsuario)
        {
            var config = await BuscarPorUsuarioENome(idUsuario, "MostrarBarraJanelas");
            return config?.Valor == "true";
        }

        public async Task<bool> GetAbrirNovaJanelaMaximizada(int idUsuario)
        {
            var config = await BuscarPorUsuarioENome(idUsuario, "AbrirNovaJanelaMaximizada");
            return config?.Valor == "true";
        }

        public async Task<string> GetTema(int idUsuario)
        {
            var config = await BuscarPorUsuarioENome(idUsuario, "Tema");
            return config?.Valor ?? "default-dark";
        }
    }
}