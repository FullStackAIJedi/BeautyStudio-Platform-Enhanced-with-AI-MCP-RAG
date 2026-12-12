namespace Salon.Application.Employees.Queries.GetEmployeeSkillsById
{ 
    public class EmployeeSkillsByIdOutputModel
    {
        public EmployeeSkillsByIdOutputModel(
            IEnumerable<EmployeeSkillDto> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<EmployeeSkillDto> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }
}
