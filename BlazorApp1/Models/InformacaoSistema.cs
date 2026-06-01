using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models
{
    public class InformacaoSistema
    {
        [Key]
        public int Id { get; set; }

        [StringLength(500)]
        public string? LogoPath { get; set; }

        [StringLength(500)]
        public string? FaviconPath { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; } = "Sistema";
    }
}
