namespace Salon.Application.Services.Commands.Create
{
    public class CreateServiceOutputModel
    {
        public CreateServiceOutputModel(int serviceId) 
            => ServiceId = serviceId;
        public int ServiceId { get; }
    }
}
