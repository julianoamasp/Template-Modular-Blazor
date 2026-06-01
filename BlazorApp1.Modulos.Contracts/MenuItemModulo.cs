namespace BlazorApp1.Modulos.Contracts;

public class MenuItemModulo
{
    public string Id { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string? Icone { get; set; }
    public string? IdPai { get; set; }
    public string? Componente { get; set; }
    public List<MenuItemModulo> Children { get; set; } = new();
}
