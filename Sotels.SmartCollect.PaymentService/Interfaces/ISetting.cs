using Sotels.SmartCollect.PaymentService.Models;

namespace Sotels.SmartCollect.PaymentService.Interfaces
{
    public interface ISetting
    {
        Task<List<SettingApiPaymentMd>> GetListSetting();
        Task<SettingApiPaymentMd> CreateSeting(Models.SettingApiPaymentMd settingApiPaymentMd);
        Task<StandardResult> UpdateSeting(Models.SettingApiPaymentMd settingApiPaymentMd);
        Task<StandardResult> PostSeting(Models.SettingApiPaymentMd settingApiPaymentMd);

        Task<SettingApiPaymentMd> GetsingleListSetting(Guid code);



    }
}
