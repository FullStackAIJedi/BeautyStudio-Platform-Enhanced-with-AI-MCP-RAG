namespace Salon.Application.Locations.Queries.Search
{ 
    public class SearchLocationsOutputModel
    {
        public SearchLocationsOutputModel(IEnumerable<LocationOutputModel> locations, int page, int totalPages)
        {
            Locations = locations;
            Page = page;
            TotalPages = totalPages;
        }

        public IEnumerable<LocationOutputModel> Locations { get; }
        public int Page { get; }
        public int TotalPages { get; }
    }

    public class LocationOutputModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string Address { get; set; } = default!;
        public bool IsAvailable { get; set; }
    }
}
