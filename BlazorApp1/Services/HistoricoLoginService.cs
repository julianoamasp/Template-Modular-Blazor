using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class HistoricoLoginService
    {
        private readonly AppDbContext _context;

        public HistoricoLoginService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<HistoricoLogin>> GetByUsuarioAsync(int idUsuario)
        {
            return await _context.HistoricosLogin
                .Where(h => h.IdUsuario == idUsuario)
                .OrderByDescending(h => h.DataLogin)
                .Take(50)
                .ToListAsync();
        }

        public async Task RegistrarLoginAsync(int idUsuario, string? ip = null, string? userAgent = null)
        {
            var navegador = ParseNavegador(userAgent);
            var dispositivo = ParseDispositivo(userAgent);

            var historico = new HistoricoLogin
            {
                IdUsuario = idUsuario,
                DataLogin = DateTime.UtcNow,
                IP = ip,
                UserAgent = userAgent,
                Navegador = navegador,
                Dispositivo = dispositivo
            };
            _context.HistoricosLogin.Add(historico);
            await _context.SaveChangesAsync();
        }

        private static string? ParseNavegador(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent)) return null;
            if (userAgent.Contains("Edg/", StringComparison.OrdinalIgnoreCase)) return "Edge";
            if (userAgent.Contains("Chrome/", StringComparison.OrdinalIgnoreCase) && !userAgent.Contains("Edg/", StringComparison.OrdinalIgnoreCase)) return "Chrome";
            if (userAgent.Contains("Firefox/", StringComparison.OrdinalIgnoreCase)) return "Firefox";
            if (userAgent.Contains("Safari/", StringComparison.OrdinalIgnoreCase) && !userAgent.Contains("Chrome/", StringComparison.OrdinalIgnoreCase)) return "Safari";
            if (userAgent.Contains("OPR/", StringComparison.OrdinalIgnoreCase) || userAgent.Contains("Opera/", StringComparison.OrdinalIgnoreCase)) return "Opera";
            return "Desconhecido";
        }

        private static string? ParseDispositivo(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent)) return null;
            if (userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase)) return "Android";
            if (userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase)) return "iPhone";
            if (userAgent.Contains("iPad", StringComparison.OrdinalIgnoreCase)) return "iPad";
            if (userAgent.Contains("Windows", StringComparison.OrdinalIgnoreCase)) return "Windows";
            if (userAgent.Contains("Macintosh", StringComparison.OrdinalIgnoreCase)) return "Mac";
            if (userAgent.Contains("Linux", StringComparison.OrdinalIgnoreCase)) return "Linux";
            return "Desconhecido";
        }
    }
}
