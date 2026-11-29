using Microsoft.JSInterop;
using MudBlazor;

namespace NexaPOS.Web.Theme;

public class NexaThemeState
{
    public MudTheme Theme { get; } = NexaTheme.Theme;

    public bool IsDarkMode { get; private set; }

    public event Action? OnChange;

    public async Task InitializeAsync(IJSRuntime js)
    {
        var savedTheme =
            await js.InvokeAsync<string>(
                "localStorage.getItem",
                "isDarkMode");

        if (!string.IsNullOrWhiteSpace(savedTheme)
            && bool.TryParse(savedTheme, out var isDark))
        {
            IsDarkMode = isDark;
        }
    }

    public async Task ToggleAsync(IJSRuntime js)
    {
        IsDarkMode = !IsDarkMode;

        await js.InvokeVoidAsync(
            "localStorage.setItem",
            "isDarkMode",
            IsDarkMode.ToString());

        OnChange?.Invoke();
    }
}