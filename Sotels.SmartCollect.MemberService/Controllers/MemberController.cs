using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sotels.SmartCollect.MemberService.Db;
using Sotels.SmartCollect.MemberService.Interfaces;
using Sotels.SmartCollect.MemberService;
using Sotels.SmartCollect.MemberService.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sotels.SmartCollect.MemberService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MemberController : ControllerBase
    {
        private readonly IMember imember;
        public MemberController( IMember member)
        {
            this.imember = member;
        }


        [HttpPost("FilterMembers")]
        public async Task<ActionResult> FilterMembers(SearchModel searchModel)
        {
            var result = await imember.FilterMembers(searchModel);
            return Ok(result);
        }

        // GET: api/<MemberController>
        // GET 
        [HttpGet("ListMembers")]
        public async Task<IActionResult> ListMembers()
        {
            CreateMemberModelResult result = await imember.GetMembers();
            return Ok(result.GetMembers);           
            
        }

        [HttpPost("CreateMemberMultipl")]
        public async Task<ActionResult<CreateMemberModelResult>> CreateMemberMultipl(Models.MembersMultiple  membersMultiple)
        {
            CreateMemberModelResult result = await imember.CreateMemberMultipl(membersMultiple);
            return result;
        }


        [HttpGet("ListCollectcycles")]
        public async Task<IActionResult> ListCollectcycles()
        {
            CreateMemberModelResult result = await imember.GetMembers();
            return Ok(result.GetMembers);

        }



        [HttpGet("GetMembers")]
        public async Task<IActionResult> GetMembers()
        {
            CreateMemberModelResult result = await imember.GetMembers();
            return Ok(result);
        }

        [HttpPost("SingleCollectcycleByActivityMember")]
        public async Task<IActionResult> SingleCollectcycleByActivityMember(SearchModel searchModel)
        {
            var result = await imember.SingleCollectcycleByActivityMember(searchModel);
            return Ok(result);
        }
        
        [HttpPost("ListCollectcycles")]
        public async Task<IActionResult> ListCollectcycles(SearchModel searchModel)
        {
            var result = await imember.ListCollectcycles(searchModel);
            return Ok(result);
        }
        
        [HttpPost("ClosingCollectCycles")] 
        public async Task<IActionResult> ClosingCollectCycles(List<string> activityIdstring)
        {
            var result = await imember.ClosingCollectCycles(activityIdstring);
            return Ok(result);
        }
        
        [HttpPost("CloseMemberCycle")] 
        public async Task<IActionResult> CloseMemberCycle(Models.CloseCycleMd collectcycle)
        {
            var result = await imember.CloseMemberCycle(collectcycle);
            return Ok(result);
        }

        // GET api/<MemberController>/5
        [HttpGet("GetSingleMember/{code}")]
        public async Task<IActionResult> GetSingleMember(string code)
        {
            Models.Member? result = await imember.GetMemberByCode(code);

            return Ok(result);
            
        }
        
        [HttpGet("GetMemberByLogin/{login}")]
        public async Task<IActionResult> GetMemberByLogin(string login)
        {
            Models.Member? result = await imember.GetMemberByLogin(login);

            return Ok(result);
            
        }
        
        [HttpGet("GetMembersActivities/{id}")]
        public async Task<IActionResult> GetMembersActivities(Guid id)
        {
           var result = await imember.GetMembersActivities(id);
            return Ok(result);            
        }
        
        [HttpGet("GetMembersCycles/{memberid}")]
        public async Task<IActionResult> GetMembersCycles(Guid memberid)
        {
            var result = await imember.GetMembersCycles(memberid);
            return Ok(result);            
        }
        
        [HttpGet("GetNotAffiliatedMembers/{activityid}")]
        public async Task<IActionResult> GetNotAffiliatedMembers(Guid activityid)
        {
            var result = await imember.GetNotAffiliatedMembers(activityid);
            return Ok(result);            
        }
           
        // POST api/<MemberController>
        [HttpPost("CreateMember")]
        public async Task<ActionResult<CreateMemberModelResult>> CreateMember(Models.Member member)
        {
            CreateMemberModelResult result = await imember.PostMember(member);
           
            return result;

        }

        //Approuver un membre
        [HttpGet("ApproveMember/{code}")]
        public async Task<IActionResult> ApproveMember(string code)
        {
            var result = await imember.AproveMember(code);
            return Ok(result);
        }

        [HttpPost("GetMembersOfZone")]
        public async Task<ActionResult<CreateMemberModelResult>> getAllMemberOfZones(MemberOfZones memberOfZones)
        {            
            CreateMemberModelResult result = await imember.GetAllMemberOfZones(memberOfZones);
            return result;
        }



        [HttpPost("CreateCycleMember")]
        public async Task<ActionResult<CreateMemberModelResult>> CreateCycleMember(Models.CollectCycleMember collectCycle)
        {

            CreateMemberModelResult result = await imember.CreateMemberCycle(collectCycle);
            return result;

        }
        
        [HttpPost("CreateCycleMemberMulti")]
        public async Task<ActionResult<CreateMemberModelResult>> CreateCycleMemberMulti(List<Models.CollectCycleMember> collectCycle)
        {

            CreateMemberModelResult result = await imember.CreateCycleMemberMulti(collectCycle);
            return result;

        }

        [HttpPost("CreateMemActivityMulti")]
        public async Task<ActionResult<CreateMemberModelResult>> CreateMemActivityMulti(List<CollectCycleMember> collectCycleMember)
        {
            CreateMemberModelResult result = await imember.CreateMemActivityMulti(collectCycleMember);
            return result;
        } 
        
        [HttpPost("DeleteMemActivityMulti")]
        public async Task<ActionResult<CreateMemberModelResult>> DeleteMemActivityMulti(List<Models.MemberActivity> memberActivities)
        {
            CreateMemberModelResult result = await imember.DeleteMemActivityMulti(memberActivities);
            return result;
        
        }
        
        [HttpPost("DeleteActivityMemberMulti")]
        public async Task<ActionResult<CreateMemberModelResult>> DeleteActivityMemberMulti(List<Models.MemberActivity> memberActivities)
        {

            CreateMemberModelResult result = await imember.DeleteActivityMemberMulti(memberActivities);
            return result;

        }

        [HttpGet("GetActivityMembers/{activityid}")]
        public async Task<ActionResult> GetActivityMembers(Guid activityid)
        {
            var result = await imember.GetActivityMembers(activityid);  
            return Ok(result);
        }
        
        [HttpGet("GetCollectcycleMembers/{activityid}")]
        public async Task<ActionResult> GetCollectcycleMembers(Guid activityid)
        {
            var result = await imember.GetCollectcycleMembers(activityid);  
            return Ok(result);
        }
        // PUT api/<MemberController>
        [HttpPut("PutMember")]
        public async Task<ActionResult<CreateMemberModelResult>> PutMember(Models.Member member)
        {
            CreateMemberModelResult result  = await imember.UpdateMember(member);
            return result;
        }

        [HttpPost("ResetPassword")]
        public async Task<ActionResult<CreateMemberModelResult>> ResetPassword(Models.Member member)
        {
            CreateMemberModelResult result = await imember.ResetPassword(member);
            return result;
        }

        [HttpGet("GetDatesCycles/{id}")]
        public async Task<ActionResult<ExpCreatDatesCyclesModel>> GetDatesCycles(Guid id)
        {
            ExpCreatDatesCyclesModel res = await imember.GetDateExpirationCycle(id);
            return res;
        }
        
        // GET 
        [HttpGet("GetListGenders")]
        public async Task<IActionResult> GetListGenders()
        {
            CreateMemberModelResult result = await imember.GetGenders();

           return Ok(result.GetGenders);
            
        }


        // GET 
        [HttpGet("GetCountries")]
        public async Task<IActionResult> GetListCountries()
        {
            CreateMemberModelResult result = await imember.GetCountries();
            return Ok(result.GetCountries);
            
        }


    }
}
