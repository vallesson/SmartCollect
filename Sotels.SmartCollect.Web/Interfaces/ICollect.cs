using Refit;
using Sotels.SmartCollect.Web.Models;
using System.Diagnostics;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface ICollect
    {
        [Get("/api/Activity/Getctivities")]
        Task<List<Models.Collects.Activity>> Getctivities();

        [Get("/api/Activity/GetSingleActivity/{id}")]
        Task<Models.Collects.Activity> GetSingleActivity(Guid id);
        
        [Get("/api/Activity/GetAllActivitiesPending/{memberid}")]
        Task<List<Models.Collects.Activity>> GetAllActivitiesPending(Guid memberid);

        [Post("/api/Activity/CreateActivity")]
        Task<StandardResultModel> CreateActivity(Models.Collects.Activity activity);
        
        [Post("/api/Activity/UpdateActivity")]
        Task<StandardResultModel> UpdateActivity(Models.Collects.Activity activity);

        [Get("/api/Activity/GetMembersActivities/{id}")]
        Task<List<Models.Collects.Activity>> GetMembersActivities(Guid id);
        
        
    }
}
