namespace BillingServiceDotnet.DTOs
{
    public class GetStudentFinancialStatusResponse
    {
        public string StudentId { get; set; }
        public double TotalFees { get; set; }
        public double TotalPaid { get; set; }
        public double Remaining { get; set; }
    }
}
