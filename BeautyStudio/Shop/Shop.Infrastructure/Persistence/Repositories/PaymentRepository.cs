namespace Shop.Infrastructure.Persistence.Repositories
{
     
    using Microsoft.EntityFrameworkCore;
    using SharedKernel.Results;
    using Shop.Application.Payments;
    using Shop.Domain.Models.Payments;

    internal class PaymentRepository : IPaymentRepository
    {
        private readonly ShopDbContext db; 
        public PaymentRepository(ShopDbContext db) => this.db = db;

        public async Task<Result<Payment>> Find(int id, CancellationToken cancellationToken = default)
        {
            var payment = await this.db.Payments.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
            return payment is null
                ? Result<Payment>.Failure(Error.NotFound("Payment.NotFound", "Payment not found."))
                : Result<Payment>.Success(payment);
        }

        public async Task<Result<Payment>> FindByIdempotencyKey(string idempotencyKey, CancellationToken cancellationToken = default)
        {
            var payment = await this.db.Payments.FirstOrDefaultAsync(p => p.IdempotencyKey == idempotencyKey, cancellationToken);
            return payment is null
                ? Result<Payment>.Failure(Error.NotFound("Payment.NotFound", "Payment with this idempotency key not found."))
                : Result<Payment>.Success(payment);
        }

        public async Task<Result> Save(Payment payment, CancellationToken cancellationToken = default)
        {
            this.db.Payments.Update(payment);
            await this.db.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        public async Task<Result<IEnumerable<Payment>>> GetByUser(int userId, int skip, int take, CancellationToken cancellationToken = default)
        {
            var payments = await this.db.Payments
                .Join(this.db.Carts, p => p.CartId, c => c.Id, (p, c) => new { Payment = p, Cart = c })
                .Where(x => x.Cart.UserId == userId)
                .OrderByDescending(x => x.Payment.CreatedAt)
                .Skip(skip).Take(take)
                .Select(x => x.Payment)
                .ToListAsync(cancellationToken);

            return Result<IEnumerable<Payment>>.Success(payments);
        }

        public async Task<Result<int>> TotalByUser(int userId, CancellationToken cancellationToken = default)
        {
            var total = await this.db.Payments
                .Join(this.db.Carts, p => p.CartId, c => c.Id, (p, c) => new { p, c })
                .CountAsync(x => x.c.UserId == userId, cancellationToken);

            return Result<int>.Success(total);
        }
    }
}
