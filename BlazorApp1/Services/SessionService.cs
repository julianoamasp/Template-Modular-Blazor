using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class SessionService
    {
        private readonly ChatStateService _chatState;

        public SessionService(ChatStateService chatState)
        {
            _chatState = chatState;
        }

        public Usuario? UsuarioLogado { get; private set; }
        public Perfil? Perfil { get; private set; }
        public int QuantidadeMesmaJanelaSimultanea { get; set; } = 5;
        public int QuantidadeJanela { get; set; } = 1;
        public bool MostrarBarraJanelas { get; set; } = false;
        public bool AbrirNovaJanelaMaximizada { get; set; } = false;
        public string Tema { get; set; } = "default-dark";

        public event Action? OnSessionChanged;

        public void Login(Usuario usuario, Perfil? perfil = null)
        {
            UsuarioLogado = usuario;
            Perfil = perfil;
            OnSessionChanged?.Invoke();
        }

        public void SetPerfil(Perfil perfil)
        {
            Perfil = perfil;
            OnSessionChanged?.Invoke();
        }

        public void SetQuantidadeMesmaJanelaSimultanea(int valor)
        {
            QuantidadeMesmaJanelaSimultanea = valor;
        }

        public void SetQuantidadeJanela(int valor)
        {
            QuantidadeJanela = valor;
        }

        public void SetMostrarBarraJanelas(bool valor)
        {
            MostrarBarraJanelas = valor;
        }

        public void SetAbrirNovaJanelaMaximizada(bool valor)
        {
            AbrirNovaJanelaMaximizada = valor;
        }

        public void SetTema(string valor)
        {
            Tema = valor;
        }

        public void Logout()
        {
            if (UsuarioLogado != null)
                _chatState.SairOnline(UsuarioLogado.Id);
            UsuarioLogado = null;
            Perfil = null;
            QuantidadeMesmaJanelaSimultanea = 5;
            QuantidadeJanela = 1;
            MostrarBarraJanelas = false;
            AbrirNovaJanelaMaximizada = false;
            Tema = "default-dark";
            OnSessionChanged?.Invoke();
        }

        public bool TemSessao => UsuarioLogado != null;

        public bool TemPermissao(string acao)
        {
            if (Perfil == null) return false;
            return Perfil.AcoesPermitidas.Any(r => r.Acao?.AuxAcao?.Nome == acao);
        }
    }
}