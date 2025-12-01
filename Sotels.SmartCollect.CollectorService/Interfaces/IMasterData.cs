using Sotels.SmartCollect.CollectorService.Db;
using Sotels.SmartCollect.CollectorService.Models;
using Sotels.SmartCollect.CollectorService.Models.Tms;

namespace Sotels.SmartCollect.CollectorService.Interfaces
{
    public interface IMasterData
    {
        Task<List<Models.Logs>> getlogsByDate(SearchModel searchModel);
        Task<CollectorModelResult> DeleteAgencypos(List<Models.AgencyposMd> agencypos);
        Task<CollectorModelResult> DeleteZonepos(List<Db.Zonepos> zonepos);
        Task<CollectorModelResult> DeleteCollectorpos(List<Collectorpos> collectorpos);
        Task<CollectorModelResult> CreateAgencyposMulti(Models.AgencyposMulti agencyposMulti);
        Task<CollectorModelResult> CreateZoneposmulti(Models.ZoneposMulti zoneposMulti);
        Task<CollectorModelResult> CreateCollectPosMulti(Models.CollectorposMulti collectorposMulti);
        Task<(bool IsSucces, IEnumerable<PosMd> agencyPoas)> GetLocationPosNotAffiliated(Guid id);
        Task<(bool IsSucces, IEnumerable<PosMd> agencyPoas)> GetAgencyPosNotAfflied(string id);
        Task<(bool IsSucces, IEnumerable<PosMd> collectpos)> GetZonePosNotAfflied(Guid collectorid);
        Task<CollectorModelResult> DeleteLocationpos(List<Models.LocationposMd> locationpos);
        Task<CollectorModelResult> CreateLocationposMulti(Models.LocationposMulti locationposMulti);
        Task<CollectorModelResult> CreateAgencyMulti(AgencyposMulti agencyposMulti);
        Task<CollectorModelResult> CreateZoneMulti(ZoneposMulti zoneposMulti);
        Task<CollectorModelResult> CreateLocationMulti(LocationposMulti locationposMulti);
        Task<(bool IsSucces, IEnumerable<PosMd> locationpos)> GetListLocationPos(Guid id);
        Task<(bool IsSucces, IEnumerable<PosMd> agencyPoas)> GetListAgencyPos(Guid id);
        Task<(bool IsSucces, IEnumerable<PosMd> collectpos)> GetListCollectorPos(Guid collectorid);
        Task<(bool IsSucces, IEnumerable<PosMd> zonepos)> GetListZonePos(string id);
        Task<List<LocationAgencyTpe>> GetAllLocationAgencyTpe(ModelSearchStats modelSearchStats);
        Task<List<Models.Collector>> GetZoneCollectors(string code);
        Task<List<Models.Zone>> GetZones();
        Task<CollectorModelResult> CreateZones(Models.Zone zone);
        Task<CollectorModelResult> UpdateZone(Models.Zone zone);
        Task<Models.Zone> GetSingleZone(string code);
        Task<List<Models.Zone>> GetZoneByAgency(Guid agencyid);
        Task<List<LocationMd>> GetListLocation(int parentid);
        Task<List<Db.Agency>> GetAgencyByLocation(Guid locationid);
        Task<LocationMd> GetSingleLocation(Guid Locationid);
        Task<CollectorModelResult> CreateLocation(Models.LocationMd locationMd);
        Task<CollectorModelResult> UpdateLocation(LocationMd locationMd);

        #region Agency
        Task<List<Models.Agency>> GetAgencies();
        Task<Models.Agency> GetSingleAgency(Guid agencyid);
        Task<CollectorModelResult> UpdateAgency(Models.Agency agencymd);
        Task<CollectorModelResult> CreateAgency(Models.Agency agency);
        #endregion


    }
}
