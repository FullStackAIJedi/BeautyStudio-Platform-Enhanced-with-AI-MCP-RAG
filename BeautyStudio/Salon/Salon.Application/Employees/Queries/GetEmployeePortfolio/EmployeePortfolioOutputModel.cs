namespace Salon.Application.Employees.Queries.GetEmployeePortfolio
{
    using System;
    using System.Collections.Generic;

    public class EmployeePortfolioOutputModel
    {
        public EmployeePortfolioOutputModel(
            IEnumerable<PortfolioItemOutputModel> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<PortfolioItemOutputModel> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }

    public class PortfolioItemOutputModel
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int? ServiceId { get; set; }

        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;

        public int LocationId { get; set; }

        public string ImageUrl1 { get; set; } = default!;
        public string? ImageUrl2 { get; set; }
        public string? ImageUrl3 { get; set; }
        public string? ImageUrl4 { get; set; }
        public string? ImageUrl5 { get; set; }
        public string? ImageUrl6 { get; set; }

        public DateTime ServiceDate { get; set; }

        public bool IsPublished { get; set; }
        public bool IsFeatured { get; set; }

        public int PositiveVotes { get; set; }
        public int NegativeVotes { get; set; }

        public IEnumerable<int> TagIds { get; set; }
            = new List<int>();
    }
}
