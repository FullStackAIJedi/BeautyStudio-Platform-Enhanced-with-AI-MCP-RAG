namespace Salon.Infrastructure.Persistence.Repositories
{
     
    namespace Salon.Infrastructure.Persistence.Repositories
    {
        using AutoMapper; 
        using global::Salon.Application.Appointments;
        using global::Salon.Domain.Models.Appointments;
        using global::Salon.Infrastructure.Persistence.Common;
        using Microsoft.EntityFrameworkCore;
        using Microsoft.Extensions.Logging;

        using SharedKernel.Models;
        using SharedKernel.Results;
        
        using System.Collections.Generic;
        using System.Linq;
        using System.Threading;
        using System.Threading.Tasks;

        internal class AppointmentRepository : DataRepository<SalonDbContext, Appointment>, IAppointmentRepository
        {
            private readonly IMapper mapper; 

            public AppointmentRepository(SalonDbContext db, IMapper mapper) : base(db)
                => this.mapper = mapper; 
            
            public async Task<Result<Appointment>> Find(int id, CancellationToken cancellationToken = default)
            {
                var appointment = await this.All().FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
                return appointment is null ? Result<Appointment>.Failure(Error.NotFound("Appointment.NotFound", "Appointment not found.")) : Result<Appointment>.Success(appointment);
            }

            public async Task Save(Appointment appointment, CancellationToken cancellationToken = default)
            {
                if (appointment.Id == 0) this.Data.Appointments.Add(appointment);
                else this.Data.Appointments.Update(appointment);
                await this.Data.SaveChangesAsync(cancellationToken);
            }

            public async Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Appointment> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default)
            {
                var listings = await this.mapper.ProjectTo<TOutputModel>(this.All().Where(specification)).Skip(skip).Take(take).ToListAsync(cancellationToken);
                return Result<IEnumerable<TOutputModel>>.Success(listings);
            }

            public async Task<Result<int>> Total(Specification<Appointment> specification, CancellationToken cancellationToken = default)
                => Result<int>.Success(await this.All().Where(specification).CountAsync(cancellationToken));
        }
    }
}
