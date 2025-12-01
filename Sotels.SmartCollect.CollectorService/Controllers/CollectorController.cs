using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Sotels.SmartCollect.CollectorService.Interfaces;
using Sotels.SmartCollect.CollectorService.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sotels.SmartCollect.CollectorService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollectorController : ControllerBase
    {
        private readonly ICollector icollector;
        public CollectorController(ICollector icollector)
        {
            this.icollector = icollector;
        }



        [HttpPost("FilterCollectors")]
        public async Task<ActionResult> FilterCollectors(SearchModel searchModel)
        {
            var result = await icollector.FilterCollectors(searchModel);
            return Ok(result);
        }
        
        
        [HttpPost("VerifyloginCollector")]
        public async Task<ActionResult> VerifyloginCollector(LoginCollectorMd loginCollectorMd)
        {
            var result = await icollector.VerifyloginCollector(loginCollectorMd);
            return Ok(result);
        }

        #region Collector Zone

        [HttpGet("GetCollectZoneList/{collectorid}")]
        public async Task<ActionResult> GetCollectZoneList(Guid collectorid)
        {
            var result = await icollector.GetCollectZoneList(collectorid);
            return Ok(result);
        }

        [HttpGet("CollectorsZoneList")]
        public async Task<ActionResult> CollectorsZoneList()
        {
            var result = await icollector.CollectorsZoneList();
            return Ok(result);
        }

        [HttpGet("GetZoneNoAffected/{collectorid}")]
        public async Task<ActionResult> GetZoneNoAffected(Guid collectorid)
        {
            var result = await icollector.GetZoneNoAffectedbycollector(collectorid);
            return Ok(result);
        }

        [HttpPost("AffiliationZoneCollector")]
        public async Task<ActionResult> AffiliationZoneCollector(List<Models.CollectorZone> collectorZone)
        {
            var result = await icollector.AffiliationZoneCollector(collectorZone);
            return Ok(result);
        }

        [HttpPost("DeleteZoneCollector")]
        public async Task<ActionResult> DeleteZoneCollector(List<Models.CollectorZone> collectorZone)
        {
            var result = await icollector.DeleteZoneCollector(collectorZone);
            return Ok(result);
        }

        #endregion Collector Zone

        // GET: api/<CollectorController>
        [HttpGet("GetAllCollectors")]
        public async Task<ActionResult<IEnumerable<Collector>>> GetAllCollectors()
        {
            (bool, IEnumerable<Collector>) resultCollectionCollector = await icollector.GetAllCollector();
            if (resultCollectionCollector.Item1)
            {
                return Ok(resultCollectionCollector.Item2);
            }
            return Ok(resultCollectionCollector.Item2);
        }

        // GET api/<CollectorController>/5
        [HttpGet("updateTempPass/{collectorid}")]
        public async Task<IActionResult> updateTempPass(Guid collectorid)
        {
            var result = await icollector.updateTempPass(collectorid);
            
            return Ok(result);

        }
        
        [HttpGet("GetOneCollector/{id}")]
        public async Task<ActionResult<Collector>> GetOneCollector(Guid id)
        {
            (bool, Collector) result = await icollector.GetOneCollector(id);
            if (result.Item1)
            {
                return result.Item2;
            }
            return result.Item2;

        }

        [HttpGet("GetCollectorByLogin/{login}")]
        public async Task<ActionResult<Collector>> GetCollectorByLogin(string login)
        {
            Collector result = await icollector.GetCollectorByLogin(login);
            
             return result;
        }

        [HttpGet("GetCollectorByCode/{code}")]
        public async Task<ActionResult<Collector>> GetCollectorByCode(string code)
        {
            (bool, Collector) result = await icollector.GetCollectorByCode(code);
            if (result.Item1)
            {
                return result.Item2;
            }
            return result.Item2;
        }


        // POST api/<CollectorController>
        [HttpPost("SeedCollectorDefault")]
        public async Task<ActionResult<CollectorModelResult>> SeedCollectorDefault(Models.Collector collector)
        {
            CollectorModelResult result = await icollector.SeedCollectorDefault(collector);
            return result;
        }
        
        // POST api/<CollectorController>
        [HttpPost("CreateCollector")]
        public async Task<ActionResult<CollectorModelResult>> CreateCollector(Models.Collector collector)
        {
            CollectorModelResult result = await icollector.CreateCollector(collector);
            return result;
        }

        [HttpPost("CreateCollectorMultipl")]
        public async Task<ActionResult<CollectorModelResult>> CreateCollectorMultipl(Models.CollectorMultiple collectormultipl)
        {
            CollectorModelResult result = await icollector.CreateCollectorMultipl(collectormultipl);
            return result;
        }

        // PUT api/<CollectorController>/5
        [HttpPut("UpdateCollector")]
        public async Task<ActionResult<CollectorModelResult>> UpdateCollector(Collector collector)
        {

            CollectorModelResult result = await icollector.UpdateCollector(collector);
            return result;
        }

        [HttpGet("GetCountryList")]
        public async Task<ActionResult<IEnumerable<Country>>> GetCountryList()
        {

            (bool, IEnumerable<Country>) result = await icollector.GetAllCountry();
            if (result.Item1)
            {
                return Ok(result.Item2);
            }
            return NoContent();
        }

        [HttpGet("GetGenderList")]
        public async Task<ActionResult<IEnumerable<Gender>>> GetGenderList()
        {

            (bool, IEnumerable<Gender>) result = await icollector.GetAllGenders();

            return Ok(result.Item2);

        }

        [HttpPost("Passwordchanged")]
        public async Task<ActionResult<CollectorModelResult>> Passwordchanged(Models.Collector collector)
        {
            CollectorModelResult result = await icollector.Passwordchanged(collector);
            return result;
        }

        [HttpPost("UpdateCommissionAmount")]
        public async Task<ActionResult<CollectorModelResult>> UpdateCommissionAmount(Models.Collector collector)
        {
            CollectorModelResult result = await icollector.UpdateCommissionAmount(collector);
            return result;
        }

        [HttpPost("UpdateCommissionMultipl")]
        public async Task<ActionResult<CollectorModelResult>> UpdateCommissionMultipl(List<Models.Collector> collector)
        {
            CollectorModelResult result = await icollector.UpdateCommissionMultipl(collector);
            return result;
        }
    }
}
