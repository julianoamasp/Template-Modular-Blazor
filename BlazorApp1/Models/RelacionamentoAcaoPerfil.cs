using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class RelacionamentoAcaoPerfil
    {
        [Key]
        public int Id { get; set; }

        public int IdPerfil { get; set; }

        [ForeignKey("IdPerfil")]
        public Perfil? Perfil { get; set; }

        public int IdAcao { get; set; }

        [ForeignKey("IdAcao")]
        public AcaoPagina? Acao { get; set; }
    }
}