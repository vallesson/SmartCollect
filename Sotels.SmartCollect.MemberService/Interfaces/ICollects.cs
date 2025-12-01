using Refit;
using Sotels.SmartCollect.MemberService.Models;

namespace Sotels.SmartCollect.MemberService.Interfaces
{
    public interface ICollects
    {
        [Get("/api/Collect/GetCollecCount")]
        Task<int> GetCollecCount(CollectCountModel collectCount);
        
        [Get("/api/Activity/Getctivities")]
        Task<List<Models.Activity>> GetActivities();

        [Post("/api/Collect/GetCollectsCyclePaidCount")]
        Task<List<Member>> GetCollectsCyclePaidCount(List<Member> members);
    }
}
