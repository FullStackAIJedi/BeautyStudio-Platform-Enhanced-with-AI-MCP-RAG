namespace Salon.Domain.Factories.Portfolio
{
    using Salon.Domain.Models.Portfolio;

    public class PortfolioItemFactory : IPortfolioItemFactory
    {
        private int employeeId;
        private int? serviceId;
        private string title = default!;
        private string description = default!;
        private int locationId;
        private string imageUrl1 = default!;
        private string? imageUrl2;
        private string? imageUrl3;
        private string? imageUrl4;
        private string? imageUrl5;
        private string? imageUrl6;
        private DateTime serviceDate;
        private List<int> tagIds = new();

        public IPortfolioItemFactory WithEmployee(int employeeId)
        {
            this.employeeId = employeeId;
            return this;
        }

        public IPortfolioItemFactory WithService(int? serviceId)
        {
            this.serviceId = serviceId;
            return this;
        }

        public IPortfolioItemFactory WithTitle(string title)
        {
            this.title = title;
            return this;
        }

        public IPortfolioItemFactory WithDescription(string description)
        {
            this.description = description;
            return this;
        }

        public IPortfolioItemFactory WithLocation(int locationId)
        {
            this.locationId = locationId;
            return this;
        }

        public IPortfolioItemFactory WithImageUrl1(string imageUrl)
        {
            this.imageUrl1 = imageUrl;
            return this;
        }

        public IPortfolioItemFactory WithImageUrl2(string? imageUrl)
        {
            this.imageUrl2 = imageUrl;
            return this;
        }

        public IPortfolioItemFactory WithImageUrl3(string? imageUrl)
        {
            this.imageUrl3 = imageUrl;
            return this;
        }

        public IPortfolioItemFactory WithImageUrl4(string? imageUrl)
        {
            this.imageUrl4 = imageUrl;
            return this;
        }

        public IPortfolioItemFactory WithImageUrl5(string? imageUrl)
        {
            this.imageUrl5 = imageUrl;
            return this;
        }

        public IPortfolioItemFactory WithImageUrl6(string? imageUrl)
        {
            this.imageUrl6 = imageUrl;
            return this;
        }

        public IPortfolioItemFactory WithServiceDate(DateTime serviceDate)
        {
            this.serviceDate = serviceDate;
            return this;
        }

        public IPortfolioItemFactory WithTags(List<int> tagIds)
        {
            this.tagIds = tagIds;
            return this;
        }

        public PortfolioItem Build()
        {
            var item = new PortfolioItem(
                this.employeeId,
                this.serviceId,
                this.title,
                this.description,
                this.locationId,
                this.imageUrl1,
                this.imageUrl2,
                this.imageUrl3,
                this.imageUrl4,
                this.imageUrl5,
                this.imageUrl6,
                this.serviceDate);

            foreach (var tagId in this.tagIds)
            {
                item.AddTag(tagId);
            }

            return item;
        }
    }
}
