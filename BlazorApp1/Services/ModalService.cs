using Microsoft.AspNetCore.Components;

namespace BlazorApp1.Services
{
    public class ModalService
    {
        public bool Aberto { get; private set; }
        public string Titulo { get; private set; } = string.Empty;
        public RenderFragment? Conteudo { get; private set; }
        public Func<Task>? OnConfirmCallback { get; set; }
        public Func<Task>? OnCancelCallback { get; set; }

        public event Action? OnModalChanged;

        public void Mostrar(string titulo, RenderFragment conteudo, Func<Task> onConfirm, Func<Task> onCancel)
        {
            Titulo = titulo;
            Conteudo = conteudo;
            OnConfirmCallback = onConfirm;
            OnCancelCallback = onCancel;
            Aberto = true;
            OnModalChanged?.Invoke();
        }

        public async Task Confirmar()
        {
            if (OnConfirmCallback != null)
            {
                await OnConfirmCallback();
            }
            Fechar();
        }

        public async Task Cancelar()
        {
            if (OnCancelCallback != null)
            {
                await OnCancelCallback();
            }
            Fechar();
        }

        public void NotifyChanged() => OnModalChanged?.Invoke();

        public void Fechar()
        {
            Aberto = false;
            Titulo = string.Empty;
            Conteudo = null;
            OnConfirmCallback = null;
            OnCancelCallback = null;
            OnModalChanged?.Invoke();
        }
    }
}