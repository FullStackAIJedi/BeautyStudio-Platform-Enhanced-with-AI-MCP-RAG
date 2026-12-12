namespace Salon.Application.Portfolio.Commands.Create
{ 
    public class CreatePortfolioItemOutputModel
    {
        public CreatePortfolioItemOutputModel(int portfolioItemId) 
            => PortfolioItemId = portfolioItemId;
        public int PortfolioItemId { get; }
    }
}
