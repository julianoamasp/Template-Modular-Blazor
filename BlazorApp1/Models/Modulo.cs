using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models;

public class Modulo
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(20)]
    public string Versao { get; set; } = string.Empty;

    [StringLength(500)]
    public string AssemblyPath { get; set; } = string.Empty;

    public string? JsonConfig { get; set; }

    public bool Ativo { get; set; } = true;

    public DateTime DataCadastro { get; set; }
}
