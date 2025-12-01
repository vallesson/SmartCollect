using Sotels.SmartCollect.CollectorService.Models.Tms;

namespace Sotels.SmartCollect.CollectorService.Interfaces
{
    public interface ITmsServices
    {
        Task<(bool value, IEnumerable<Models.Tms.PosMd> pos)> GetAllListPos();
        Task<Models.Tms.PosMd> GetSinglePos(string id);
        Task<Models.Tms.PosMd> GetPosBySerialNumber(string serialnumber);
        Task<Models.Tms.CreateTmsResultModel> CreatePoshistory(Models.Tms.PoshistoryMd poshistory);
        Task<List<Models.Tms.PoshistoryMd>> GetAllListPoshistories();
        Task<List<Models.Tms.PoshistoryMd>> SearchPoshistories(ModelSearchStats modelSearchStats);
        Task<Models.Tms.CreateTmsResultModel> CreatePos(Models.Tms.PosMd pos);
        Task<Models.Tms.CreateTmsResultModel> CreateMultiPos(MultiPos multiPos);
        Task<CreateTmsResultModel> UpdatePos(Models.Tms.PosMd pos);
        Task<CreateTmsResultModel> AffiliationPosagentmulti(List<PosMd> listpos);
        Task<CreateTmsResultModel> DeleteAffiliationPosagent(List<PosMd> pos);
        Task<(bool value, IEnumerable<PosMd> pos)> GetListPosNotAffilied();
        Task<(bool value, PosMd)> GetPosById(string posid);
        Task<(bool IsSucces, IEnumerable<StatusPosMd> statusPosMds)> GetStatusPos();
        Task<(bool value, IEnumerable<PosMd> pos)> SearchPos(ModelSearchStats modelSearchStats);
        Task<List<PosMd>> GetMultiPos(List<PosMd> pos);
    }
}
