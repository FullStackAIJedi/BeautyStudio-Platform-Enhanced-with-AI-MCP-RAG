namespace Shop.Application.Payments
{ 
    using SharedKernel.Results;
    using Shop.Domain.Models.Payments;

    public interface IPaymentRepository
    {
        Task<Result<Payment>> Find(int id, CancellationToken cancellationToken = default);
        Task<Result<Payment>> FindByIdempotencyKey(string idempotencyKey, CancellationToken cancellationToken = default);
        Task<Result> Save(Payment payment, CancellationToken cancellationToken = default);
        Task<Result<IEnumerable<Payment>>> GetByUser(int userId, int skip, int take, CancellationToken cancellationToken = default);
        Task<Result<int>> TotalByUser(int userId, CancellationToken cancellationToken = default);
    }
}
