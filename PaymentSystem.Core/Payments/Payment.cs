namespace PaymentSystem.Core.Payments
{
    public class Payment
    {
        public long Id { get; set; }
        public decimal Amount { get; set; }
        public int CurrencyId { get; set; }
        public int StatusId { get; set; }
    }
}
