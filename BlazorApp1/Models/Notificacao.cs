using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class Notificacao
    {
        [Key]
        public int Id { get; set; }

        public int IdNotificacaoTipo { get; set; }

        [ForeignKey("IdNotificacaoTipo")]
        public NotificacaoTipo? NotificacaoTipo { get; set; }

        [Required]
        [StringLength(200)]
        public string Titulo { get; set; } = string.Empty;

        public int IdUsuarioEnvio { get; set; }

        [ForeignKey("IdUsuarioEnvio")]
        public Usuario? UsuarioEnvio { get; set; }

        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        [Required]
        public string Mensagem { get; set; } = string.Empty;

        public string? Objeto { get; set; }

        public DateTime DataAbertura { get; set; }

        public DateTime? DataVisualizacao { get; set; }
    }
}
