using BillingServiceDotnet.Models;

namespace BillingServiceDotnet.DTOs
{
    public class GenerateInvoiceResponse
    {
        public Invoice Invoice { get; set; }
        public bool Success { get; set; }
    }
}
