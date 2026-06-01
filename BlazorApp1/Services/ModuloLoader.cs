using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using BlazorApp1.Modulos.Contracts;

namespace BlazorApp1.Services;

public class ModuleJsonMenu
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("titulo")] public string Titulo { get; set; } = string.Empty;
    [JsonPropertyName("idPai")] public string? IdPai { get; set; }
    [JsonPropertyName("componente")] public string? Componente { get; set; }
    [JsonPropertyName("icone")] public string? Icone { get; set; }
    [JsonPropertyName("children")] public List<ModuleJsonMenu>? Children { get; set; }
}

public class ModuleJsonConfig
{
    [JsonPropertyName("id")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("nome")] public string Nome { get; set; } = string.Empty;
    [JsonPropertyName("versao")] public string Versao { get; set; } = string.Empty;
    [JsonPropertyName("assembly")] public string Assembly { get; set; } = string.Empty;
    [JsonPropertyName("menus")] public List<ModuleJsonMenu> Menus { get; set; } = new();
}

public class ModuleLoadInfo
{
    public string Id { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Versao { get; set; } = string.Empty;
    public string AssemblyPath { get; set; } = string.Empty;
    public string JsonConfig { get; set; } = string.Empty;
    public Assembly Assembly { get; set; } = null!;
    public IModulo? ModuleInstance { get; set; }
    public List<MenuItemModulo> Menus { get; set; } = new();
}

public class ModuloLoader
{
    private readonly Dictionary<string, ModuleLoadInfo> _loadedModules = new();
    private readonly IServiceProvider _serviceProvider;

    public ModuloLoader(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public IReadOnlyDictionary<string, ModuleLoadInfo> LoadedModules => _loadedModules;

    public void CarregarModulos(string modulosBasePath)
    {
        if (!Directory.Exists(modulosBasePath)) return;

        foreach (var dir in Directory.GetDirectories(modulosBasePath))
        {
            var configPath = Path.Combine(dir, "module.json");
            if (!File.Exists(configPath)) continue;

            try
            {
                var jsonText = File.ReadAllText(configPath);
                var config = JsonSerializer.Deserialize<ModuleJsonConfig>(jsonText);
                if (config == null || string.IsNullOrEmpty(config.Id)) continue;

                var dllPath = Path.Combine(dir, config.Assembly);
                if (!File.Exists(dllPath)) continue;

                var assembly = Assembly.LoadFrom(dllPath);
                if (assembly == null) continue;

                IModulo? moduleInstance = null;
                var moduleType = assembly.GetTypes().FirstOrDefault(t => typeof(IModulo).IsAssignableFrom(t) && !t.IsAbstract);
                if (moduleType != null)
                {
                    moduleInstance = Activator.CreateInstance(moduleType) as IModulo;
                }

                var menuItems = new List<MenuItemModulo>();
                foreach (var menuDef in config.Menus)
                {
                    ProcessarMenuDef(menuDef, null, menuItems);
                }

                var loadInfo = new ModuleLoadInfo
                {
                    Id = config.Id,
                    Nome = config.Nome,
                    Versao = config.Versao,
                    AssemblyPath = dllPath,
                    JsonConfig = jsonText,
                    Assembly = assembly,
                    ModuleInstance = moduleInstance,
                    Menus = menuItems
                };

                _loadedModules[config.Id] = loadInfo;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ModuloLoader] Erro ao carregar módulo em {dir}: {ex.Message}");
            }
        }
    }

    public async Task InicializarModulosAsync()
    {
        foreach (var info in _loadedModules.Values)
        {
            if (info.ModuleInstance != null)
            {
                try
                {
                    await info.ModuleInstance.InicializarAsync(_serviceProvider);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[ModuloLoader] Erro ao inicializar módulo {info.Id}: {ex.Message}");
                }
            }
        }
    }

    public async Task<List<MenuItemModulo>> ObterMenusAsync(HashSet<string>? modulosAtivos = null)
    {
        var result = new List<MenuItemModulo>();
        foreach (var info in _loadedModules.Values)
        {
            if (modulosAtivos != null && !modulosAtivos.Contains(info.Id)) continue;

            if (info.ModuleInstance != null)
            {
                try
                {
                    var runtimeMenus = await info.ModuleInstance.ObterMenusAsync();
                    result.AddRange(runtimeMenus);
                    continue;
                }
                catch { }
            }

            result.AddRange(info.Menus);
        }

        return ConstruirArvore(result);
    }

    public Type? ResolverComponente(string nomeTipo)
    {
        foreach (var info in _loadedModules.Values)
        {
            if (info.ModuleInstance != null)
            {
                try
                {
                    var t = info.ModuleInstance.ResolverComponente(nomeTipo);
                    if (t != null) return t;
                }
                catch { }
            }

            var type = info.Assembly.GetType(nomeTipo);
            if (type != null) return type;
        }
        return null;
    }

    public Type? ResolverComponentePorAssembly(string assemblyName, string nomeTipo)
    {
        var info = _loadedModules.Values.FirstOrDefault(m =>
            Path.GetFileNameWithoutExtension(m.AssemblyPath) == assemblyName ||
            m.Id == assemblyName);

        if (info == null) return null;

        if (info.ModuleInstance != null)
        {
            try
            {
                var t = info.ModuleInstance.ResolverComponente(nomeTipo);
                if (t != null) return t;
            }
            catch { }
        }

        return info.Assembly.GetType(nomeTipo);
    }

    private static void ProcessarMenuDef(ModuleJsonMenu menuDef, string? parentId, List<MenuItemModulo> result)
    {
        var item = new MenuItemModulo
        {
            Id = menuDef.Id,
            Titulo = menuDef.Titulo,
            Icone = menuDef.Icone,
            IdPai = parentId ?? menuDef.IdPai,
            Componente = menuDef.Componente
        };
        result.Add(item);

        if (menuDef.Children != null)
        {
            foreach (var child in menuDef.Children)
            {
                ProcessarMenuDef(child, menuDef.Id, result);
            }
        }
    }

    private static List<MenuItemModulo> ConstruirArvore(List<MenuItemModulo> flatItems)
    {
        var roots = flatItems.Where(i => string.IsNullOrEmpty(i.IdPai)).ToList();
        foreach (var root in roots)
        {
            root.Children = ConstruirSubArvore(root.Id, flatItems);
        }
        return roots;
    }

    private static List<MenuItemModulo> ConstruirSubArvore(string parentId, List<MenuItemModulo> flatItems)
    {
        var children = flatItems.Where(i => i.IdPai == parentId).ToList();
        foreach (var child in children)
        {
            child.Children = ConstruirSubArvore(child.Id, flatItems);
        }
        return children;
    }
}
