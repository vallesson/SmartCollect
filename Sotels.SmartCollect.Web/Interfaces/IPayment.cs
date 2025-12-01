using Refit;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Dashboard;
using Sotels.SmartCollect.Web.Models.Members;
using Sotels.SmartCollect.Web.Models.Reversal;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface IPayment
    {
        //*** Reversement
        [Post("/api/Transaction/ConfirmeReversal")]
        Task<StandardResultModel> ConfirmeReversal(Models.Reversal.RejetReversalMd reversalRequestMd);
        
        [Post("/api/Transaction/RejectReversal")]
        Task<StandardResultModel> RejectReversal(Models.Reversal.RejetReversalMd reversalRequestMd);
        
        [Post("/api/Transaction/CreateReverslRequest")]
        Task<StandardResultModel> CreateReverslRequest(Models.Reversal.CreateReversalRequestMd reversalRequestMd);

        [Post("/api/Transaction/UpdateReverslRequest")]
        Task<StandardResultModel> UpdateReverslRequest(Models.Reversal.ReversalEditMd reversalRequestMd);
        
        [Post("/api/Transaction/PayerAdherent")]
        Task<StandardResultModel> PayerAdherent(Models.Reversal.ReversalEditMd reversalRequestMd);

        [Post("/api/Transaction/SearchTransaction")]
        Task<List<TransactionSearchMd>> SearchTransaction(Models.SearchModel searchModel);

        [Post("/api/Transaction/SearchReversal")]
        Task<List<ReversalRequestMd>> SearchReversal(Models.SearchModel searchModel);

        [Get("/api/Transaction/TransactByCollectors")]
        Task<List<TransactByCollector>> TransactByCollectors();
        
        [Get("/api/Transaction/GetListReversal")]
        Task<List<ReversalRequestMd>> GetListReversal();
        
        [Get("/api/Transaction/GetReversalNumber/{activityId}")]
        Task<int> GetReversalNumber(Guid activityId);
        
        [Get("/api/Transaction/GetSingleReversal/{id}")]
        Task<ReversalRequestMd> GetSingleReversal(Guid id);
        
        [Get("/api/Transaction/IsLastReversalCompleted/{activityId}")]
        Task<bool> IsLastReversalCompleted(Guid activityId);
        
        
        [Get("/api/Transaction/GetMembersWithoutReversal/{activityId}")]
        Task<List<Member>> GetMembersWithoutReversal(Guid activityId);
        
        [Get("/api/Transaction/GetActivityPayByMember/{activityId}")]
        Task<List<MemberPaymentSummaryDto>> GetActivityPayByMember(Guid activityId);
        
        [Get("/api/Transaction/CollectorTransByProvider/{collectorid}")]
        Task<List<TransactByCollector>> CollectorTransByProvider(Guid collectorid);
        
        [Get("/api/Transaction/CollectorTransByZones/{collectorid}")]
        Task<List<TransactByCollector>> CollectorTransByZones(Guid collectorid);
        
        [Get("/api/Transaction/GlobalTransByZone")]
        Task<List<TransactByCollector>> GlobalTransByZone();
        
        [Get("/api/Transaction/TransactByProvider")]
        Task<TransactByProvider> TransactByProvider();

        [Get("/api/Transaction/GetTotalAmountSuccess")]
        Task<decimal> GetTotalAmountSuccess();

        [Get("/api/Transaction/GetTotalAmountSuccessByCollector/{collectorid}")]
        Task<decimal> GetTotalAmountSuccessByCollector(Guid collectorid);

        [Get("/api/Transaction/GetTotalAmountCommissionByCollector/{collectorid}")]
        Task<decimal> GetTotalAmountCommissionByCollector(Guid collectorid);

        [Get("/api/Transaction/GetTotalAmountCommission")]
        Task<decimal> GetTotalAmountCommission();
        
        [Get("/api/Transaction/GetTotalAmountReversal")]
        Task<decimal> GetTotalAmountReversal();
        
        [Get("/api/Transaction/GetTransactionByCollectcycle/{id}")]
        Task<List<TransactionSearchMd>> GetTransactionByCollectcycle(Guid id);

        //*************** Setting GateWay
        [Get("/api/SettingApiPayement/GetSettingApiPayement")]
        Task<List<SettingApiPaymentMd>> GetSettingApiPayement();

        [Get("/api/SettingApiPayement/GetsingleListSetting/{code}")]
        Task<SettingApiPaymentMd> GetsingleListSetting(Guid code);

        [Post("/api/SettingApiPayement/CreateSetting")]
        Task<StandardResultModel> CreateSetting(SettingApiPaymentMd settingApiPaymentMd);

        [Put("/api/SettingApiPayement/UpdateSetting")]
        Task<StandardResultModel> UpdateSetting(SettingApiPaymentMd settingApiPaymentMd);
    }
}
