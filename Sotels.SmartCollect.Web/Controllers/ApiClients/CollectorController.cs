using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;

namespace Sotels.SmartCollect.Web.Controllers.ApiClients
{
    [Route("api/[controller]")]
    [ApiController]
    public class CollectorController : ControllerBase
    {
        private readonly Icollector _icollector;
        private readonly ICollectorAccount _collectorAccount;
        private readonly ITmsServices _tmsServices;
        public CollectorController(ICollectorAccount collectorAccount, Icollector icollector, ITmsServices tmsServices)
        {
            _collectorAccount = collectorAccount;   
            _icollector = icollector;
            _tmsServices = tmsServices;
        }





        [HttpPost("CreateUserAccount")]        
        public async Task<ActionResult> CreateUserAccount(SmartCollectUserIdentity smartCollectUserIdentity)
        {
            var result = await _collectorAccount.CreateUserAccount(smartCollectUserIdentity);
            return Ok(result);  
        }



        [HttpPost("Connexion")]
        public async Task<ActionResult> Login(LoginCollectorMd loginCollectorMd)
        {
            try
            {
                var verify = await _icollector.VerifyloginCollector(loginCollectorMd);

                if (!verify.IsSuccess)
                {
                    return Ok(verify);
                }
                var result = await _collectorAccount.LoginCollector(loginCollectorMd);
                if (!result.IsSuccess)
                {
                    return Ok(result);
                }
                result.Collector = verify.Collector;
                return Ok(result);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return Ok(new StandardResultModel {IsSuccess = false, Message="Erreur survenue." });
            }

        }

        [HttpPost("Changepassword")]
        public async Task<ActionResult> Changepassword(ChangePassMd changePassMd)
        {

            var result = await _collectorAccount.ChangePasswordAsync(changePassMd);
            if (!result.IsSuccess)
            {
                return Ok(result);
            }
            var res = await _icollector.Passwordchanged(new Collector { Ididentity = changePassMd.UserId});
            if(!res.IsSuccess)
            {
                return Ok(res);
            }
            return Ok(result);

        }
    }
}
