using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sotels.SmartCollect.CollectorService.Interfaces;
using Sotels.SmartCollect.CollectorService.Models.Tms;

namespace Sotels.SmartCollect.CollectorService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TmsController : ControllerBase
    {
        private readonly ITmsServices _tmsServices;
        private readonly ILogger<TmsController> _logger;
        public TmsController(ITmsServices tmsServices, ILogger<TmsController> logger)
        {
            _tmsServices = tmsServices;
            _logger = logger;

        }
        [HttpPost("GetMultiPos")]
        public async Task<List<PosMd>> GetMultiPos(List<PosMd> pos)
        {
            var result = await _tmsServices.GetMultiPos(pos);

            return result;

        }
        //create POS
        [HttpPost("CreatePos")]
        public async Task<CreateTmsResultModel> CreatePos(Models.Tms.PosMd pos)
        {
            var result = await _tmsServices.CreatePos(pos);
            return result;
        }
        //liste de tous les POS 
        [HttpGet("GetAllListPos")]
        public async Task<ActionResult<IEnumerable<Models.Tms.PosMd>>> GetAllListPos()
        {
            var result = await _tmsServices.GetAllListPos();

            return Ok(result.pos);

        }
        //mise a jour POS
        [HttpPut("UpdatePos")]
        public async Task<CreateTmsResultModel> UpdatePos(Models.Tms.PosMd pos)
        {
            var result = await _tmsServices.UpdatePos(pos);
            return result;
        }
        //create multi POS
        [HttpPost("CreateMultiPos")]
        public async Task<CreateTmsResultModel> CreateMultiPos(MultiPos multiPos)
        {
            var result = await _tmsServices.CreateMultiPos(multiPos);
            return result;
        }
        // Get single POS
        [HttpGet("GetSinglePos/{id}")]
        public async Task<IActionResult> GetSinglePos(string id)
        {
            var result = await _tmsServices.GetSinglePos(id);            
             return Ok(result);                       
        }

        //**** Get single Pos by SerialNumber

        [HttpGet("GetPosBySerialNumber/{serialnumber}")]
        public async Task<IActionResult> GetPosBySerialNumber(string serialnumber)
        {
            var result = await _tmsServices.GetPosBySerialNumber(serialnumber);
            return Ok(result);
        }

        //create POSHISTORY
        [HttpPost("CreatePoshistory")]
        public async Task<CreateTmsResultModel> CreatePoshistory(Models.Tms.PoshistoryMd poshistory)
        {
            var result = await _tmsServices.CreatePoshistory(poshistory);
            return result;

        }
        //liste pos histories
        [HttpGet("GetListPoshistories")]
        public async Task<ActionResult<List<Models.Tms.PoshistoryMd>>> GetListPoshistories()
        {
            var result = await _tmsServices.GetAllListPoshistories();
            return Ok(result);

        }
        //Recherche POS     
        [HttpPost("SearchPos")]
        public async Task<ActionResult<IEnumerable<PosMd>>> SearchPos(ModelSearchStats modelSearchStats)
        {
            var result = await _tmsServices.SearchPos(modelSearchStats);

            return Ok(result.pos);

        }
        [HttpPost("SearchPoshistories")]
        public async Task<ActionResult<List<Models.Tms.PoshistoryMd>>> SearchPoshistories(ModelSearchStats modelSearchStats)
        {
            var result = await _tmsServices.SearchPoshistories(modelSearchStats);
            return Ok(result);
        }


        [HttpPut("AffiliationPosagentmulti")]
        public async Task<CreateTmsResultModel> AffiliationPosagentmulti(List<Models.Tms.PosMd> pos)
        {
            var result = await _tmsServices.AffiliationPosagentmulti(pos);
            return result;
        }
        [HttpPut("DeleteAffiliationPosagent")]
        public async Task<CreateTmsResultModel> DeleteAffiliationPosagent(List<PosMd> pos)
        {
            var result = await _tmsServices.DeleteAffiliationPosagent(pos);
            return result;
        }

        //liste des POS non affectés
        [HttpGet("GetListPos")]
        public async Task<ActionResult<IEnumerable<PosMd>>> GetListPos()
        {
            var result = await _tmsServices.GetListPosNotAffilied();
            return Ok(result.pos);
        }

        //afficher pos selon l'iemi envoyé
        [HttpGet("GetPosById/{posid}")]
        public async Task<ActionResult<PosMd>> GetPosById(string posid)
        {
            var result = await _tmsServices.GetPosById(posid);
            return Ok(result.Item2);
        }

        [HttpGet("GetStatusPos")]
        public async Task<ActionResult<IEnumerable<Models.Tms.StatusPosMd>>> GetStatusPos()
        {
            var result = await _tmsServices.GetStatusPos();            
                return Ok(result.statusPosMds);
           
        }
    }
}
