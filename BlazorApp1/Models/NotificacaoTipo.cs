using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models
{
    public class NotificacaoTipo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nome { get; set; } = string.Empty;
    }
}
