namespace Salon.Application.Portfolio.Commands.Create
{ 
    using MediatR;
    using SharedKernel.Results;
    using System;
    using System.Collections.Generic;

    public class CreatePortfolioItemCommand : IRequest<Result<CreatePortfolioItemOutputModel>>
    {
        public int ServiceId { get; set; }
        public int LocationId { get; set; }
        public string Title { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string ImageUrl { get; set; } = default!;
        public string? ThumbnailUrl { get; set; }
        public DateTime ServiceDate { get; set; }
        public List<int> TagIds { get; set; } = new();
    }
}
