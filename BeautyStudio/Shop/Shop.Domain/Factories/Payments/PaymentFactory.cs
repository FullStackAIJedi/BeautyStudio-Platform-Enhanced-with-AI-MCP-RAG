namespace Shop.Domain.Factories.Payments
{
    using Shop.Domain.Models.Payments;

    public class PaymentFactory : IPaymentFactory
    {
        private int cartId;
        private decimal amount;
        private string idempotencyKey = string.Empty;

        public IPaymentFactory WithCartId(int cartId)
        {
            this.cartId = cartId;
            return this;
        }

        public IPaymentFactory WithAmount(decimal amount)
        {
            this.amount = amount;
            return this;
        }

        public IPaymentFactory WithIdempotencyKey(string idempotencyKey)
        {
            this.idempotencyKey = idempotencyKey;
            return this;
        }

        public Payment Build()
        {
            return new Payment(
                this.cartId,
                this.amount,
                this.idempotencyKey);
        }
    }
}