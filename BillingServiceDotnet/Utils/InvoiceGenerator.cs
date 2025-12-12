using System;
using System.Text;
using BillingServiceDotnet.Models;

namespace BillingServiceDotnet.Utils
{
    public static class InvoiceGenerator
    {
        public static Invoice Generate(string studentId, double amount, string description)
        {
            return new Invoice
            {
                Id = Guid.NewGuid().ToString(),
                StudentId = studentId,
                Amount = amount,
                Description = description,
                Date = DateTime.UtcNow,
                Content = GenerateInvoiceText(studentId, amount, description)
            };
        }

        private static string GenerateInvoiceText(string studentId, double amount, string description)
        {
            var sb = new StringBuilder();

            sb.AppendLine("******** FACTURE UNIVERSITAIRE ********");
            sb.AppendLine($"Étudiant : {studentId}");
            sb.AppendLine($"Description : {description}");
            sb.AppendLine($"Montant : {amount} TND");
            sb.AppendLine($"Date : {DateTime.UtcNow:yyyy-MM-dd HH:mm}");
            sb.AppendLine("---------------------------------------");

            return sb.ToString();
        }
    }
}
