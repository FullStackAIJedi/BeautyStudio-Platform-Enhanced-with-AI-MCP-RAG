namespace Shop.Domain.Factories.Payments
{
    using Shop.Domain.Models.Payments;

    public interface IPaymentFactory
    {
        IPaymentFactory WithCartId(int cartId);
        IPaymentFactory WithAmount(decimal amount);
        IPaymentFactory WithIdempotencyKey(string idempotencyKey);

        Payment Build();
    }
}