using Sotels.SmartCollect.CollectService.Models;

namespace Sotels.SmartCollect.CollectService.Interfaces
{
    public interface IActivity
    {
        Task<ResultModel> CreateActivity(Models.Activity activity);
        Task<ResultModel> UpdateActivity(Models.Activity activity);
        Task<List<Models.Activity>> GetActivities();
        Task<List<Models.Activity>> GetAllActivitiesPending(Guid memberid);
        Task<List<Models.Activity>> GetMembersActivities(Guid memberid);
        Task<Models.Activity> GetSingleActivity(Guid id);
        Task<List<Models.Activity>> GetActivitiesExpireded();
        Task<ResultModel> ClosingCollectCycles(List<string> activityIdstring );
        Task<ResultModel> DesableActivities(List<string> activityIdstring );
    }
}
