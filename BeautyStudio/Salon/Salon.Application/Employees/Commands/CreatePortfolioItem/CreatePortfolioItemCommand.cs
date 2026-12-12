
namespace Salon.Application.Employees.Commands.CreatePortfolioItem
{
    using System;
    using System.Collections.Generic;

    using MediatR;
    using SharedKernel.Results;

    public class CreatePortfolioItemCommand : IRequest<Result<int>>
    {
        public CreatePortfolioItemCommand(
            int employeeId,
            int? serviceId,
            string title,
            string description,
            int locationId,
            string imageUrl1,
            string? imageUrl2,
            string? imageUrl3,
            string? imageUrl4,
            string? imageUrl5,
            string? imageUrl6,
            DateTime serviceDate,
            List<int>? tagIds = null)
        {
            EmployeeId = employeeId;
            ServiceId = serviceId;
            Title = title;
            Description = description;
            LocationId = locationId;
            ImageUrl1 = imageUrl1;
            ImageUrl2 = imageUrl2;
            ImageUrl3 = imageUrl3;
            ImageUrl4 = imageUrl4;
            ImageUrl5 = imageUrl5;
            ImageUrl6 = imageUrl6;
            ServiceDate = serviceDate;
            TagIds = tagIds ?? new List<int>();
        }

        public int EmployeeId { get; }
        public int? ServiceId { get; }
        public string Title { get; }
        public string Description { get; }
        public int LocationId { get; }

        public string ImageUrl1 { get; }
        public string? ImageUrl2 { get; }
        public string? ImageUrl3 { get; }
        public string? ImageUrl4 { get; }
        public string? ImageUrl5 { get; }
        public string? ImageUrl6 { get; }

        public DateTime ServiceDate { get; }
        public List<int> TagIds { get; }
    }
}
