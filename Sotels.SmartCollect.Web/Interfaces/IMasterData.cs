using Microsoft.AspNetCore.Mvc;
using Refit;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Tms;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface IMasterData
    {
        [Post("/api/MasterData/getlogsByDate")]
        Task<List<Logs>> getlogsByDate(SearchModel searchModel);
        [Post("/api/MasterData/DeleteAgencypos")]
        Task<StandardResultModel> DeleteAgencypos(List<Agencypos> agencypos); 
        
        [Post("/api/MasterData/DeleteZonepos")]
        Task<StandardResultModel> DeleteZonepos(List<Zonepos> zonepos);
        
        [Post("/api/MasterData/DeleteCollectorpos")]
        Task<StandardResultModel> DeleteCollectorpos(List<Collectorpos>  collectorpos);

        [Post("/api/MasterData/CreateAgencyposmulti")]
        Task<StandardResultModel> CreateAgencyposmulti(AgencyposMulti agencyposMulti);
        
        [Post("/api/MasterData/CreateZoneposmulti")]
        Task<StandardResultModel> CreateZoneposmulti(ZoneposMulti zoneposMulti);

        [Post("/api/MasterData/CreateCollectPosMulti")]
        Task<StandardResultModel> CreateCollectPosMulti(CollectorposMulti collectorposMulti);

        [Get("/api/MasterData/GetLocationPosNotAffiliated/{id}")]
        Task<List<PosMd>> GetLocationPosNotAffiliated(Guid id);
        
        [Get("/api/MasterData/GetAgencyPosNotAfflied/{id}")]
        Task<List<PosMd>> GetAgencyPosNotAfflied(string id);
        
        [Get("/api/MasterData/GetZonePosNotAfflied/{collectorid}")]
        Task<List<PosMd>> GetZonePosNotAfflied(Guid collectorid);

        [Post("/api/MasterData/DeleteLocationpos")]
        Task<StandardResultModel> DeleteLocationpos(List<LocationposMd> locationpos);
        [Post("/api/MasterData/CreateLocationposMulti")]
        Task<StandardResultModel> CreateLocationposMulti(LocationposMulti locationposMulti);

        [Get("/api/MasterData/GetListLocationPosAsync/{id}")]
        Task<List<PosMd>> GetListLocationPos(Guid id);

        [Get("/api/MasterData/GetListAgencyPosAsync/{id}")]
        Task<List<PosMd>> GetListAgencyPos(Guid id);
        
        [Get("/api/MasterData/GetListZonePos/{id}")]
        Task<List<PosMd>> GetListZonePos(string id);

        [Post("/api/MasterData/GetAllLocationAgencyTpe")]
        Task<List<LocationAgencyTpe>> GetAllAgentAgencyTpe(ModelSearchStats modelSearchStats);

        [Get("/api/MasterData/GetZones")]
        Task<List<Models.Zone>> GetZones();


        [Get("/api/MasterData/GetZoneByAgency/{agencyid}")]
        Task<List<Models.Zone>> GetZoneByAgency(Guid agencyid);

        [Post("/api/MasterData/CreateZones")]
        Task<StandardResultModel> CreateZones(Models.Zone zone);

        [Put("/api/MasterData/UpdateZone")]
        Task<StandardResultModel> UpdateZone(Models.Zone zone);

        [Get("/api/MasterData/GetSingleZone/{code}")]
        Task<Models.Zone> GetSingleZone(string code);
        
        [Get("/api/MasterData/GetZoneCollectors/{code}")]
        Task<List<Models.Collector>> GetZoneCollectors(string code);

        [Post("/api/MasterData/CreateLocationMulti")]
        Task<StandardResultModel> CreateLocationMulti(LocationposMulti locationposMulti);

        [Post("/api/MasterData/CreateAgencyMulti")]
        Task<StandardResultModel> CreateAgencyMulti(AgencyposMulti agencyposMulti );

        [Post("/api/MasterData/CreateZoneMulti")]
        Task<StandardResultModel> CreateZoneMulti(ZoneposMulti  zoneposMulti);


        //********************* Location ***************************************************
        [Get("/api/MasterData/GetListLocation/{parentid}")]
        Task<List<LocationMd>> GetLocations(int parentid);
        
        [Get("/api/MasterData/GetAgencyByLocation/{locationid}")]
        Task<List<Agency>> GetAgencyByLocation(Guid locationid);

        [Post("/api/MasterData/CreateLocation")]
        Task<StandardResultModel> CreateLocation(LocationMd location);

        [Get("/api/MasterData/GetSingleLocation/{Locationid}")]
        Task<LocationMd> GetSingleLocationAsync(Guid locationid);

        [Post("/api/MasterData/UpdateLocation")]
        Task<StandardResultModel> UpdateLocation(LocationMd location);

        //********************* Agency ***************************************************

        [Get("/api/MasterData/GetAgencies")]
        Task<List<Agency>> GetAgencies();

        [Post("/api/MasterData/CreateAgency")]
        Task<StandardResultModel> CreateAgency(Agency agency);

        [Get("/api/MasterData/GetSingleAgency/{agencyid}")]
        Task<Agency> GetSingleAgency(Guid agencyid);

        [Post("/api/MasterData/UpdateAgency")]
        Task<StandardResultModel> UpdateAgency(Agency agency);

        [Get("/api/MasterData/GetListCollectorPos/{collectorid}")]
        Task<List<Models.Tms.PosMd>> GetListCollectorPos(Guid collectorid);
    }
}
