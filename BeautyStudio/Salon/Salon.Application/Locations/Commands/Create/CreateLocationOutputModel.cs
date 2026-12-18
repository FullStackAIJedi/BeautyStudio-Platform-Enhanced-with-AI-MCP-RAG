namespace Salon.Application.Locations.Commands.Create
{ 
    public class CreateLocationOutputModel
    {
        public CreateLocationOutputModel(int locationId) 
            => LocationId = locationId;
        public int LocationId { get; }
    }
}
