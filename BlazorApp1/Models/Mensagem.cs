using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class Mensagem
    {
        [Key]
        public int Id { get; set; }

        public int IdUsuarioRemetente { get; set; }

        [ForeignKey("IdUsuarioRemetente")]
        public Usuario? Remetente { get; set; }

        public int IdUsuarioDestinatario { get; set; }

        [ForeignKey("IdUsuarioDestinatario")]
        public Usuario? Destinatario { get; set; }

        [Required]
        public string Texto { get; set; } = string.Empty;

        public DateTime DataEnvio { get; set; }

        public DateTime? Visualizada { get; set; }
    }
}
