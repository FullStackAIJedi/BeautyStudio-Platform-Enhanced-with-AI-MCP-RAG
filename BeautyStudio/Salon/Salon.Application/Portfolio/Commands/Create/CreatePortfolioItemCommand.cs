namespace Salon.Application.Portfolio.Commands.Create
{ 
    using System;
    using System.Collections.Generic;

    using MediatR;

    using SharedKernel.Results;
 
    public class CreatePortfolioItemCommand 
        : IRequest<Result<CreatePortfolioItemOutputModel>>
    {
        public int ServiceId { get; set; }
        public int LocationId { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;

        public string ImageUrl1 { get; set; } = default!;
        public string? ImageUrl2 { get; set; }
        public string? ImageUrl3 { get; set; }
        public string? ImageUrl4 { get; set; }
        public string? ImageUrl5 { get; set; }
        public string? ImageUrl6 { get; set; }

        public DateTime ServiceDate { get; set; }
        public List<int> TagIds { get; set; } = new();
    }
}
