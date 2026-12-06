using Genocs.BlazorWasm.Template.Infrastructure.Preferences;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Genocs.BlazorWasm.Template.Client.Shared;

public partial class MainLayout
{
    [Parameter]
    public RenderFragment ChildContent { get; set; } = default!;
    [Parameter]
    public EventCallback OnDarkModeToggle { get; set; }
    [Parameter]
    public EventCallback<bool> OnRightToLeftToggle { get; set; }

    private bool _drawerOpen;
    private bool _rightToLeft;

    protected override async Task OnInitializedAsync()
    {
        if (await ClientPreferences.GetPreferenceAsync() is ClientPreference preference)
        {
            _rightToLeft = preference.IsRTL;
            _drawerOpen = preference.IsDrawerOpen;
        }
    }

    private async Task RightToLeftToggle()
    {
        bool isRtl = await ClientPreferences.ToggleLayoutDirectionAsync();
        _rightToLeft = isRtl;

        await OnRightToLeftToggle.InvokeAsync(isRtl);
    }

    public async Task ToggleDarkMode()
    {
        await OnDarkModeToggle.InvokeAsync();
    }

    private async Task DrawerToggle()
    {
        _drawerOpen = await ClientPreferences.ToggleDrawerAsync();
    }

    private async Task Logout()
    {
        var parameters = new DialogParameters
            {
                { nameof(Genocs.Template.Client.Shared.Dialogs.Logout.ContentText), $"{L["Logout Confirmation"]}"},
                { nameof(Genocs.Template.Client.Shared.Dialogs.Logout.ButtonText), $"{L["Logout"]}"},
                { nameof(Genocs.Template.Client.Shared.Dialogs.Logout.Color), Color.Error}
            };

        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Small, FullWidth = true };
        await DialogService.ShowAsync<Genocs.Template.Client.Shared.Dialogs.Logout>(L["Logout"], parameters, options);
    }

    private void Profile()
    {
        Navigation.NavigateTo("/account");
    }
}