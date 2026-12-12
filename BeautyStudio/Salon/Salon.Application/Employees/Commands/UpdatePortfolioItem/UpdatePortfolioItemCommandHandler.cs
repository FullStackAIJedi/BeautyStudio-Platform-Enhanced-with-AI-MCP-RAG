namespace Salon.Application.Employees.Commands.UpdatePortfolioItem
{
    using System.Threading;
    using System.Threading.Tasks;

    using MediatR;

    using SharedKernel.Results;

    public class UpdatePortfolioItemCommandHandler
        : IRequestHandler<UpdatePortfolioItemCommand, Result>
    {
        private readonly IEmployeeRepository repository;

        public UpdatePortfolioItemCommandHandler(
            IEmployeeRepository repository)
        {
            this.repository = repository;
        }

        public async Task<Result> Handle(
            UpdatePortfolioItemCommand request,
            CancellationToken cancellationToken)
        {
            var itemResult = await repository
                .GetByIdAndEmployeeIdAsync(
                    request.Id,
                    request.EmployeeId,
                    cancellationToken);

            if (itemResult.IsFailure)
            {
                return Result.Failure(itemResult.Errors.ToArray());
            }

            var item = itemResult.Value;

            item.Update(
                title: request.Title,
                description: request.Description,
                serviceId: request.ServiceId,
                locationId: request.LocationId,
                imageUrl1: request.ImageUrl1,
                imageUrl2: request.ImageUrl2,
                imageUrl3: request.ImageUrl3,
                imageUrl4: request.ImageUrl4,
                imageUrl5: request.ImageUrl5,
                imageUrl6: request.ImageUrl6,
                serviceDate: request.ServiceDate);

            return await repository.UpdateAsync(
                item,
                cancellationToken);
        }
    }
}