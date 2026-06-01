namespace BlazorApp1.Components.Shared
{
    public class MenuItemData
    {
        public string Label { get; set; } = "";
        public Action? OnClick { get; set; }
    }
}