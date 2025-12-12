using BillingServiceDotnet.DTOs;
using BillingServiceDotnet.Models;
using BillingServiceDotnet.Database;
using BillingServiceDotnet.Utils;
using System;
using System.Linq;

namespace BillingServiceDotnet.Services
{
    public class BillingService : IBillingService
    {
        public BillingService()
        {
            // Plus besoin de FakeDatabase.Instance
        }

        public GetAllFeesResponse GetAllFees(GetAllFeesRequest request)
        {
            return new GetAllFeesResponse
            {
                Fees = FakeDatabase.Fees
            };
        }

        public GetStudentFinancialStatusResponse GetStudentFinancialStatus(GetStudentFinancialStatusRequest request)
        {
            var studentPayments = FakeDatabase.Payments
                .Where(p => p.StudentId == request.StudentId)
                .ToList();

            var totalFees = FakeDatabase.Fees.Sum(f => f.Amount);
            var totalPaid = studentPayments.Sum(p => p.Amount);

            return new GetStudentFinancialStatusResponse
            {
                StudentId = request.StudentId,
                TotalFees = totalFees,
                TotalPaid = totalPaid,
                Remaining = totalFees - totalPaid
            };
        }

        public RegisterPaymentResponse RegisterPayment(RegisterPaymentRequest request)
        {
            var payment = new Payment
            {
                Id = Guid.NewGuid().ToString(),
                StudentId = request.StudentId,
                Amount = request.Amount,
                Date = DateTime.Now
            };

            FakeDatabase.Payments.Add(payment);

            return new RegisterPaymentResponse
            {
                Success = true,
                Message = "Paiement enregistré avec succès."
            };
        }

        public GenerateInvoiceResponse GenerateInvoice(GenerateInvoiceRequest request)
        {
            var invoice = InvoiceGenerator.Generate(request.StudentId, 0, "Facture exemple"); // Tu peux adapter le montant et description
            FakeDatabase.Invoices.Add(invoice);

            return new GenerateInvoiceResponse
            {
                Invoice = invoice,
                Success = true
            };
        }
    }
}
