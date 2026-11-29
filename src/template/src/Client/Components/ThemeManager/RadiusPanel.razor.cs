using Genocs.BlazorWasm.Template.Infrastructure.Preferences;
using Microsoft.AspNetCore.Components;

namespace Genocs.BlazorWasm.Template.Client.Components.ThemeManager;

public partial class RadiusPanel
{
    [Parameter]
    public double Radius { get; set; }

    [Parameter]
    public double MaxValue { get; set; } = 30;

    [Parameter]
    public EventCallback<double> OnSliderChanged { get; set; }

    protected override async Task OnInitializedAsync()
    {
        if (await ClientPreferences.GetPreferenceAsync() is not ClientPreference themePreference) themePreference = new ClientPreference();
        Radius = themePreference.BorderRadius;
    }

    private async Task ChangedSelectionAsync(ChangeEventArgs args)
    {
        Radius = int.Parse(args?.Value?.ToString() ?? "0");
        await OnSliderChanged.InvokeAsync(Radius);
    }
}