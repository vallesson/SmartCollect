using Microsoft.AspNetCore.Mvc;
using Sotels.SmartCollect.CollectorService.Db;
using Sotels.SmartCollect.CollectorService.Interfaces;
using Sotels.SmartCollect.CollectorService.Models;
using Sotels.SmartCollect.CollectorService.Models.Tms;
using Sotels.SmartCollect.CollectorService.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sotels.SmartCollect.CollectorService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MasterDataController : ControllerBase
    {
        private readonly IMasterData _masterData;
        public MasterDataController(IMasterData masterData)
        {
           _masterData = masterData;
        }


        [HttpPost("CreateZoneMulti")]
        public async Task<IActionResult> CreateZoneMulti(ZoneposMulti zoneposMulti)
        {
            var res = await _masterData.CreateZoneMulti(zoneposMulti);
            return Ok(res);

        }


        [HttpGet("GetListLocationPosAsync/{id}")]
        public async Task<IActionResult> GetListLocationPosAsync(Guid id)
        {
            var result = await _masterData.GetListLocationPos(id);

            return Ok(result.locationpos);

        }

        [HttpPost("CreateLocationposMulti")]
        public async Task<IActionResult> CreateLocationposMulti(LocationposMulti locationposMulti)
        {
            var res = await _masterData.CreateLocationposMulti(locationposMulti);
            return Ok(res);

        }

        [HttpPost("getlogsByDate")]
        public async Task<IActionResult> getlogsByDate(SearchModel searchModel)
        {
            var res = await _masterData.getlogsByDate(searchModel);
            return Ok(res);
        }

        [HttpPost("DeleteAgencypos")]
        public async Task<IActionResult> DeleteAgencypos(List<AgencyposMd> agencypos)
        {
            var res = await _masterData.DeleteAgencypos(agencypos);
            return Ok(res);
        }

        [HttpPost("DeleteCollectorpos")]
        public async Task<IActionResult> DeleteCollectorpos(List<Collectorpos> collectorpos)
        {
            var res = await _masterData.DeleteCollectorpos(collectorpos);
            return Ok(res);
        }
        
        [HttpPost("DeleteZonepos")]
        public async Task<IActionResult> DeleteZonepos(List<Zonepos> zonepos)
        {
            var res = await _masterData.DeleteZonepos(zonepos);
            return Ok(res);
        }

        [HttpPost("CreateAgencyposmulti")]
        public async Task<IActionResult> CreateAgencyposMulti(Models.AgencyposMulti agencyposMulti)
        {
            var res = await _masterData.CreateAgencyposMulti(agencyposMulti);
            return Ok(res);
        }
        
        
        [HttpPost("CreateCollectPosMulti")]
        public async Task<IActionResult> CreateCollectPosMulti(Models.CollectorposMulti  collectorposMulti)
        {
            var res = await _masterData.CreateCollectPosMulti(collectorposMulti);
            return Ok(res);
        }
        
        [HttpPost("CreateZoneposmulti")]
        public async Task<IActionResult> CreateZoneposmulti(Models.ZoneposMulti zoneposMulti)
        {
            var res = await _masterData.CreateZoneposmulti(zoneposMulti);
            return Ok(res);
        }
        [HttpGet("GetLocationPosNotAffiliated/{id}")]
        public async Task<IActionResult> GetLocationPosNotAffiliated(Guid id)
        {
            var result = await _masterData.GetLocationPosNotAffiliated(id);
            return Ok(result.agencyPoas);

        }
        
        [HttpGet("GetAgencyPosNotAfflied/{id}")]
        public async Task<IActionResult> GetAgencyPosNotAfflied(string id)
        {
            var result = await _masterData.GetAgencyPosNotAfflied(id);
            return Ok(result.agencyPoas);
        }

        [HttpGet("GetZonePosNotAfflied/{collectorid}")]
        public async Task<IActionResult> GetZonePosNotAfflied(Guid collectorid)
        {
            var result = await _masterData.GetZonePosNotAfflied(collectorid);
            return Ok(result.collectpos);
        }


        [HttpPost("DeleteLocationpos")]
        public async Task<IActionResult> DeleteLocationpos(List<Models.LocationposMd> locationpos)
        {
            var res = await _masterData.DeleteLocationpos(locationpos);

            return Ok(res);

        }
        [HttpGet("GetListAgencyPosAsync/{id}")]
        public async Task<IActionResult> GetListAgencyPosAsync(Guid id)
        {
            var result = await _masterData.GetListAgencyPos(id);

            return Ok(result.agencyPoas);

        }
        
        [HttpGet("GetListZonePos/{id}")]
        public async Task<IActionResult> GetListZonePos(string id)
        {
            var result = await _masterData.GetListZonePos(id);

            return Ok(result.zonepos);

        }

        [HttpPost("CreateLocation")]
        public async Task<ActionResult> CreateLocation(Models.LocationMd Location)
        {
            var res = await _masterData.CreateLocation(Location);
            return Ok(res);
        }

        [HttpPost("UpdateLocation")]
        public async Task<ActionResult> UpdateLocation(Models.LocationMd Location)
        {
            var res = await _masterData.UpdateLocation(Location);
            return Ok(res);
        }

        [HttpGet]
        [Route("GetListLocation/{parentid}")]
        public async Task<ActionResult> GetListLocation(int parentid)
        {
            var result = await _masterData.GetListLocation(parentid);
            return Ok(result);
        }
        //
        [HttpGet("GetSingleLocation/{Locationid}")]
        public async Task<ActionResult> GetSingleLocation(Guid Locationid)
        {
            var res = await _masterData.GetSingleLocation(Locationid);
            return Ok(res);
        }


        [HttpGet("GetZoneCollectors/{code}")]
        public async Task<ActionResult> GetZoneCollectors(string code)
        {
            var res = await _masterData.GetZoneCollectors(code); 
            return Ok(res);
        }

        [HttpGet("GetZones")]
        public async Task<ActionResult> GetZones()
        {
            var res = await _masterData.GetZones(); 
            return Ok(res);
        }


        [HttpPost("CreateZones")]
        public async Task<ActionResult> CreateZones(Models.Zone zone)
        {
            var res = await _masterData.CreateZones(zone);
            return Ok(res);
        }

        [HttpGet("GetSingleZone/{code}")]
        public async Task<ActionResult> GetSingleZone(string code)
        {
            var res = await _masterData.GetSingleZone(code);
            return Ok(res);
        }

        [HttpGet("GetZoneByAgency/{agencyid}")]
        public async Task<ActionResult> GetZoneByAgency(Guid agencyid)
        {
            var res = await _masterData.GetZoneByAgency(agencyid);
            return Ok(res);
        }

        [HttpPut("UpdateZone")]
        public async Task<ActionResult> UpdateZone(Models.Zone zone)
        {
            var res = await _masterData.UpdateZone(zone);
            return Ok(res);
        }

        [HttpGet("GetListCollectorPos/{collectorid}")]
        public async Task<IActionResult> GetListCollectorPos(Guid collectorid)
        {
            var result = await _masterData.GetListCollectorPos(collectorid);
            return Ok(result.collectpos);
        }

        #region Location
        [HttpGet("GetAgencyByLocation/{locationid}")]
        public async Task<ActionResult> GetAgencyByLocation(Guid locationid)
        {
            var res = await _masterData.GetAgencyByLocation(locationid);
            return Ok(res);
        }
        [HttpPost("CreateLocationMulti")]
        public async Task<IActionResult> CreateLocationMulti(LocationposMulti locationposMulti)
        {
            var res = await _masterData.CreateLocationMulti(locationposMulti);
            return Ok(res);

        }
        
       
        
       

        #endregion

        #region Agency
        [HttpPost("CreateAgencyMulti")]
        public async Task<IActionResult> CreateAgencyMulti(AgencyposMulti agencyposMulti)
        {
            var res = await _masterData.CreateAgencyMulti(agencyposMulti);
            return Ok(res);

        }
        [HttpGet("GetAgencies")]
        public async Task<ActionResult> GetAgencies()
        {

            var res = await _masterData.GetAgencies();
            return Ok(res);
        }

        [HttpGet("GetSingleAgency/{agencyid}")]
        public async Task<ActionResult> GetSingleAgency(Guid agencyid)
        {
            var res = await _masterData.GetSingleAgency(agencyid);
            return Ok(res);
        }

        [HttpPost("CreateAgency")]
        public async Task<ActionResult> CreateAgency(Models.Agency agency )
        {
            var res = await _masterData.CreateAgency(agency);
            return Ok(res);
        }

        [HttpPost("UpdateAgency")]
        public async Task<ActionResult> UpdateAgency(Models.Agency agency)
        {
            var res = await _masterData.UpdateAgency(agency);
            return Ok(res);
        }
        #endregion

        #region Gest TPE        
        //**************** Recupérer les tpe par région et agence  **********************
        [HttpPost("GetAllLocationAgencyTpe")]
        public async Task<IActionResult> GetAllAgentAgencyTpe(ModelSearchStats modelSearchStats)
        {
            var result = await _masterData.GetAllLocationAgencyTpe(modelSearchStats);

            return Ok(result);

        }
        #endregion

    }
}
