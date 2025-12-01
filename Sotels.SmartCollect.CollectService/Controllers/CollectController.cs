using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Refit;
using Sotels.SmartCollect.CollectService.Interfaces;
using Sotels.SmartCollect.CollectService.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sotels.SmartCollect.CollectService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollectController : ControllerBase
    {
        private readonly ICollect icollect;
       public  CollectController(ICollect icollect)
        {
            this.icollect = icollect;
        }

        [HttpPost("GetCollectsCyclePaidCount")]
        public async Task<ActionResult> GetCollectsCyclePaidCount(List<Models.Member> collectcycles)
        {
            var result = await icollect.GetCollectsCyclePaidCount(collectcycles);           
             return Ok(result);         

        }

        // GET: api/<CollectController>
        [HttpGet("GetAllZones")]
        public async Task<ActionResult<IEnumerable<Zone>>> GetAllZones()
        {
           (bool, IEnumerable<Zone>) result = await icollect.GetAllZone();
            if (result.Item1)
            {
                return Ok( result.Item2);
            }

            return NoContent();
        }

        // GET api/<CollectController>/5
        [HttpGet("GetOneZone/{id}")]
        public async Task<ActionResult<Zone>> GetOneZoneAsync(string id)
        {
            (bool, Zone) result = await icollect.GetOneZone(id);
            if (result.Item1)
            {
                return Ok(result.Item2);
            }

            return NoContent();
        }

        // PUT api/<CollectController>/5
        [HttpPut("PutZone/{id}")]
        public async Task<ActionResult<ZoneResultModel>> PutZone(Zone zone)
        {
            ZoneResultModel result = await icollect.UpdateZone(zone);
            return result;
        }

       

        [HttpPost("CreateZone")]
        public async Task<ActionResult<ZoneResultModel>> CreateZone(Zone zone)
        {

          ZoneResultModel result = await icollect.CreateZone(zone);
            return result;
        }


        //**************************************************************************//

        [HttpPost("CreateCollect")]
        public async Task<ActionResult<CollectResultModel>> CreateCollect(Collect collect)
        {
            CollectResultModel result = await icollect.CreateCollect(collect);
            return result;
        }
        
        [HttpPost("CreateMultiplCollect")]
        public async Task<ActionResult<CollectResultModel>> CreateMultiplCollect(List<Collect> collect)
        {
            CollectResultModel result = await icollect.CreateMultiplCollect(collect);
            return result;
        }

        [HttpGet("GetCollecCount")]
        public ActionResult<int> GetOneZoneAsync(CollectCountModel collectCount)
        {
            return  icollect.GetCollectCountAsync(collectCount);
           
        }
    }
}
