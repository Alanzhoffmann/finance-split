using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace FinanceSplit.Client.Extensions;

public static class DialogServiceExtensions
{
    extension(IDialogService dialogService)
    {
        public async Task<T?> ShowDialogWithResultAsync<T, TDialog>(
            DialogParameters parameters,
            DialogOptions options
        )
            where TDialog : IComponent
        {
            var dialog = await dialogService.ShowAsync<TDialog>(parameters, options);
            var result = await dialog.Result;

            return result is not null && !result.Canceled && result.Data is T editedData
                ? editedData
                : default;
        }

        public async Task<bool> ShowGenericDeleteWarning(
            string title = "Warning",
            string message = "Deleting can not be undone!"
        )
        {
            bool? result = await dialogService.ShowMessageBoxAsync(
                title,
                message,
                yesText: "Delete!",
                cancelText: "Cancel"
            );

            return result == true;
        }
    }

    extension(IBrowserViewportService viewportService)
    {
        public async Task<bool> IsMobileViewportAsync() =>
            await viewportService.GetCurrentBreakpointAsync() < Breakpoint.Sm;
    }
}
