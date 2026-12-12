namespace Salon.Application.Employees.Commands.UpdatePortfolioItem
{
    using System;
    using MediatR;

    using SharedKernel.Results;

    public class UpdatePortfolioItemCommand : IRequest<Result>
    {
        public UpdatePortfolioItemCommand(
            int employeeId,
            int id,
            string? title = null,
            string? description = null,
            int? serviceId = null,
            int? locationId = null,
            string? imageUrl1 = null,
            string? imageUrl2 = null,
            string? imageUrl3 = null,
            string? imageUrl4 = null,
            string? imageUrl5 = null,
            string? imageUrl6 = null,
            DateTime? serviceDate = null)
        {
            EmployeeId = employeeId;
            Id = id;
            Title = title;
            Description = description;
            ServiceId = serviceId;
            LocationId = locationId;
            ImageUrl1 = imageUrl1;
            ImageUrl2 = imageUrl2;
            ImageUrl3 = imageUrl3;
            ImageUrl4 = imageUrl4;
            ImageUrl5 = imageUrl5;
            ImageUrl6 = imageUrl6;
            ServiceDate = serviceDate;
        }

        public int EmployeeId { get; }
        public int Id { get; }

        public string? Title { get; }
        public string? Description { get; }

        public int? ServiceId { get; }
        public int? LocationId { get; }

        public string? ImageUrl1 { get; }
        public string? ImageUrl2 { get; }
        public string? ImageUrl3 { get; }
        public string? ImageUrl4 { get; }
        public string? ImageUrl5 { get; }
        public string? ImageUrl6 { get; }

        public DateTime? ServiceDate { get; }
    }
}
