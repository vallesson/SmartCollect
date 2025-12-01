using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models.Auth2FA;

namespace Sotels.SmartCollect.Web.Controllers
{
    [Authorize]
    public class TwoFactorAuthController : Controller
    {

        private readonly IAuthent2FA _authent2FA;
        public TwoFactorAuthController( IAuthent2FA authent2FA)
        {
            _authent2FA = authent2FA;
        }
        // GET: TwoFactorAuthController
        public ActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> EnableAuthenticator()
        {

            EnableAuthenticatorViewModel model = new()
            {
                Username = User.Identity.Name
            };

            (string secretKey, string qrCodeUrl) = await _authent2FA.GenerateTwoFactorInfo(model.Username);

            model.SecretKey = secretKey;

            model.AuthenticatorUri = qrCodeUrl;

            return PartialView("EnableAuthenticator", model);
        }

        [HttpPost]
        public async Task<IActionResult> EnableAuthention([FromBody] EnableAuthenticatorViewModel request)
        {

            if (string.IsNullOrWhiteSpace(request.Code))
            {
                return Ok(new { isSuccess = false, errorMessage = $"Saisir le code." });
            }
            var res = await _authent2FA.EnableAuthenticator(request);

            if (res)
            {
                return Ok(new { isSuccess = true, errorMessage = $"" });
            }
            return Ok(new { isSuccess = false, errorMessage = $"Code invalide" });

        }

        public async Task<IActionResult> DisableAuthenticator()
        {          
            await _authent2FA.DisableAuthenticator(User.Identity.Name);
            return RedirectToAction("Index", "Home");
        }
    }
}
