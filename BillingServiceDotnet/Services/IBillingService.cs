using BillingServiceDotnet.DTOs;
using System.ServiceModel;
using System.Threading.Tasks;

namespace BillingServiceDotnet.Services
{
    [ServiceContract]
    public interface IBillingService
    {
        [OperationContract]
        GetAllFeesResponse GetAllFees(GetAllFeesRequest request);

        [OperationContract]
        GetStudentFinancialStatusResponse GetStudentFinancialStatus(GetStudentFinancialStatusRequest request);

        [OperationContract]
        RegisterPaymentResponse RegisterPayment(RegisterPaymentRequest request);

        [OperationContract]
        GenerateInvoiceResponse GenerateInvoice(GenerateInvoiceRequest request);
    }
}
