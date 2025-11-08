using System.Linq.Expressions;
using Academy.Data;
using Bogus;
namespace Academy.Services
{
    public class AcademyServices
    {
        private readonly List<Student> _students = new();
        private readonly List<Group> _groups = new();

        public AcademyServices()
        {
            Faker<Student> studentFaker = new Faker<Student>("en");
            studentFaker.RuleFor(s => s.Id, f => f.IndexFaker + 1);
            studentFaker.RuleFor(s => s.FirstName, f => f.Name.FirstName());
            studentFaker.RuleFor(s => s.LastName, f => f.Name.LastName());
            studentFaker.RuleFor(s => s.EnrollmentDate, f => f.Date.Past());

            _students = studentFaker.Generate(100);

            Faker<Group> groupFaker = new Faker<Group>("en");
            groupFaker.RuleFor(g => g.Id, f => f.IndexFaker + 1);
            groupFaker.RuleFor(g => g.Name, f => $"{f.Commerce.Department()}-{f.Random.Int(10, 99)}");
            groupFaker.RuleFor(g => g.CreationDate, f => f.Date.Past(5));
            _groups = groupFaker.Generate(50);
        }
        public Task<(List<Group> Groups, int TotalCount)> GetGroupsAsync(string? searchTerm, string? sortColumn, bool isAscending, int page, int pageSize)
        {
            IQueryable<Group> query = _groups.AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where<Group>(g => g.Name != null && g.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }
            int totalCount = query.Count();
            if (sortColumn?.ToLower() == "name")
            {
                query = isAscending ? query.OrderBy(g => g.Name) : query.OrderByDescending(g => g.Name);
            }
            else
            {
                query = query.OrderBy(g => g.Id);
            }
            var pagedGroups = query.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            
            return Task.FromResult((pagedGroups, totalCount));
        }
        public Task<(List<Student> Students, int TotalCount)> GetStudentAsync(string? searchTerm, string? sortColumn, bool isAscending, int page, int pageSize)
        {
            IQueryable<Student> query = _students.AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where<Student>(s =>
                    (s.FirstName != null && s.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                    (s.LastName != null && s.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)));
            }
            int totalCount = query.Count();
            if (sortColumn?.ToLower() == "firstname")
            {
                query = isAscending ? query.OrderBy<Student, string?>(s => s.FirstName) : query.OrderByDescending<Student, string?>(s => s.FirstName);
            }
            else if (sortColumn?.ToLower() == "lastname")
            {
                query = isAscending ? query.OrderBy<Student, string?>(s => s.LastName) : query.OrderByDescending<Student, string?>(s => s.LastName);
            }
            else
            {
                query = query.OrderBy<Student, int>(s => s.Id);
            }
            List<Student> pagedStudent = query.Skip<Student>((page - 1) * pageSize).Take<Student>(pageSize).ToList<Student>();
            return Task.FromResult<(List<Student>, int)>((pagedStudent, totalCount));
        }
        
    }
}