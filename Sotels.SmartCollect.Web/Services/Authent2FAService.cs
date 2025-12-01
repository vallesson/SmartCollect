using Microsoft.AspNetCore.Identity;
using OtpNet;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models.Auth2FA;
using System.Text;

namespace Sotels.SmartCollect.Web.Services
{
    public class Authent2FAService : IAuthent2FA
    {
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly ILogger<Authent2FAService> _logger;
        public Authent2FAService(SignInManager<SmartCollectUserIdentity> signInManager, ILogger<Authent2FAService> logger, UserManager<SmartCollectUserIdentity> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task<bool> DisableAuthenticator(string username)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(username);
                if (user != null)
                {
                    user.SecretKey = string.Empty;
                    user.TwoFactorEnabled = false;
                    await _userManager.UpdateAsync(user);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return false;
            }
        }

        public async Task<bool> EnableAuthenticator(EnableAuthenticatorViewModel model)
        {
            try
            {
                var totp = new Totp(Base32Encoding.ToBytes(model.SecretKey));
                var verified = totp.VerifyTotp(model.Code, out _, new VerificationWindow(5, 5)); // Adjust window size as needed
                if (verified)
                {
                    var userDb = await _userManager.FindByNameAsync(model.Username);
                    if (userDb != null)
                    {
                        userDb.SecretKey = model.SecretKey;
                        userDb.TwoFactorEnabled = true;
                        await _userManager.UpdateAsync(userDb);
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return false;
            }

        }

        public async Task<(string secretKey, string qrCodeUrl)> GenerateTwoFactorInfo(string username)
        {
            try
            {
                const string validChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
                var random = new Random();

                // Generate a random secret key
                var secretKeyBuilder = new StringBuilder(16);
                for (int i = 0; i < 16; i++)
                {
                    secretKeyBuilder.Append(validChars[random.Next(validChars.Length)]);
                }

                var secretKey = secretKeyBuilder.ToString();
                var encodedUsername = Uri.EscapeDataString(username);
                var qrCodeUrl = $"otpauth://totp/{encodedUsername}?secret={secretKey}&issuer=SmartCollect";

                return (secretKey, qrCodeUrl);
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return (string.Empty, string.Empty);
            }

        }

        public async Task<bool> VerifyTwoFactorAuthentication(TwoStepLoginViewModel model)
        {
            try
            {
                var user = await _userManager.FindByNameAsync(model.Username); ;

                if (user != null && !string.IsNullOrEmpty(user.SecretKey) && !string.IsNullOrEmpty(model.Code))
                {
                    var totp = new Totp(Base32Encoding.ToBytes(user.SecretKey));
                    var verifed = totp.VerifyTotp(model.Code, out _, new VerificationWindow(5, 5)); // Adjust window size as needed
                    return verifed;
                }
                return false;
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return false;
            }

        }

    }
}
