using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Models;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface ICollectorAccount
    {
        Task<StandardResultModel> LoginCollector(Models.LoginCollectorMd loginCollectorMd);
        Task<StandardResultModel> ChangePasswordAsync(ChangePassMd changepassword);
        Task<StandardResultModel> CreateUserAccount(SmartCollectUserIdentity  smartCollectUserIdentity);
    }
}
