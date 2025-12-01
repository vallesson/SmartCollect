using Microsoft.AspNetCore.Mvc;
using Sotels.SmartCollect.PaymentService.Interfaces;
using Sotels.SmartCollect.PaymentService.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sotels.SmartCollect.PaymentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SettingApiPayementController : ControllerBase
    {
        private readonly ISetting _setting;
        public SettingApiPayementController(ISetting setting)
        {
            _setting = setting;
        }

 
        
        [HttpGet]
        [Route("GetSettingApiPayement")]
        public async Task<ActionResult> GetListSetting()
        {
            var result = await _setting.GetListSetting();
            return Ok(result);

        }
        [HttpGet("GetsingleListSetting/{code}")]
        public async Task<ActionResult> GetsingleListSetting(Guid code)
        {
            var result = await _setting.GetsingleListSetting(code);
            return Ok(result);

        }

        // GET api/<SettingApiPayementController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<SettingApiPayementController>
        [HttpPost("CreateSetting")]
        public async Task<ActionResult> PostSetting(Models.SettingApiPaymentMd settingApiPayment)
        {
            var result = await _setting.PostSeting(settingApiPayment);
            return Ok(result);

        }
        [HttpPut("UpdateSetting")]
        public async Task<ActionResult> UpdateSetting(Models.SettingApiPaymentMd settingApiPayment)
        {
            var result = await _setting.UpdateSeting(settingApiPayment);
            return Ok(result);


        }
    }
}