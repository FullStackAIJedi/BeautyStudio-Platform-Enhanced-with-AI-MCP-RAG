namespace Salon.Application.Employees.Queries.GetEmployeePortfolio
{
    using Salon.Domain.Models.Portfolio;

    public class PortfolioItemsPage
    {
        public PortfolioItemsPage(
            IReadOnlyCollection<PortfolioItem> data,
            bool hasNextPage)
        {
            this.Data = data;
            this.HasNextPage = hasNextPage;
        }

        public IReadOnlyCollection<PortfolioItem> Data { get; }

        public bool HasNextPage { get; }
    }
}
