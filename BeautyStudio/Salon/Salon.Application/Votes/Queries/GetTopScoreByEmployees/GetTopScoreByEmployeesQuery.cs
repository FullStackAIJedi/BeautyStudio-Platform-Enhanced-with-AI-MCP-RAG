namespace Salon.Application.Votes.Queries.GetTopScoreByEmployees
{ 
    using MediatR;
    using Salon.Application.Votes.Queries.Common;
    using SharedKernel.Results;
    using System.Collections.Generic;

    public class GetTopScoreByEmployeesQuery : IRequest<Result<IEnumerable<TopEmployeeScoreOutputModel>>>
    {
        public int Take { get; set; } = 10;
    }
}
