using Sotels.SmartCollect.PaymentService.Models;
using Sotels.SmartCollect.PaymentService.Models.Dashboard;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.PaymentService.Interfaces
{
    public interface ITransaction
    {
        Task<Models.ReversalRequestMd> GetSingleReversal(Guid id);
        Task<List<Models.ReversalRequestMd>> GetListReversal();
        Task<List<Member>> GetMembersWithoutReversal(Guid activityId);
        Task<StandardResult> ChangeTransactionStatut(List<Db.Transaction> transactions);
        Task<List<Db.Transaction>> GetTransactionPendingByDelai();
        Task<StandardResult> TeleversTransactions(List<TransactionModel> transaction);
        Task<List<TransactionSearchMd>> SearchTransaction(Models.SearchModel searchModel);
        Task<List<ReversalRequestMd>> SearchReversal(Models.SearchModel searchModel);
        Task<List<TransactionSearchMd>> MemberTransactions(Models.SearchModel searchModel);
        Task<StandardResult> PostTransaction(TransactionModel transaction);
        Task<StandardResult> CreateReverslRequest(CreateReversalRequestMd reversalRequestMd);
        Task<StandardResult> UpdateReverslRequest(ReversalEditMd reversalRequestMd);
        Task<StandardResult> PayerAdherent(ReversalEditMd reversalRequestMd);
        Task<StandardResult> RejectReversal(RejetReversalMd reversalRequestMd);
        Task<StandardResult> ConfirmeReversal(RejetReversalMd reversalRequestMd);
        Task<Activity> GetSingleActivity(Guid activityid);
        Task<CollectResultModel> UpdateActivity(Activity activity);
        Task<TransactionModel> GetTransaction(string id);
        Task<List<MemberPaymentSummaryDto>> GetActivityPayByMember(Guid activityId);
        Task<List<TransactionSearchMd>> GetTransactionByCollectcycle(Guid id);
        Task<List<TransactByCollector>> TransactByCollectors();
        Task<List<TransactByCollector>> CollectorTransByProvider(Guid collectorid);
        Task<List<TransactByCollector>> CollectorTransByZones(Guid collectorid);
        Task<List<TransactByCollector>> GlobalTransByZone();
        Task<TransactByProvider> TransactByProvider();
        Task<decimal> GetTotalAmountSuccess();
        Task<decimal> GetTotalAmountSuccessByCollector(Guid collectorid);
        Task<decimal> GetTotalAmountCommissionByCollector(Guid collectorid);
        Task<int> GetReversalNumber(Guid activityId);
        Task<decimal> GetTotalAmountCommission();
        Task<decimal> GetTotalAmountReversal();
        Task<bool> IsLastReversalCompleted(Guid activityId);
    }
}
