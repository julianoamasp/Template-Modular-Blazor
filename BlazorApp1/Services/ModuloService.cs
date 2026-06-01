using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services;

public class ModuloService
{
    private readonly AppDbContext _context;

    public ModuloService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Modulo>> GetAllAsync()
    {
        return await _context.Modulos.OrderBy(m => m.Nome).ToListAsync();
    }

    public async Task<List<Modulo>> GetAtivosAsync()
    {
        return await _context.Modulos.Where(m => m.Ativo).OrderBy(m => m.Nome).ToListAsync();
    }

    public async Task<Modulo?> GetByIdAsync(int id)
    {
        return await _context.Modulos.FindAsync(id);
    }

    public async Task<bool> ToggleAtivoAsync(int id)
    {
        var modulo = await _context.Modulos.FindAsync(id);
        if (modulo == null) return false;
        modulo.Ativo = !modulo.Ativo;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task RegistrarModuloAsync(string nome, string versao, string assemblyPath, string jsonConfig)
    {
        var existing = await _context.Modulos.FirstOrDefaultAsync(m => m.Nome == nome);
        if (existing != null)
        {
            existing.Versao = versao;
            existing.AssemblyPath = assemblyPath;
            existing.JsonConfig = jsonConfig;
        }
        else
        {
            _context.Modulos.Add(new Modulo
            {
                Nome = nome,
                Versao = versao,
                AssemblyPath = assemblyPath,
                JsonConfig = jsonConfig,
                DataCadastro = DateTime.UtcNow
            });
        }
        await _context.SaveChangesAsync();
    }
}
