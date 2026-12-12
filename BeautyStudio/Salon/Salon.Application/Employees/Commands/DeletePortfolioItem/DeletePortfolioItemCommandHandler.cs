namespace Salon.Application.Employees.Commands.DeletePortfolioItem
{
    using System.Threading;
    using System.Threading.Tasks;

    using MediatR;

    using SharedKernel.Results;

    public class DeletePortfolioItemCommandHandler
        : IRequestHandler<DeletePortfolioItemCommand, Result>
    {
        private readonly IEmployeeRepository repository; 
        public DeletePortfolioItemCommandHandler(
            IEmployeeRepository repository)
                => this.repository = repository;
        
        public async Task<Result> Handle(
            DeletePortfolioItemCommand request,
            CancellationToken cancellationToken)
        {
            var itemResult = await repository.GetByIdAndEmployeeIdAsync(
                request.Id,
                request.EmployeeId,
                cancellationToken);

            if (itemResult.IsFailure)
            {
                return Result.Failure(itemResult.Errors.ToArray());
            }

            var deleteResult = await repository.Delete(
                itemResult.Value,
                cancellationToken);

            if (deleteResult.IsFailure)
            {
                return Result.Failure(deleteResult.Errors.ToArray());
            }

            return Result.Success();
        }
    }
}