
using Microsoft.AspNetCore.Components;

namespace Academy.Components.Shared
{
    public partial class Pagination: ComponentBase
    {
        [Parameter]
        public int CurrentPage { get; set; }

        [Parameter]
        public int TotalPages { get; set; }

        [Parameter]
        public EventCallback<int> OnPageChanged { get; set; }// Делегат
        // в чем его осоебнность после того ка кродительский компонент выполнить работу дочернего
        // страничка html автоматически перересуеться !!! 
        private async Task OnPreviousClickAsync()
        {
            await OnPageChanged.InvokeAsync(CurrentPage - 1);//Запуск через делегат InvokeAsync
        }
        private async Task OnNextClickAsync()
        {
            await OnPageChanged.InvokeAsync(CurrentPage + 1);
        }
    }
}