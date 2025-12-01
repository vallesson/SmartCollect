using Refit;

namespace Sotels.SmartCollect.MemberService.Interfaces
{
    public interface ICollectors
    {
        [Get("/api/Collector/GetAllCollectors")]
        Task<IEnumerable<Models.Collector>> GetAllCollector();

        [Get("/api/MasterData/GetZones")]
        Task<List<Models.Zone>> GetZones();

    }
}
