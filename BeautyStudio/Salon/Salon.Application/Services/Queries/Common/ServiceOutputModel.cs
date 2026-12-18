namespace Salon.Application.Services.Queries.Common
{
    using AutoMapper;

    using Salon.Application.Common.Mapping;
    using Salon.Domain.Models.Services;

    public class ServiceOutputModel : IMapFrom<Service>
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; } 
        public string CategoryName { get; set; } = default!;
        public string CategoryDescription { get; set; } = default!;

        public virtual void Mapping(Profile mapper)
            => mapper.CreateMap<Service, ServiceOutputModel>()
                .ForMember(
                    d => d.CategoryName,
                    cfg => cfg.MapFrom(s => s.Category.Name))
                .ForMember(
                    d => d.CategoryDescription,
                    cfg => cfg.MapFrom(s => s.Category.Description));
    }
}
