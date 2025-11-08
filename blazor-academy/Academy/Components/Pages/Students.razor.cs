using System;

using Academy.Services;
using Academy.Data;
using Microsoft.AspNetCore.Components;

using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;


namespace Academy.Components.Pages
{
    public partial class Students : ComponentBase, IDisposable
    {
        
        [Inject]
        private AcademyServices _AcademyService { get; set; } = default!;

        private List<Student>? _studentList;
        private string? _currentSortColumn = null;
        private bool _isAcsending = true;
        private int _currentPage;
        private int _totalCount;
        private System.Timers.Timer? _debounceTimer;
        private string _searchTerm = "";
        
        private string SearchTerm
        {
            get => _searchTerm;
            set
            {
                _searchTerm = value;
                _debounceTimer?.Stop();
                _debounceTimer?.Start();
            }
        }
        
        
        private int totalPages => (int)Math.Ceiling(_totalCount / (double)10);//сколько странц 

        protected override async Task OnInitializedAsync()
        {
            _debounceTimer = new System.Timers.Timer(300);
            _debounceTimer.Elapsed += OnDebounceTimerElapsed;
            _debounceTimer.AutoReset = false; 
            await LoadStudents();
        }
        private async Task PerformSearch()
        {
            _currentPage = 1;
            await LoadStudents();
        }
        public async Task LoadStudents()
        {
            (List<Student> Students, int TotalCount) result = await _AcademyService.GetStudentAsync(
                searchTerm: _searchTerm,
                sortColumn: _currentSortColumn,
                isAscending: _isAcsending,
                page: _currentPage,
                pageSize: 10);
            _studentList = result.Students;
            _totalCount = result.TotalCount;

            await InvokeAsync(StateHasChanged);
        }
        private async void OnDebounceTimerElapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            _currentPage = 1;
            await LoadStudents();
        }
        private async Task SortBy(string? columnName)
        {
            if (_currentSortColumn == columnName)
            {
                _isAcsending = !_isAcsending;
            }
            else
            {
                _currentSortColumn = columnName;
                _isAcsending = true;
            }
            await LoadStudents();
        }
        private async Task HandlePageChanged(int newPage)
        {

            if (newPage > 0 && newPage <= totalPages)
            {
                _currentPage = newPage;
                await LoadStudents();
            }
        }
        public void Dispose()
        {
            _debounceTimer?.Dispose();
        }
    }
}