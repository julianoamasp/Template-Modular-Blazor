using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class NotificacaoDisplay
    {
        public int Id { get; set; }
        public int IdNotificacaoTipo { get; set; }
        public string TipoNome { get; set; } = "";
        public string Titulo { get; set; } = "";
        public string UsuarioEnvioLogin { get; set; } = "";
        public string Mensagem { get; set; } = "";
        public List<string> Alertas { get; set; } = new();
        public int Quantidade { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? DataVisualizacao { get; set; }
    }

    public class NotificacaoService
    {
        private readonly AppDbContext _context;
        private readonly ChatStateService _chatState;

        public event Action? OnNotificacoesAlteradas;

        public void NotificarAlteracao() => OnNotificacoesAlteradas?.Invoke();

        public NotificacaoService(AppDbContext context, ChatStateService chatState)
        {
            _context = context;
            _chatState = chatState;
        }

        public async Task<List<Notificacao>> GetByUsuarioAsync(int idUsuario)
        {
            return await _context.Notificacoes
                .Include(n => n.NotificacaoTipo)
                .Include(n => n.UsuarioEnvio)
                .Where(n => n.IdUsuario == idUsuario)
                .OrderByDescending(n => n.DataAbertura)
                .ToListAsync();
        }

        public async Task<int> ContarNaoVisualizadasAsync(int idUsuario)
        {
            return await _context.Notificacoes
                .Where(n => n.IdUsuario == idUsuario && n.DataVisualizacao == null)
                .CountAsync();
        }

        public async Task<int> ContarNaoVisualizadasSonorasAsync(int idUsuario)
        {
            return await _context.Notificacoes
                .Where(n => n.IdUsuario == idUsuario && n.IdNotificacaoTipo == 2 && n.DataVisualizacao == null)
                .CountAsync();
        }

        public async Task<bool> MarcarVisualizadaAsync(int id)
        {
            var notificacao = await _context.Notificacoes.FindAsync(id);
            if (notificacao == null) return false;

            notificacao.DataVisualizacao = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            NotificarAlteracao();
            await _chatState.NotificarNotificacaoAsync(notificacao.IdUsuario);
            return true;
        }

        public async Task<int> MarcarTodasVisualizadasAsync(int idUsuario)
        {
            var naoVisualizadas = await _context.Notificacoes
                .Where(n => n.IdUsuario == idUsuario && n.DataVisualizacao == null)
                .ToListAsync();

            foreach (var n in naoVisualizadas)
                n.DataVisualizacao = DateTime.UtcNow;

            if (naoVisualizadas.Count > 0)
                await _context.SaveChangesAsync();

            NotificarAlteracao();
            await _chatState.NotificarNotificacaoAsync(idUsuario);

            return naoVisualizadas.Count;
        }

        public async Task<Notificacao> CriarNotificacaoChatAsync(int idUsuarioEnvio, int idUsuarioDestino, string textoMensagem)
        {
            var usuarioEnvio = await _context.Usuarios.FindAsync(idUsuarioEnvio);
            var login = usuarioEnvio?.Login ?? "Usuário";

            var notificacao = new Notificacao
            {
                IdNotificacaoTipo = 3,
                Titulo = "Nova mensagem",
                IdUsuarioEnvio = idUsuarioEnvio,
                IdUsuario = idUsuarioDestino,
                Mensagem = $"{login} enviou uma mensagem",
                Objeto = $"{{\"texto\":\"{textoMensagem.Replace("\"", "\\\"")}\"}}",
                DataAbertura = DateTime.UtcNow,
                DataVisualizacao = null
            };
            _context.Notificacoes.Add(notificacao);
            await _context.SaveChangesAsync();
            NotificarAlteracao();
            await _chatState.NotificarNotificacaoAsync(idUsuarioDestino);
            return notificacao;
        }

        public async Task<Notificacao> CriarNotificacaoAsync(int idNotificacaoTipo, string titulo, string mensagem, int idUsuarioEnvio, int idUsuarioDestino)
        {
            var notificacao = new Notificacao
            {
                IdNotificacaoTipo = idNotificacaoTipo,
                Titulo = titulo,
                IdUsuarioEnvio = idUsuarioEnvio,
                IdUsuario = idUsuarioDestino,
                Mensagem = mensagem,
                DataAbertura = DateTime.UtcNow,
                DataVisualizacao = null
            };
            _context.Notificacoes.Add(notificacao);
            await _context.SaveChangesAsync();
            NotificarAlteracao();
            await _chatState.NotificarNotificacaoAsync(idUsuarioDestino);
            return notificacao;
        }

        public async Task<List<NotificacaoTipo>> GetTiposAsync()
        {
            return await _context.NotificacaoTipos.ToListAsync();
        }

        public async Task<List<NotificacaoDisplay>> GetAgrupadasAsync(int idUsuario)
        {
            var notificacoes = await _context.Notificacoes
                .Include(n => n.NotificacaoTipo)
                .Include(n => n.UsuarioEnvio)
                .Where(n => n.IdUsuario == idUsuario)
                .OrderByDescending(n => n.DataAbertura)
                .ToListAsync();

            var resultado = new List<NotificacaoDisplay>();
            var sonorasNaoVistas = new List<Notificacao>();

            foreach (var n in notificacoes)
            {
                switch (n.IdNotificacaoTipo)
                {
                    case 2 when n.DataVisualizacao == null: // Sonora não visualizada → acumular
                        sonorasNaoVistas.Add(n);
                        break;

                    default: // Aviso, Chat, sonoras já visualizadas
                        resultado.Add(new NotificacaoDisplay
                        {
                            Id = n.Id,
                            IdNotificacaoTipo = n.IdNotificacaoTipo,
                            TipoNome = n.NotificacaoTipo?.Nome ?? "",
                            Titulo = n.Titulo,
                            UsuarioEnvioLogin = n.UsuarioEnvio?.Login ?? "",
                            Mensagem = n.Mensagem,
                            DataAbertura = n.DataAbertura,
                            DataVisualizacao = n.DataVisualizacao
                        });
                        break;
                }
            }

            if (sonorasNaoVistas.Count > 0)
            {
                resultado.Add(new NotificacaoDisplay
                {
                    Id = sonorasNaoVistas.First().Id,
                    IdNotificacaoTipo = 2,
                    TipoNome = "Sonoro",
                    Titulo = "Alerta Sonoro",
                    Mensagem = $"{sonorasNaoVistas.Count} alerta(s) sonoro(s)",
                    Alertas = sonorasNaoVistas.Select((x, i) => $"Alerta {i + 1}: {x.Mensagem}").ToList(),
                    Quantidade = sonorasNaoVistas.Count,
                    DataAbertura = sonorasNaoVistas.First().DataAbertura,
                    DataVisualizacao = null
                });
            }

            return resultado.OrderByDescending(r => r.DataAbertura).ToList();
        }

        public async Task<int> MarcarSonorasVisualizadasAsync(int idUsuario)
        {
            var sonoras = await _context.Notificacoes
                .Where(n => n.IdUsuario == idUsuario && n.IdNotificacaoTipo == 2 && n.DataVisualizacao == null)
                .ToListAsync();

            foreach (var n in sonoras)
                n.DataVisualizacao = DateTime.UtcNow;

            if (sonoras.Count > 0)
                await _context.SaveChangesAsync();

            NotificarAlteracao();
            await _chatState.NotificarNotificacaoAsync(idUsuario);

            return sonoras.Count;
        }
    }
}
