using Microsoft.EntityFrameworkCore;
using BlazorApp1.Models;

namespace BlazorApp1.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pagina> Paginas { get; set; }
        public DbSet<AuxAcoesPagina> AuxAcoesPagina { get; set; }
        public DbSet<AcaoPagina> AcoesPagina { get; set; }
        public DbSet<Perfil> Perfis { get; set; }
        public DbSet<RelacionamentoAcaoPerfil> RelacionamentosAcaoPerfil { get; set; }
        public DbSet<Configuracao> Configuracoes { get; set; }
        public DbSet<SysStatus> SysStatus { get; set; }
        public DbSet<Mensagem> Mensagens { get; set; }
        public DbSet<NotificacaoTipo> NotificacaoTipos { get; set; }
        public DbSet<Notificacao> Notificacoes { get; set; }
        public DbSet<InformacaoSistema> InformacoesSistema { get; set; }
        public DbSet<HistoricoLogin> HistoricosLogin { get; set; }
        public DbSet<Modulo> Modulos { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pagina>().HasMany(p => p.SubPaginas).WithOne(p => p.PaginaPai).HasForeignKey(p => p.IdPaginaPai);
            modelBuilder.Entity<AuxAcoesPagina>().HasMany(a => a.AcoesPagina).WithOne(a => a.AuxAcao).HasForeignKey(a => a.IdAuxAcao);
            modelBuilder.Entity<AcaoPagina>().HasMany(a => a.Relacionamentos).WithOne(r => r.Acao).HasForeignKey(r => r.IdAcao);
            modelBuilder.Entity<Perfil>().HasMany(p => p.AcoesPermitidas).WithOne(r => r.Perfil).HasForeignKey(r => r.IdPerfil);
            modelBuilder.Entity<Perfil>().HasOne(p => p.PaginaPadrao).WithMany().HasForeignKey(p => p.IdPaginaPadrao);
            modelBuilder.Entity<Usuario>().HasOne(u => u.Perfil).WithMany(p => p.Usuarios).HasForeignKey(u => u.IdPerfil);
            modelBuilder.Entity<Configuracao>().HasOne(c => c.Usuario).WithMany().HasForeignKey(c => c.IdUsuario);

            modelBuilder.Entity<AuxAcoesPagina>().HasOne(a => a.SysStatus).WithMany().HasForeignKey(a => a.IdSysStatus);
            modelBuilder.Entity<Pagina>().HasOne(p => p.SysStatus).WithMany().HasForeignKey(p => p.IdSysStatus);
            modelBuilder.Entity<Perfil>().HasOne(p => p.SysStatus).WithMany().HasForeignKey(p => p.IdSysStatus);
            modelBuilder.Entity<Usuario>().HasOne(u => u.SysStatus).WithMany().HasForeignKey(u => u.IdSysStatus);
            modelBuilder.Entity<Mensagem>().HasOne(m => m.Remetente).WithMany().HasForeignKey(m => m.IdUsuarioRemetente).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Mensagem>().HasOne(m => m.Destinatario).WithMany().HasForeignKey(m => m.IdUsuarioDestinatario).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Notificacao>().HasOne(n => n.NotificacaoTipo).WithMany().HasForeignKey(n => n.IdNotificacaoTipo).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Notificacao>().HasOne(n => n.UsuarioEnvio).WithMany().HasForeignKey(n => n.IdUsuarioEnvio).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Notificacao>().HasOne(n => n.Usuario).WithMany().HasForeignKey(n => n.IdUsuario).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HistoricoLogin>().HasOne(h => h.Usuario).WithMany().HasForeignKey(h => h.IdUsuario).OnDelete(DeleteBehavior.Cascade);

            var sysStatusAtivo = new SysStatus { Id = 1, Nome = "Ativo" };
            var sysStatusDesativado = new SysStatus { Id = 2, Nome = "Desativado" };

            var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var auxAdicionar = new AuxAcoesPagina { Id = 1, Nome = "Adicionar", Descricao = "Permite adicionar novos registros", DataCadastro = seedDate, IdSysStatus = 1 };
            var auxEditar = new AuxAcoesPagina { Id = 2, Nome = "Editar", Descricao = "Permite editar registros existentes", DataCadastro = seedDate, IdSysStatus = 1 };
            var auxRemover = new AuxAcoesPagina { Id = 3, Nome = "Remover", Descricao = "Permite remover registros", DataCadastro = seedDate, IdSysStatus = 1 };
            var auxAcessar = new AuxAcoesPagina { Id = 4, Nome = "Acessar", Descricao = "Permite acessar a página", DataCadastro = seedDate, IdSysStatus = 1 };

            var perfilAdmin = new Perfil { Id = 1, Nome = "Administrador", IdPaginaPadrao = 1, DataCadastro = seedDate, IdSysStatus = 1 };

            var paginaSistema = new Pagina { Id = 3, Nome = "Sistema", Titulo = "Sistema", Componente = null, DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaUsuarios = new Pagina { Id = 1, Nome = "Usuarios", Titulo = "Usuários", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.Usuarios", DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaPerfil = new Pagina { Id = 2, Nome = "Perfil", Titulo = "Perfil", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.Perfis", DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaPaginas = new Pagina { Id = 4, Nome = "Paginas", Titulo = "Páginas", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.Paginas", DataCadastro = seedDate, IdSysStatus = 1 };

            var paginaDebug = new Pagina { Id = 5, Nome = "Debug", Titulo = "Debug", Componente = "BlazorApp1.Components.Pages.Debug", DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaAuxiliarAcoes = new Pagina { Id = 12, Nome = "AuxiliarAcoes", Titulo = "Auxiliar Ações", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.AuxiliarAcoes", DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaMensagens = new Pagina { Id = 13, Nome = "Mensagens", Titulo = "Mensagens", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.Mensagens", DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaNotificacao = new Pagina { Id = 14, Nome = "Notificacao", Titulo = "Notificação", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.Notificacao", DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaInformacoes = new Pagina { Id = 15, Nome = "Informacoes", Titulo = "Informações", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.Informacoes", DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaUsuario = new Pagina { Id = 16, Nome = "MeuPerfil", Titulo = "Usuário", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.MeuPerfil", DataCadastro = seedDate, IdSysStatus = 1 };

            var paginaTeste = new Pagina { Id = 17, Nome = "Teste", Titulo = "Teste", Componente = null, DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaTesteNotificacao = new Pagina { Id = 18, Nome = "TesteNotific", Titulo = "Notificação", IdPaginaPai = 17, Componente = "BlazorApp1.Components.Pages.Sistema.Teste.Notificacao", DataCadastro = seedDate, IdSysStatus = 1 };

            var acaoAdicionar = new AcaoPagina { Id = 1, IdPagina = 1, IdAuxAcao = 1 };
            var acaoEditar = new AcaoPagina { Id = 2, IdPagina = 1, IdAuxAcao = 2 };
            var acaoRemover = new AcaoPagina { Id = 3, IdPagina = 1, IdAuxAcao = 3 };

            var acaoAdicionarPerfil = new AcaoPagina { Id = 4, IdPagina = 2, IdAuxAcao = 1 };
            var acaoEditarPerfil = new AcaoPagina { Id = 5, IdPagina = 2, IdAuxAcao = 2 };
            var acaoRemoverPerfil = new AcaoPagina { Id = 6, IdPagina = 2, IdAuxAcao = 3 };

            var acaoAdicionarPagina = new AcaoPagina { Id = 7, IdPagina = 4, IdAuxAcao = 1 };
            var acaoEditarPagina = new AcaoPagina { Id = 8, IdPagina = 4, IdAuxAcao = 2 };
            var acaoRemoverPagina = new AcaoPagina { Id = 9, IdPagina = 4, IdAuxAcao = 3 };

            var acaoAcessarDebug = new AcaoPagina { Id = 10, IdPagina = 5, IdAuxAcao = 4 };

            var acaoAdicionarAux = new AcaoPagina { Id = 16, IdPagina = 12, IdAuxAcao = 1 };
            var acaoEditarAux = new AcaoPagina { Id = 17, IdPagina = 12, IdAuxAcao = 2 };
            var acaoRemoverAux = new AcaoPagina { Id = 18, IdPagina = 12, IdAuxAcao = 3 };

            var acaoAcessarMensagens = new AcaoPagina { Id = 19, IdPagina = 13, IdAuxAcao = 4 };
            var acaoAcessarNotificacao = new AcaoPagina { Id = 20, IdPagina = 14, IdAuxAcao = 4 };
            var acaoAcessarInformacoes = new AcaoPagina { Id = 21, IdPagina = 15, IdAuxAcao = 4 };
            var acaoAcessarUsuario = new AcaoPagina { Id = 22, IdPagina = 16, IdAuxAcao = 4 };

            var acaoAcessarTesteNotificacao = new AcaoPagina { Id = 23, IdPagina = 18, IdAuxAcao = 4 };

            var paginaTemplate = new Pagina { Id = 19, Nome = "Template", Titulo = "Template", Componente = null, DataCadastro = seedDate, IdSysStatus = 1 };
            var paginaDocumentacao = new Pagina { Id = 20, Nome = "Documentacao", Titulo = "Documentação", IdPaginaPai = 19, Componente = "BlazorApp1.Components.Pages.Template.Documentacao", DataCadastro = seedDate, IdSysStatus = 1 };
            var acaoAcessarDocumentacao = new AcaoPagina { Id = 24, IdPagina = 20, IdAuxAcao = 4 };

            modelBuilder.Entity<SysStatus>().HasData(sysStatusAtivo, sysStatusDesativado);
            modelBuilder.Entity<NotificacaoTipo>().HasData(
                new NotificacaoTipo { Id = 1, Nome = "Aviso" },
                new NotificacaoTipo { Id = 2, Nome = "Sonora" },
                new NotificacaoTipo { Id = 3, Nome = "Chat" }
            );
            modelBuilder.Entity<InformacaoSistema>().HasData(
                new InformacaoSistema { Id = 1, LogoPath = null, Titulo = "Sistema" }
            );
            modelBuilder.Entity<Notificacao>().HasData(
                new Notificacao { Id = 1, IdNotificacaoTipo = 1, Titulo = "Bem-vindo ao sistema", IdUsuarioEnvio = 1, IdUsuario = 1, Mensagem = "Seu cadastro foi realizado com sucesso! Bem-vindo ao sistema.", DataAbertura = seedDate, DataVisualizacao = seedDate },
                new Notificacao { Id = 2, IdNotificacaoTipo = 2, Titulo = "Nova funcionalidade disponível", IdUsuarioEnvio = 1, IdUsuario = 1, Mensagem = "O módulo de mensagens já está disponível para uso.", DataAbertura = seedDate, DataVisualizacao = null }
            );
            modelBuilder.Entity<AuxAcoesPagina>().HasData(auxAdicionar, auxEditar, auxRemover, auxAcessar);
            modelBuilder.Entity<Perfil>().HasData(perfilAdmin);
            modelBuilder.Entity<Pagina>().HasData(
                paginaSistema, paginaUsuarios, paginaPerfil, paginaPaginas,
                paginaDebug,
                paginaAuxiliarAcoes,
                paginaMensagens,
                paginaNotificacao,
                paginaInformacoes,
                paginaUsuario,
                paginaTeste,
                paginaTesteNotificacao,
                paginaTemplate,
                paginaDocumentacao
            );
            modelBuilder.Entity<AcaoPagina>().HasData(
                acaoAdicionar, acaoEditar, acaoRemover,
                acaoAdicionarPerfil, acaoEditarPerfil, acaoRemoverPerfil,
                acaoAdicionarPagina, acaoEditarPagina, acaoRemoverPagina,
                acaoAcessarDebug,
                acaoAdicionarAux, acaoEditarAux, acaoRemoverAux,
                acaoAcessarMensagens,
                acaoAcessarNotificacao,
                acaoAcessarInformacoes,
                acaoAcessarUsuario,
                acaoAcessarTesteNotificacao,
                    acaoAcessarDocumentacao
            );

            modelBuilder.Entity<Pagina>().HasData(
                new Pagina { Id = 21, Nome = "Modulos", Titulo = "Módulos", IdPaginaPai = 3, Componente = "BlazorApp1.Components.Pages.Sistema.Modulos", DataCadastro = seedDate, IdSysStatus = 1 },
                new Pagina { Id = 22, Nome = "DocumentacaoModulo", Titulo = "Documentação Módulo", IdPaginaPai = 19, Componente = "BlazorApp1.Components.Pages.Template.DocumentacaoModulo", DataCadastro = seedDate, IdSysStatus = 1 }
            );
            modelBuilder.Entity<AcaoPagina>().HasData(
                new AcaoPagina { Id = 25, IdPagina = 21, IdAuxAcao = 4 },
                new AcaoPagina { Id = 26, IdPagina = 22, IdAuxAcao = 4 }
            );

            modelBuilder.Entity<RelacionamentoAcaoPerfil>().HasData(
                new RelacionamentoAcaoPerfil { Id = 1, IdPerfil = 1, IdAcao = 1 },
                new RelacionamentoAcaoPerfil { Id = 2, IdPerfil = 1, IdAcao = 2 },
                new RelacionamentoAcaoPerfil { Id = 3, IdPerfil = 1, IdAcao = 3 },
                new RelacionamentoAcaoPerfil { Id = 4, IdPerfil = 1, IdAcao = 4 },
                new RelacionamentoAcaoPerfil { Id = 5, IdPerfil = 1, IdAcao = 5 },
                new RelacionamentoAcaoPerfil { Id = 6, IdPerfil = 1, IdAcao = 6 },
                new RelacionamentoAcaoPerfil { Id = 7, IdPerfil = 1, IdAcao = 7 },
                new RelacionamentoAcaoPerfil { Id = 8, IdPerfil = 1, IdAcao = 8 },
                new RelacionamentoAcaoPerfil { Id = 9, IdPerfil = 1, IdAcao = 9 },
                new RelacionamentoAcaoPerfil { Id = 10, IdPerfil = 1, IdAcao = 10 },
                new RelacionamentoAcaoPerfil { Id = 16, IdPerfil = 1, IdAcao = 16 },
                new RelacionamentoAcaoPerfil { Id = 17, IdPerfil = 1, IdAcao = 17 },
                new RelacionamentoAcaoPerfil { Id = 18, IdPerfil = 1, IdAcao = 18 },
                new RelacionamentoAcaoPerfil { Id = 19, IdPerfil = 1, IdAcao = 19 },
                new RelacionamentoAcaoPerfil { Id = 20, IdPerfil = 1, IdAcao = 20 },
                new RelacionamentoAcaoPerfil { Id = 21, IdPerfil = 1, IdAcao = 21 },
                new RelacionamentoAcaoPerfil { Id = 22, IdPerfil = 1, IdAcao = 22 },
                new RelacionamentoAcaoPerfil { Id = 23, IdPerfil = 1, IdAcao = 23 },
                new RelacionamentoAcaoPerfil { Id = 24, IdPerfil = 1, IdAcao = 24 },
                new RelacionamentoAcaoPerfil { Id = 25, IdPerfil = 1, IdAcao = 25 },
                new RelacionamentoAcaoPerfil { Id = 26, IdPerfil = 1, IdAcao = 26 }
            );

            var usuarioAdmin = new Usuario { Id = 1, Login = "admin", Senha = "admin", IdPerfil = 1, DataCadastro = seedDate, IdSysStatus = 1 };
            modelBuilder.Entity<Usuario>().HasData(usuarioAdmin);
        }
    }
}
