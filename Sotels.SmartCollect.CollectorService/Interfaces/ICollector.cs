using Sotels.SmartCollect.CollectorService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectorService.Interfaces
{
    public interface ICollector
    {
        Task<CollectorModelResult> SeedCollectorDefault(Models.Collector collector);
        Task<CollectorModelResult> UpdateCommissionMultipl(List<Models.Collector> collector);
       Task<CollectorModelResult> CreateCollector(Models.Collector collector);
       Task<CollectorModelResult> VerifyloginCollector(LoginCollectorMd loginCollectorMd);
        Task<List<Models.Collector>> FilterCollectors(SearchModel searchModel);
       Task<CollectorModelResult> CreateCollectorMultipl(Models.CollectorMultiple collector);
       Task<CollectorModelResult> Passwordchanged(Models.Collector collector);
       Task<CollectorModelResult> UpdateCommissionAmount(Models.Collector collector);
        Task<(bool IsSucces, IEnumerable<Models.Collector> collectors)> GetAllCollector();
        Task<(bool IsSucces, IEnumerable<Models.Country> countries)> GetAllCountry();
        Task<(bool IsSucces, IEnumerable<Models.Gender> countries)> GetAllGenders();
        Task<(bool IsSucces, Collector collector)> GetOneCollector( Guid id);
        Task<CollectorModelResult> updateTempPass( Guid collectorid);
        Task<Collector> GetCollectorByLogin( string login);
        Task<(bool IsSucces, Collector collector)> GetCollectorByCode( string code);
        Task<CollectorModelResult> UpdateCollector(Models.Collector collector);

        //************* Collector Zone
        Task<List<Zone>> GetCollectZoneList(Guid collectorid);
        Task<List<Zone>> CollectorsZoneList();
        Task<List<Zone>> GetZoneNoAffectedbycollector(Guid idcollector);
        Task<CollectorModelResult> AffiliationZoneCollector(List<Models.CollectorZone> collectorZone);
        Task<CollectorModelResult> DeleteZoneCollector(List<Models.CollectorZone> collectorZone);
    }
}
