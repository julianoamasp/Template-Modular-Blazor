using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class ChatStateService
    {
        private readonly Dictionary<int, HashSet<Func<Mensagem, Task>>> _callbacks = new();
        private readonly Dictionary<int, HashSet<Func<Task>>> _notificacaoCallbacks = new();
        private readonly Dictionary<int, HashSet<Func<Task>>> _mensagemCountCallbacks = new();
        private readonly HashSet<int> _usuariosOnline = new();

        public IReadOnlySet<int> UsuariosOnline => _usuariosOnline;

        public event Action? OnUsuariosOnlineChanged;

        public void EntrarOnline(int userId)
        {
            _usuariosOnline.Add(userId);
            OnUsuariosOnlineChanged?.Invoke();
        }

        public void SairOnline(int userId)
        {
            _usuariosOnline.Remove(userId);
            if (_callbacks.ContainsKey(userId))
                _callbacks.Remove(userId);
            if (_notificacaoCallbacks.ContainsKey(userId))
                _notificacaoCallbacks.Remove(userId);
            if (_mensagemCountCallbacks.ContainsKey(userId))
                _mensagemCountCallbacks.Remove(userId);
            OnUsuariosOnlineChanged?.Invoke();
        }

        public void RegistrarCallback(int userId, Func<Mensagem, Task> callback)
        {
            if (!_callbacks.ContainsKey(userId))
                _callbacks[userId] = new HashSet<Func<Mensagem, Task>>();
            _callbacks[userId].Add(callback);
        }

        public void RemoverCallback(int userId, Func<Mensagem, Task> callback)
        {
            if (_callbacks.ContainsKey(userId))
            {
                _callbacks[userId].Remove(callback);
                if (_callbacks[userId].Count == 0)
                    _callbacks.Remove(userId);
            }
        }

        public void RegistrarNotificacaoCallback(int userId, Func<Task> callback)
        {
            if (!_notificacaoCallbacks.ContainsKey(userId))
                _notificacaoCallbacks[userId] = new HashSet<Func<Task>>();
            _notificacaoCallbacks[userId].Add(callback);
        }

        public void RemoverNotificacaoCallback(int userId, Func<Task> callback)
        {
            if (_notificacaoCallbacks.ContainsKey(userId))
            {
                _notificacaoCallbacks[userId].Remove(callback);
                if (_notificacaoCallbacks[userId].Count == 0)
                    _notificacaoCallbacks.Remove(userId);
            }
        }

        public void RegistrarMensagemCountCallback(int userId, Func<Task> callback)
        {
            if (!_mensagemCountCallbacks.ContainsKey(userId))
                _mensagemCountCallbacks[userId] = new HashSet<Func<Task>>();
            _mensagemCountCallbacks[userId].Add(callback);
        }

        public void RemoverMensagemCountCallback(int userId, Func<Task> callback)
        {
            if (_mensagemCountCallbacks.ContainsKey(userId))
            {
                _mensagemCountCallbacks[userId].Remove(callback);
                if (_mensagemCountCallbacks[userId].Count == 0)
                    _mensagemCountCallbacks.Remove(userId);
            }
        }

        public async Task NotificarNotificacaoAsync(int userId)
        {
            if (_notificacaoCallbacks.TryGetValue(userId, out var callbacks))
            {
                foreach (var cb in callbacks.ToList())
                    await cb();
            }
        }

        public async Task NotificarMensagemCountAsync(int userId)
        {
            if (_mensagemCountCallbacks.TryGetValue(userId, out var callbacks))
            {
                foreach (var cb in callbacks.ToList())
                    await cb();
            }
        }

        public async Task NotificarMensagemAsync(Mensagem msg)
        {
            if (_callbacks.TryGetValue(msg.IdUsuarioRemetente, out var callbacksRemetente))
            {
                foreach (var cb in callbacksRemetente.ToList())
                    await cb(msg);
            }
            if (_callbacks.TryGetValue(msg.IdUsuarioDestinatario, out var callbacksDestinatario))
            {
                foreach (var cb in callbacksDestinatario.ToList())
                    await cb(msg);
            }
        }
    }
}
