using Sotels.SmartCollect.Web.Models.Auth2FA;

namespace Sotels.SmartCollect.Web.Interfaces
{
    public interface IAuthent2FA
    {
        Task<(string secretKey, string qrCodeUrl)> GenerateTwoFactorInfo(string username);
        Task<bool> EnableAuthenticator(EnableAuthenticatorViewModel model);
        Task<bool> DisableAuthenticator(string username);
        Task<bool> VerifyTwoFactorAuthentication(TwoStepLoginViewModel request);
    }
}
