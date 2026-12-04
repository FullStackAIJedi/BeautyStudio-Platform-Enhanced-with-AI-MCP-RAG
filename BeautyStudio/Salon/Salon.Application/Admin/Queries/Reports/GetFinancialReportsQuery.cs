namespace Salon.Application.Admin.Queries.Reports
{ 
    using MediatR;
    using SharedKernel.Results;
    using System;

    public class GetFinancialReportsQuery : IRequest<Result<GetFinancialReportsOutputModel>>
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
