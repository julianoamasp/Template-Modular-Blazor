using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class AuxAcoesPagina
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(255)]
        public string Descricao { get; set; } = string.Empty;

        public DateTime DataCadastro { get; set; }

        public int IdSysStatus { get; set; }

        [ForeignKey("IdSysStatus")]
        public SysStatus? SysStatus { get; set; }

        public ICollection<AcaoPagina> AcoesPagina { get; set; } = new List<AcaoPagina>();
    }
}
