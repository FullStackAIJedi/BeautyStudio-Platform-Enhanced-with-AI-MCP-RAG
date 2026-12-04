namespace Salon.Application.Votes.Queries.GetTopScoreByServices
{ 
    using MediatR;
    using Salon.Application.Votes.Queries.Common;
    using SharedKernel.Results;
    using System.Collections.Generic;

    public class GetTopScoreByServicesQuery : IRequest<Result<IEnumerable<TopServiceScoreOutputModel>>>
    {
        public int Take { get; set; } = 10;
    }
}
