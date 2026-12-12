namespace Salon.Domain.Models.Portfolio
{ 
    using Salon.Domain.Exceptions;

    using SharedKernel.Domain.Abstractions;
    using SharedKernel.Models;

    public class PortfolioItem : Entity<int>, IAggregateRoot
    {
        private readonly HashSet<PortfolioVote> votes;
        private readonly HashSet<int> tagIds;

        internal PortfolioItem(
            int employeeId,
            int? serviceId,
            string title,
            string description,
            int locationId,
            string imageUrl1,
            string? imageUrl2,
            string? imageUrl3,
            string? imageUrl4,
            string? imageUrl5,
            string? imageUrl6,
            DateTime serviceDate)
        {
            this.Validate(title, description, imageUrl1);

            this.EmployeeId = employeeId;
            this.ServiceId = serviceId;
            this.Title = title;
            this.Description = description;
            this.LocationId = locationId;
            this.ImageUrl1 = imageUrl1;
            this.ImageUrl2 = imageUrl2;
            this.ImageUrl3 = imageUrl3;
            this.ImageUrl4 = imageUrl4;
            this.ImageUrl5 = imageUrl5;
            this.ImageUrl6 = imageUrl6;
             
            this.ServiceDate = serviceDate;
            this.IsPublished = true;
            this.IsFeatured = false;
            this.PositiveVotes = 0;
            this.NegativeVotes = 0;

            this.votes = new HashSet<PortfolioVote>();
            this.tagIds = new HashSet<int>();
        }

        private PortfolioItem()
        {
            this.Title = default!;
            this.Description = default!;
            this.ImageUrl1 = default!; 
            this.votes = new HashSet<PortfolioVote>();
            this.tagIds = new HashSet<int>();
        }

        public int EmployeeId { get; private set; }
        public int? ServiceId { get; private set; }
        public string Title { get; private set; }
        public string Description { get; private set; }
        public int LocationId { get; private set; }
        public string ImageUrl1 { get; private set; }
        public string? ImageUrl2 { get; private set; }
        public string? ImageUrl3 { get; private set; }
        public string? ImageUrl4 { get; private set; }
        public string? ImageUrl5 { get; private set; }
        public string? ImageUrl6 { get; private set; }
        public DateTime ServiceDate { get; private set; }
        public bool IsPublished { get; private set; }
        public bool IsFeatured { get; private set; }
        public int PositiveVotes { get; private set; }
        public int NegativeVotes { get; private set; }

        public IReadOnlyCollection<PortfolioVote> Votes => this.votes.ToList().AsReadOnly();
        public IReadOnlyCollection<int> TagIds => this.tagIds.ToList().AsReadOnly();

        public void Update(
            string? title = null,
            string? description = null,
            int? serviceId = null,
            int? locationId = null,
            string? imageUrl1 = null,
            string? imageUrl2 = null,
            string? imageUrl3 = null,
            string? imageUrl4 = null,
            string? imageUrl5 = null,
            string? imageUrl6 = null,
            DateTime? serviceDate = null)
        {
            if (title is not null)
            {
                Guard.ForStringLength<InvalidPortfolioException>(
                    title,
                    ModelConstants.Portfolio.MinTitleLength,
                    ModelConstants.Portfolio.MaxTitleLength,
                    nameof(this.Title));

                this.Title = title;
            }

            if (description is not null)
            {
                Guard.ForStringLength<InvalidPortfolioException>(
                    description,
                    0,
                    ModelConstants.Portfolio.MaxDescriptionLength,
                    nameof(this.Description));

                this.Description = description;
            }

            if (imageUrl1 is not null)
            {
                Guard.AgainstEmptyString<InvalidPortfolioException>(
                    imageUrl1,
                    nameof(this.ImageUrl1));

                this.ImageUrl1 = imageUrl1;
            }

            if (imageUrl2 is not null)
                this.ImageUrl2 = imageUrl2;

            if (imageUrl3 is not null)
                this.ImageUrl3 = imageUrl3;

            if (imageUrl4 is not null)
                this.ImageUrl4 = imageUrl4;

            if (imageUrl5 is not null)
                this.ImageUrl5 = imageUrl5;

            if (imageUrl6 is not null)
                this.ImageUrl6 = imageUrl6;

            if (serviceId.HasValue)
                this.ServiceId = serviceId;

            if (locationId.HasValue)
                this.LocationId = locationId.Value;

            if (serviceDate.HasValue)
                this.ServiceDate = serviceDate.Value;
        }

        public void ApplyVote(int userId, int vote)
        {
            if (vote != 1 && vote != -1)
                throw new InvalidPortfolioException("Vote must be 1 or -1.");
             
            if (this.votes.Any(v => v.UserId == userId))
                throw new InvalidPortfolioException("User has already voted for this item.");

            var portfolioVote = new PortfolioVote(this.Id, userId, vote);
            this.votes.Add(portfolioVote);

            if (vote == 1) this.PositiveVotes++;
            else this.NegativeVotes++;

            this.AddEvent(new Events.PortfolioVoteCastEvent(this.Id, userId, vote));
        }

        public void AddTag(int tagId) => this.tagIds.Add(tagId);

        private void Validate(string title, string description, string imageUrl)
        {
            Guard.ForStringLength<InvalidPortfolioException>(
                title,
                ModelConstants.Portfolio.MinTitleLength,
                ModelConstants.Portfolio.MaxTitleLength,
                nameof(this.Title));

            Guard.ForStringLength<InvalidPortfolioException>(
                description,
                0,
                ModelConstants.Portfolio.MaxDescriptionLength,
                nameof(this.Description));

            Guard.AgainstEmptyString<InvalidPortfolioException>(imageUrl, nameof(this.ImageUrl1));
        }
    }
}
