using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Login { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Senha { get; set; } = string.Empty;

        public int? IdPerfil { get; set; }

        [ForeignKey("IdPerfil")]
        public Perfil? Perfil { get; set; }

        public DateTime DataCadastro { get; set; }

        public int IdSysStatus { get; set; }

        [ForeignKey("IdSysStatus")]
        public SysStatus? SysStatus { get; set; }

        [StringLength(500)]
        public string? ImagemPath { get; set; }
    }
}