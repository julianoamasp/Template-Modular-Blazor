using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class InformacaoSistemaService
    {
        private readonly AppDbContext _context;

        public InformacaoSistemaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<InformacaoSistema?> GetAsync()
        {
            return await _context.InformacoesSistema.FirstOrDefaultAsync();
        }

        public async Task<bool> UpdateTituloAsync(string titulo)
        {
            var info = await _context.InformacoesSistema.FirstOrDefaultAsync();
            if (info == null) return false;

            info.Titulo = titulo;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateLogoPathAsync(string logoPath)
        {
            var info = await _context.InformacoesSistema.FirstOrDefaultAsync();
            if (info == null) return false;

            info.LogoPath = logoPath;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateFaviconPathAsync(string faviconPath)
        {
            var info = await _context.InformacoesSistema.FirstOrDefaultAsync();
            if (info == null) return false;

            info.FaviconPath = faviconPath;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<InformacaoSistema> GetOrCreateAsync()
        {
            var info = await _context.InformacoesSistema.FirstOrDefaultAsync();
            if (info != null) return info;

            info = new InformacaoSistema { Titulo = "Sistema", LogoPath = null };
            _context.InformacoesSistema.Add(info);
            await _context.SaveChangesAsync();
            return info;
        }
    }
}
