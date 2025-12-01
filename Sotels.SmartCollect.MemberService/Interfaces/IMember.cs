using Sotels.SmartCollect.MemberService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sotels.SmartCollect.MemberService;

namespace Sotels.SmartCollect.MemberService.Interfaces
{
   public interface IMember
    {
        Task<List<Models.Member>> FilterMembers(SearchModel searchModel);
        Task<Models.CreateMemberModelResult> AproveMember(string code);
        Task<CreateMemberModelResult> PostMember(Models.Member member);
        Task<CreateMemberModelResult> GetAllMemberOfZones(MemberOfZones memberOfZones);
        Task<CreateMemberModelResult> UpdateMember(Models.Member member);
        Task<CreateMemberModelResult> CreateMemberMultipl(Models.MembersMultiple membersMultiple);
        Task<CreateMemberModelResult> ResetPassword(Models.Member member);
        Task<CreateMemberModelResult> CreateMemberCycle(CollectCycleMember collectCycleMember);
        Task<CreateMemberModelResult> CreateCycleMemberMulti(List<CollectCycleMember> collectCycleMember);
        Task<CreateMemberModelResult> DeleteActivityMemberMulti(List<Models.MemberActivity> memberActivities);
        Task<CreateMemberModelResult> GetMembers();
        Task<Models.Member> GetMemberByCode(string memberCode);
        Task<Models.Member> GetMemberByLogin(string login);
        Task<CreateMemberModelResult> GetGenders();
        Task<CreateMemberModelResult> GetCountries();
        Task<List<Models.CollectCycleMember>> GetMembersCycles(Guid memberid);
        Task<ExpCreatDatesCyclesModel> GetDateExpirationCycle(Guid cycleid);
        Task<CreateMemberModelResult> CreateMemActivityMulti(List<CollectCycleMember> collectCycleMember);
        Task<CreateMemberModelResult> DeleteMemActivityMulti(List<Models.MemberActivity> memberActivities);
        Task<List<Models.Member>> GetActivityMembers(Guid activityid);
        Task<List<Models.Member>> GetCollectcycleMembers(Guid activityid);
        Task<List<Models.Member>> GetNotAffiliatedMembers(Guid activityid);
        Task<List<Models.Collectcycle>> ListCollectcycles(SearchModel searchModel);
        Task<List<Models.Collectcycle>> GetMembersActivities(Guid id);
        Task<CreateMemberModelResult> ClosingCollectCycles(List<string> activityIdstring);
        Task<CreateMemberModelResult> CloseMemberCycle(Models.CloseCycleMd collectcycle);
        Task<Models.Collectcycle> SingleCollectcycleByActivityMember(SearchModel searchModel);
    }
}
