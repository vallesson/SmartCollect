using Refit;
using Sotels.SmartCollect.CollectService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectService.Interfaces
{
   public interface IMember
    {

        [Get("/api/Member/GetDatesCycles/{id}")]
        Task<ExpCreatDatesCyclesModel> GetDatesCycles(Guid id);
        
        [Get("/api/Member/GetMembersCycles/{memberid}")]
        Task<List<Models.CollectCycleMember>> GetMembersCycles(Guid memberid);

        [Post("/api/Member/ClosingCollectCycles")]
        Task<ResultModel> ClosingCollectCycles(List<string> activityIdstring);
        
        [Post("/api/Member/CloseMemberCycle")]
        Task<ResultModel> CloseMemberCycle(Models.CloseCycleMd collectCycleMember);
    }
}
