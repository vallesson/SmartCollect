using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sotels.SmartCollect.CollectService.Interfaces;

namespace Sotels.SmartCollect.CollectService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityController : ControllerBase
    {
        private readonly IActivity _activity;
        public ActivityController(IActivity activity)
        {
            _activity = activity;
        }

        [HttpPost("CreateActivity")]
        public async Task<ActionResult> CreateActivity(Models.Activity activity)
        {
            var result = await _activity.CreateActivity(activity);
            return Ok(result);
        }

        [HttpPost("UpdateActivity")]
        public async Task<ActionResult> UpdateActivity(Models.Activity activity)
        {
            var result = await _activity.UpdateActivity(activity);
            return Ok(result);
        }

        [HttpGet("Getctivities")]
        public async Task<ActionResult> GetActivities()
        {
            var result = await _activity.GetActivities();
            return Ok(result);
        }

        [HttpGet("GetSingleActivity/{id}")]
        public async Task<ActionResult> GetSingleActivity(Guid id)
        {
            var result = await _activity.GetSingleActivity(id);
            return Ok(result);
        }
        
        [HttpGet("GetAllActivitiesPending/{memberid}")]
        public async Task<ActionResult> GetAllActivitiesPending(Guid memberid)
        {
            var result = await _activity.GetAllActivitiesPending(memberid);
            return Ok(result);
        }
        
        [HttpGet("GetMembersActivities/{memberid}")]
        public async Task<ActionResult> GetMembersActivities(Guid memberid)
        {
            var result = await _activity.GetMembersActivities(memberid);
            return Ok(result);
        }
    }
}
