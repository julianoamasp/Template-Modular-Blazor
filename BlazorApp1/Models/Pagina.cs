using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class Pagina
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        public int? IdPaginaPai { get; set; }

        [ForeignKey("IdPaginaPai")]
        public Pagina? PaginaPai { get; set; }

        [StringLength(255)]
        public string? Componente { get; set; }

        public DateTime DataCadastro { get; set; }

        public int IdSysStatus { get; set; }

        [ForeignKey("IdSysStatus")]
        public SysStatus? SysStatus { get; set; }

        public ICollection<Pagina> SubPaginas { get; set; } = new List<Pagina>();

        public ICollection<AcaoPagina> Acoes { get; set; } = new List<AcaoPagina>();
    }
}