using Refit;
using Sotels.SmartCollect.PaymentService.Models;

namespace Sotels.SmartCollect.PaymentService.Interfaces
{
    public interface Imember
    {
        [Get("/api/Member/GetMemberByLogin/{login}")]
        Task<Member> GetMemberByLogin(string? login);
        
        [Post("/api/Member/SingleCollectcycleByActivityMember")]
        Task<Collectcycle> SingleCollectcycleByActivityMember(SearchModel searchModel);
        
        [Get("/api/Member/ListMembers")]
        Task<List<Member>> GetLisMembers();
        
        [Get("/api/Member/GetCollectcycleMembers/{activityid}")]
        Task<List<Member>> GetCollectcycleMembers(Guid activityid);

        [Post("/api/Member/GetMembersOfZone")]
        Task<CreateMemberModelResult> GetAllMemberOfZones(MemberOfZones memberOfZones);

        [Post("/api/Member/CreateCycleMemberMulti")]
        Task<CreateMemberModelResult> CreateCycleMemberMulti(List<Models.CollectCycleMember> collectCycle);

        [Get("/api/Member/GetActivityMembers/{activityid}")]
        Task<List<Member>> GetActivityMembers(Guid activityid);
    }
}
