using Microsoft.FluentUI.AspNetCore.Components;
using BlazorApp1.Models;

namespace BlazorApp1.Services
{
    public class JanelaInfo
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Titulo { get; set; } = string.Empty;
        public Type? Componente { get; set; }
        public Pagina? Pagina { get; set; }
        public bool Minimizada { get; set; } = false;
        public bool Maximizada { get; set; } = false;
        public double X { get; set; } = 50;
        public double Y { get; set; } = 50;
        public double Largura { get; set; } = 500;
        public double Altura { get; set; } = 350;
        public int ZIndex { get; set; } = 1;
    }

    public class SysService
    {
        public List<JanelaInfo> Janelas { get; private set; } = new();
        public JanelaInfo? JanelaAtiva { get; private set; }
        public int LimiteJanelasSimultaneas { get; set; } = 5;
        public int QuantidadeJanela { get; set; } = 1;
        public bool MostrarBarraJanelas { get; set; } = true;
        public bool AbrirNovaJanelaMaximizada { get; set; } = false;
        public string Tema { get; set; } = "default-dark";
        public bool ModoJanelaUnica => QuantidadeJanela == 1;

        private IToastService? _toastService;

        public SysService(IToastService toastService)
        {
            _toastService = toastService;
        }

        public event Action? OnJanelasChanged;

        public void AbrirJanela(string titulo, Type componente, Pagina? pagina = null)
        {
            if (ModoJanelaUnica)
            {
                var existing = Janelas.FirstOrDefault(j => j.Componente == componente);
                if (existing != null)
                {
                    TrazerParaFrente(existing.Id);
                    return;
                }
                Janelas.Clear();
            }
            else
            {
                if (Janelas.Count >= QuantidadeJanela)
                {
                    var oldest = Janelas.FirstOrDefault();
                    if (oldest != null)
                    {
                        FecharJanela(oldest.Id);
                    }
                }

                var mesmaPaginaCount = Janelas.Count(j => j.Componente == componente);
                if (mesmaPaginaCount >= LimiteJanelasSimultaneas)
                {
                    _toastService?.ShowWarning($"Limite atingido: máximo de {LimiteJanelasSimultaneas} janelas simultâneas para esta página.");
                    return;
                }
            }

            var maxZ = Janelas.Count > 0 ? Janelas.Max(j => j.ZIndex) : 0;
            var janela = new JanelaInfo
            {
                Titulo = titulo,
                Componente = componente,
                Pagina = pagina,
                X = 50 + (Janelas.Count * 30),
                Y = 50 + (Janelas.Count * 30),
                ZIndex = maxZ + 1,
                Maximizada = ModoJanelaUnica || AbrirNovaJanelaMaximizada
            };
            Janelas.Add(janela);
            JanelaAtiva = janela;
            OnJanelasChanged?.Invoke();
        }
        
        public void FecharJanela(string id)
        {
            var janela = Janelas.FirstOrDefault(j => j.Id == id);
            if (janela != null)
            {
                Janelas.Remove(janela);
                if (JanelaAtiva?.Id == id)
                {
                    JanelaAtiva = Janelas.LastOrDefault();
                }
                OnJanelasChanged?.Invoke();
            }
        }

        public void MinimizarJanela(string id)
        {
            if (ModoJanelaUnica) return;
            var janela = Janelas.FirstOrDefault(j => j.Id == id);
            if (janela != null)
            {
                janela.Minimizada = true;
                OnJanelasChanged?.Invoke();
            }
        }

        public void MaximizarJanela(string id)
        {
            if (ModoJanelaUnica) return;
            var janela = Janelas.FirstOrDefault(j => j.Id == id);
            if (janela != null)
            {
                janela.Maximizada = !janela.Maximizada;
                OnJanelasChanged?.Invoke();
            }
        }

        public void TrazerParaFrente(string id)
        {
            var janela = Janelas.FirstOrDefault(j => j.Id == id);
            if (janela != null)
            {
                var maxZ = Janelas.Max(j => j.ZIndex);
                janela.ZIndex = maxZ + 1;
                JanelaAtiva = janela;
                OnJanelasChanged?.Invoke();
            }
        }

        public void RestaurarJanela(string id)
        {
            if (ModoJanelaUnica) return;
            var janela = Janelas.FirstOrDefault(j => j.Id == id);
            if (janela != null)
            {
                janela.Minimizada = false;
                JanelaAtiva = janela;
                OnJanelasChanged?.Invoke();
            }
        }

        public void MoverJanela(string id, double x, double y)
        {
            if (ModoJanelaUnica) return;
            var janela = Janelas.FirstOrDefault(j => j.Id == id);
            if (janela != null && !janela.Maximizada)
            {
                janela.X = x;
                janela.Y = y;
                OnJanelasChanged?.Invoke();
            }
        }

        public void RedimensionarJanela(string id, double largura, double altura)
        {
            if (ModoJanelaUnica) return;
            var janela = Janelas.FirstOrDefault(j => j.Id == id);
            if (janela != null && !janela.Maximizada)
            {
                janela.Largura = Math.Max(200, largura);
                janela.Altura = Math.Max(150, altura);
                OnJanelasChanged?.Invoke();
            }
        }

        public bool PodeAbrirJanela(Type componente)
        {
            if (ModoJanelaUnica)
            {
                return true;
            }
            var mesmaPaginaCount = Janelas.Count(j => j.Componente == componente);
            return mesmaPaginaCount < LimiteJanelasSimultaneas;
        }
    }
}