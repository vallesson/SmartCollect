using Refit;
using Sotels.SmartCollect.MemberService.Models;

namespace Sotels.SmartCollect.MemberService.Interfaces
{
    public interface ISmartCollectWeb
    {
        [Post("/api/Collector/CreateUserAccount")]
        Task<StandartResult> CreateUserAccount(SmartCollectUserIdentity smartCollectUserIdentity);
    }
}
