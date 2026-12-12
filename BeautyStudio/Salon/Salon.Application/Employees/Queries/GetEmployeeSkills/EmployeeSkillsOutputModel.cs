namespace Salon.Application.Employees.Queries.GetEmployeeSkills
{
    using System.Collections.Generic;

    public class EmployeeSkillsOutputModel
    {
        public EmployeeSkillsOutputModel(
            IEnumerable<EmployeeSkillOutputModel> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<EmployeeSkillOutputModel> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }

    public class EmployeeSkillOutputModel
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int EmployeeId { get; set; }
        public string SkillName { get; set; } = default!;
        public int SkillLevel { get; set; }
    }
}
