using BillingServiceDotnet.Models;
using System.Collections.Generic;

namespace BillingServiceDotnet.Database
{
    public static class FakeDatabase
    {
        // Listes statiques pour stocker les données
        public static List<Fee> Fees { get; set; } = new List<Fee>();
        public static List<Payment> Payments { get; set; } = new List<Payment>();
        public static List<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
