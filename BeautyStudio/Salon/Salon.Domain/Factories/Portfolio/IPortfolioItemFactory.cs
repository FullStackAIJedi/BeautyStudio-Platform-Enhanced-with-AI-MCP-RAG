
namespace Salon.Domain.Factories.Portfolio
{
    using Salon.Domain.Models.Portfolio;
    using SharedKernel.Domain.Abstractions;

    public interface IPortfolioItemFactory : IFactory<PortfolioItem>
    {
        IPortfolioItemFactory WithEmployee(int employeeId);

        IPortfolioItemFactory WithService(int? serviceId);

        IPortfolioItemFactory WithTitle(string title);

        IPortfolioItemFactory WithDescription(string description);

        IPortfolioItemFactory WithLocation(int locationId);

        IPortfolioItemFactory WithImageUrl1(string imageUrl);

        IPortfolioItemFactory WithImageUrl2(string? imageUrl);

        IPortfolioItemFactory WithImageUrl3(string? imageUrl);

        IPortfolioItemFactory WithImageUrl4(string? imageUrl);

        IPortfolioItemFactory WithImageUrl5(string? imageUrl);

        IPortfolioItemFactory WithImageUrl6(string? imageUrl);

        IPortfolioItemFactory WithServiceDate(DateTime serviceDate);

        IPortfolioItemFactory WithTags(List<int> tagIds);
    }
}
