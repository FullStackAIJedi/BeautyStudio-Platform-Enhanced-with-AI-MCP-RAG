namespace Salon.Application.Admin.Queries.Reports
{ 
    using MediatR;
    using SharedKernel.Results;
    using System;

    public class GetSalonReportsQuery : IRequest<Result<GetSalonReportsOutputModel>>
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
