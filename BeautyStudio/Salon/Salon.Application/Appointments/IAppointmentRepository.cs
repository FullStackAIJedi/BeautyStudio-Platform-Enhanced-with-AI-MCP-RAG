namespace Salon.Application.Appointments
{ 
    using SharedKernel.Results;
    using SharedKernel.Models;
    using Salon.Domain.Models.Appointments;

    public interface IAppointmentRepository
    {
        Task<Result<Appointment>> Find(int id, CancellationToken cancellationToken = default);
        Task Save(Appointment appointment, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<TOutputModel>>> GetListings<TOutputModel>(Specification<Appointment> specification, int skip = 0, int take = int.MaxValue, CancellationToken cancellationToken = default);
        Task<Result<int>> Total(Specification<Appointment> specification, CancellationToken cancellationToken = default);
    }
}
