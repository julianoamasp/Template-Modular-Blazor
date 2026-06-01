using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    [Table("Configuracoes")]
    public class Configuracao
    {
        [Key]
        public int Id { get; set; }

        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public string Nome { get; set; } = "";

        public string Valor { get; set; } = "";
    }
}