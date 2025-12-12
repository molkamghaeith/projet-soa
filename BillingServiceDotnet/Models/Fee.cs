namespace BillingServiceDotnet.Models
{
    public class Fee
    {
        public string Id { get; set; }
        public string Label { get; set; } // Inscription, Semestre, Pénalité...
        public double Amount { get; set; }
    }
}
