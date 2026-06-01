using Microsoft.AspNetCore.SignalR;
using BlazorApp1.Services;

namespace BlazorApp1.Hubs
{
    public class ChatHub : Hub
    {
        private readonly MensagemService _mensagemService;
        private readonly ChatStateService _chatState;

        public ChatHub(MensagemService mensagemService, ChatStateService chatState)
        {
            _mensagemService = mensagemService;
            _chatState = chatState;
        }

        public async Task Conectar(int userId)
        {
            _chatState.EntrarOnline(userId);
            await Groups.AddToGroupAsync(Context.ConnectionId, $"user_{userId}");
            await Clients.All.SendAsync("UsuariosOnline", _chatState.UsuariosOnline.ToList());
        }

        public async Task EnviarMensagem(int de, int para, string texto)
        {
            var msg = await _mensagemService.SalvarMensagemAsync(de, para, texto);
            await _chatState.NotificarMensagemAsync(msg);
            await Clients.Group($"user_{de}").SendAsync("NovaMensagem", msg.Id, msg.IdUsuarioRemetente, msg.IdUsuarioDestinatario, msg.Texto, msg.DataEnvio);
            await Clients.Group($"user_{para}").SendAsync("NovaMensagem", msg.Id, msg.IdUsuarioRemetente, msg.IdUsuarioDestinatario, msg.Texto, msg.DataEnvio);
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}
