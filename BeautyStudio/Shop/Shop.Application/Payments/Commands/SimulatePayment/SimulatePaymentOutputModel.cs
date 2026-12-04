namespace Shop.Application.Payments.Commands.SimulatePayment
{
    public class SimulatePaymentOutputModel
    {
        public int PaymentId { get; set; }
        public int CartId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = default!;
        public DateTime? CompletedAt { get; set; }
    }
}
