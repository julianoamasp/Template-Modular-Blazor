using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlazorApp1.Models
{
    public class Perfil
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; } = string.Empty;

        public int? IdPaginaPadrao { get; set; }

        [ForeignKey("IdPaginaPadrao")]
        public Pagina? PaginaPadrao { get; set; }

        public DateTime DataCadastro { get; set; }

        public int IdSysStatus { get; set; }

        [ForeignKey("IdSysStatus")]
        public SysStatus? SysStatus { get; set; }

        public ICollection<RelacionamentoAcaoPerfil> AcoesPermitidas { get; set; } = new List<RelacionamentoAcaoPerfil>();

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }
}