using Refit;
using Sotels.SmartCollect.PaymentService.Models;

namespace Sotels.SmartCollect.PaymentService.Interfaces
{
    public interface ICollects
    {
       
        [Post("/api/Collect/CreateCollect")]
        Task<CollectResultModel> CreateCollect(Collect collect);
        
        [Post("/api/Collect/CreateMultiplCollect")]
        Task<CollectResultModel> CreateMultiplCollect(List<Collect> collect);

        [Get("/api/Activity/GetSingleActivity/{id}")]
        Task<Models.Activity> GetSingleActivity(Guid id);

        [Get("/api/Activity/Getctivities")]
        Task<List<Models.Activity>> Getctivities();

        [Post("/api/Activity/UpdateActivity")]
        Task<CollectResultModel> UpdateActivity(Models.Activity activity);
    }
}
