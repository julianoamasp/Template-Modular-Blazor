using Microsoft.EntityFrameworkCore;
using BlazorApp1.Data;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class MensagemService
    {
        private readonly AppDbContext _context;

        public MensagemService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Mensagem>> GetConversaAsync(int usuario1, int usuario2)
        {
            return await _context.Mensagens
                .Include(m => m.Remetente)
                .Where(m =>
                    (m.IdUsuarioRemetente == usuario1 && m.IdUsuarioDestinatario == usuario2) ||
                    (m.IdUsuarioRemetente == usuario2 && m.IdUsuarioDestinatario == usuario1))
                .OrderBy(m => m.DataEnvio)
                .ToListAsync();
        }

        public async Task<int> ContarNaoVisualizadasAsync(int idUsuario)
        {
            return await _context.Mensagens
                .Where(m => m.IdUsuarioDestinatario == idUsuario && m.Visualizada == null)
                .CountAsync();
        }

        public async Task MarcarVisualizadasConversaAsync(int idUsuarioLogado, int idUsuarioConversa)
        {
            var naoVisualizadas = await _context.Mensagens
                .Where(m => m.IdUsuarioRemetente == idUsuarioConversa
                         && m.IdUsuarioDestinatario == idUsuarioLogado
                         && m.Visualizada == null)
                .ToListAsync();

            foreach (var msg in naoVisualizadas)
            {
                msg.Visualizada = DateTime.UtcNow;
            }

            if (naoVisualizadas.Count > 0)
                await _context.SaveChangesAsync();
        }

        public async Task<Mensagem> SalvarMensagemAsync(int de, int para, string texto)
        {
            var msg = new Mensagem
            {
                IdUsuarioRemetente = de,
                IdUsuarioDestinatario = para,
                Texto = texto,
                DataEnvio = DateTime.UtcNow
            };
            _context.Mensagens.Add(msg);
            await _context.SaveChangesAsync();

            msg.Remetente = await _context.Usuarios.FindAsync(de);

            return msg;
        }
    }
}
