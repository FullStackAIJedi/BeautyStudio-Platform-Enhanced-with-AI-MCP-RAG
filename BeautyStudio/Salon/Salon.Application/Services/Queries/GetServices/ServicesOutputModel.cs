namespace Salon.Application.Services.Queries.GetServices
{

    public class ServicesOutputModel
    {
        public ServicesOutputModel(
            IEnumerable<ServiceOutputModel> data,
            int page,
            int pageSize,
            bool hasNextPage)
        {
            Data = data;
            Page = page;
            PageSize = pageSize;
            HasNextPage = hasNextPage;
        }

        public IEnumerable<ServiceOutputModel> Data { get; }
        public int Page { get; }
        public int PageSize { get; }
        public bool HasNextPage { get; }
    }

    public class ServiceOutputModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = default!; 
        public bool IsAvailable { get; set; }

        //LocationService
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; } 

        //Location
        public int LocationId { get; set; }
        public string LocationName { get; set; } = default!;
        public string LocationAddress { get; set; } = default!;
        public string LocationCity { get; set; } = default!;
        public string LocationCountry { get; set; } = default!;
        public string LocationPhone { get; set; } = default!;
        public string LocationTimeZone { get; set; } = default!;
        public string LocationWorkingHours { get; set; } = default!;
        public bool LocationIsAvailable { get; set; }
        public DateTime LocationCreatedAt { get; set; }
        public DateTime? LocationUpdatedAt { get; set; }
    } 
}
