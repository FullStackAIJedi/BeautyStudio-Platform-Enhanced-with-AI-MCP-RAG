namespace Salon.Application.Employees.Commands.DeletePortfolioItem
{
    using MediatR;
    using SharedKernel.Results;

    public class DeletePortfolioItemCommand : IRequest<Result>
    {
        public DeletePortfolioItemCommand(
            int employeeId,
            int id)
        {
            EmployeeId = employeeId;
            Id = id;
        }

        public int EmployeeId { get; }
        public int Id { get; }
    }
}
