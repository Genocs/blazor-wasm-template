using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace Genocs.BlazorWasm.Template.Client.Shared;

public static class DialogServiceExtensions
{
    public static Task<IDialogReference> ShowModalAsync<TDialog>(this IDialogService dialogService, DialogParameters parameters)
        where TDialog : ComponentBase
    {
        var options = new DialogOptions { CloseButton = true, MaxWidth = MaxWidth.Medium, FullWidth = true, BackdropClick = true };

        return dialogService.ShowAsync<TDialog>(string.Empty, parameters, options);
    }
}