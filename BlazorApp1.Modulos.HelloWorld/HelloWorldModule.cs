using BlazorApp1.Modulos.Contracts;

namespace BlazorApp1.Modulos.HelloWorld;

public class HelloWorldModule : IModulo
{
    public string Id => "BlazorApp1.Modulos.HelloWorld";
    public string Nome => "Hello World";
    public string Versao => "1.0.0";

    public Task InicializarAsync(IServiceProvider provedorHost)
    {
        return Task.CompletedTask;
    }

    public Task<List<MenuItemModulo>> ObterMenusAsync()
    {
        return Task.FromResult(new List<MenuItemModulo>
        {
            new() { Id = "hw", Titulo = "Hello World", Icone = "M13 10V3L4 14h7v7l9-11h-7z" },
            new() { Id = "hw-ex1", IdPai = "hw", Titulo = "Exemplo 1", Icone = "M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z", Componente = "BlazorApp1.Modulos.HelloWorld.Pages.Exemplo1" },
            new() { Id = "hw-ex2", IdPai = "hw", Titulo = "Exemplo 2", Icone = "M9 19v-6a2 2 0 00-2-2H5a2 2 0 00-2 2v6a2 2 0 002 2h2a2 2 0 002-2zm0 0V9a2 2 0 012-2h2a2 2 0 012 2v10m-6 0a2 2 0 002 2h2a2 2 0 002-2m0 0V5a2 2 0 012-2h2a2 2 0 012 2v14a2 2 0 01-2 2h-2a2 2 0 01-2-2z", Componente = "BlazorApp1.Modulos.HelloWorld.Pages.Exemplo2" },
            new() { Id = "hw-sub", IdPai = "hw", Titulo = "Sub Grupo", Icone = "M4 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2V6zM14 6a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2V6zM4 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2H6a2 2 0 01-2-2v-2zM14 16a2 2 0 012-2h2a2 2 0 012 2v2a2 2 0 01-2 2h-2a2 2 0 01-2-2v-2z" },
            new() { Id = "hw-ex3", IdPai = "hw-sub", Titulo = "Exemplo 3", Icone = "M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z", Componente = "BlazorApp1.Modulos.HelloWorld.Pages.Exemplo3" }
        });
    }

    public Type? ResolverComponente(string nomeTipo)
    {
        return GetType().Assembly.GetType(nomeTipo);
    }
}
