using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class AcaoPagina
    {
        [Key]
        public int Id { get; set; }

        public int IdPagina { get; set; }

        [ForeignKey("IdPagina")]
        public Pagina? Pagina { get; set; }

        public int IdAuxAcao { get; set; }

        [ForeignKey("IdAuxAcao")]
        public AuxAcoesPagina? AuxAcao { get; set; }

        public ICollection<RelacionamentoAcaoPerfil> Relacionamentos { get; set; } = new List<RelacionamentoAcaoPerfil>();
    }
}
