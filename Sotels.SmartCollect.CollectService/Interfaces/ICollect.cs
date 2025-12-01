using Sotels.SmartCollect.CollectService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectService.Interfaces
{
   public interface ICollect
    {
        Task<ZoneResultModel> CreateZone(Models.Zone zone);
        Task<ZoneResultModel> UpdateZone(Models.Zone zone);
        Task<(bool IsSuccess, IEnumerable<Zone> zones)> GetAllZone();
        Task<(bool IsSuccess, Zone zone)> GetOneZone( string id);

        //------------------------------------------------------------------//

        Task<CollectResultModel> CreateCollect(Models.Collect collect);
        Task<CollectResultModel> CreateMultiplCollect(List<Models.Collect> collect);
        int GetCollectCountAsync(CollectCountModel collectCountModel);
        Task<List<Member>> GetCollectsCyclePaidCount(List<Member> members);

    }
}
