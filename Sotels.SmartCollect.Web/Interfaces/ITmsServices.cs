using Refit;
using Sotels.SmartCollect.Web.Models;
using Sotels.SmartCollect.Web.Models.Tms;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface ITmsServices
    {
        [Get("/api/Tms/GetStatusPos")]
        Task<List<StatusPosMd>> GetStatusPos();

        [Get("/api/Tms/GetActivePos")]
        Task<List<PosMd>> GetActivePos();
        [Get("/api/Tms/GetListPoshistories")]
        Task<List<PoshistoryMd>> GetListPoshistories();

        [Post("/api/Tms/SearchPoshistories")]
        Task<List<PoshistoryMd>> SearchPoshistories(ModelSearchStats searchModel);

        [Get("/api/Tms/GetAllListPos")]
        Task<IEnumerable<PosMd>> GetAllListPos();

        [Get("/api/Tms/GetListPos")]
        Task<IEnumerable<PosMd>> GetListPos();

        [Get("/api/Tms/GetListLocationsPos")]
        Task<IEnumerable<PosMd>> GetListLocationsPos();

        [Get("/api/Tms/GetSinglePos/{id}")]
        Task<PosMd> GetSinglePos(string id);
        
        [Get("/api/Tms/GetPosBySerialNumber/{serialnumber}")]
        Task<PosMd> GetPosBySerialNumber(string serialnumber);

        [Get("/api/Tms/GetAllListPosByLocation/{id}")]
        Task<IEnumerable<PosMd>> GetAllListPosByLocation(Guid id);

        [Post("/api/Tms/CreatePos")]
        Task<CreateTmsResultModel> CreatePos(PosMd pos);

        [Post("/api/Tms/CreateMultiPos")]
        Task<CreateTmsResultModel> CreateMultiPos(MultiPos multiPos);

        [Post("/api/Tms/CreatePoshistory")]
        Task<CreateTmsResultModel> CreatePoshistory(PoshistoryMd poshistory);

        [Put("/api/Tms/UpdatePos")]
        Task<CreateTmsResultModel> UpdatePos(PosMd pos);

       
    }
}
