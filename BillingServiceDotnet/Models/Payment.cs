namespace BillingServiceDotnet.Models
{
    public class Payment
    {
        public string Id { get; set; }
        public string StudentId { get; set; }
        public double Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
