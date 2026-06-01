using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class HistoricoLogin
    {
        [Key]
        public int Id { get; set; }

        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public DateTime DataLogin { get; set; }

        [StringLength(50)]
        public string? IP { get; set; }

        [StringLength(500)]
        public string? UserAgent { get; set; }

        [StringLength(100)]
        public string? Navegador { get; set; }

        [StringLength(100)]
        public string? Dispositivo { get; set; }
    }
}
