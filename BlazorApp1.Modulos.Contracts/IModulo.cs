namespace BlazorApp1.Modulos.Contracts;

public interface IModulo
{
    string Id { get; }
    string Nome { get; }
    string Versao { get; }
    Task InicializarAsync(IServiceProvider provedorHost);
    Task<List<MenuItemModulo>> ObterMenusAsync();
    Type? ResolverComponente(string nomeTipo);
}
