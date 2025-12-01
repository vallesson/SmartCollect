using Refit;
using Sotels.SmartCollect.PaymentService.Models;

namespace Sotels.SmartCollect.PaymentService.Interfaces
{
    public interface ICollectors
    {
        [Post("/api/Collector/UpdateCommissionMultipl")]
        Task<CollectResultModel> UpdateCommissionMultipl(List<Collector> collect);

        [Post("/api/Collector/UpdateCommissionAmount")]
        Task<CollectResultModel> UpdateCommissionAmount(Collector collect);

        [Get("/api/Collector/GetAllCollectors")]
        Task<List<Collector>> GetListCollectors();

        [Get("/api/Collector/GetCollectZoneList/{collectorid}")]
        Task<List<Zone>> GetCollectZoneList(Guid collectorid);
        
        [Get("/api/Collector/CollectorsZoneList")]
        Task<List<Zone>> CollectorsZoneList();

        [Get("/api/MasterData/GetZones")]
        Task<List<Zone>> GetZoneList();

        [Get("/api/Collector/GetOneCollector/{id}")]
        Task<Collector> GetOneCollector(Guid? id);
        
        [Get("/api/Collector/GetCollectorByCode/{code}")]
        Task<Collector> GetCollectorByCode(string code);
    }
}
