using Academy.Data;
using Academy.Services;
using Microsoft.AspNetCore.Components;

namespace Academy.Components.Pages
{
    public partial class Groups : ComponentBase
    {
        [Inject]
        private AcademyServices _AcademyService { get; set; } = default!;

        private List<Data.Group>? _groupList; 
        private string? _currentSortColumn = null;
        private bool _isAscending = true;
        private int _currentPage = 1; // Начинаем с первой страницы
        private int _totalCount;
        private string _searchTerm = "";

        private int TotalPages => (int)Math.Ceiling(_totalCount / (double)10);

        protected override async Task OnInitializedAsync()
        {
            await LoadGroups();
        }

        private async Task PerformSearch()
        {
            _currentPage = 1;
            await LoadGroups();
        }
        private async Task SortBy(string columnName)
        {
            if (_currentSortColumn == columnName)
            {
                _isAscending = !_isAscending;
            }
            else
            {
                _currentSortColumn = columnName;
                _isAscending = true;
            }
            await LoadGroups();
        }
        private async Task LoadGroups()
        {
            (List<Data.Group> Groups, int TotalCount) result = await _AcademyService.GetGroupsAsync(
                searchTerm: _searchTerm,
                sortColumn: _currentSortColumn,
                isAscending: _isAscending,
                page: _currentPage,
                pageSize: 10);

            _groupList = result.Groups;
            _totalCount = result.TotalCount;
        }
        private async Task HandlePageChanged(int newPage)
        {
            if (newPage > 0 && newPage <= TotalPages)
            {
                _currentPage = newPage;
                await LoadGroups();
            }
        }
    }
}