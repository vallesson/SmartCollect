using Refit;
using Sotels.SmartCollect.PaymentService.Models;

namespace Sotels.SmartCollect.PaymentService.Interfaces
{
    public interface IGateway
    {
        
        [Headers("environnment:production")]
        [Post("/api/Transactionsts/Payment")]
        Task<OperationResultModel> TransactionCinetPay([Header("x-apikey")] string apikey, [Header("x-merchantId")] string merchantid, Models.RabbitMq.IntentModel intentModel);

        [Headers("environnment:production")]
        [Get("/api/Transaction/Payment/{id}")]
        Task<Models.VerificationModelPaiement> VerificationPaiment([Header("x-apikey")] string apikey, [Header("x-merchantId")] string merchantid, string id);


        [Headers("environnment:production")]
        [Post("/api/PayOut/Transfer")]
        Task<OperationResultModel> PayOut([Header("x-apikey")] string apikey, [Header("x-merchantId")] string merchantid, Models.PayOutMd intentModel);
    }
}
