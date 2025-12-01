using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models.Auth2FA;

namespace Sotels.SmartCollect.Web.Areas.Identity.Pages.Account
{
    public class LoginTwoStepModel : PageModel
    {
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly IAuthent2FA _authent2FA;
        public LoginTwoStepModel(IAuthent2FA authent2FA, SignInManager<SmartCollectUserIdentity> signInManager, UserManager<SmartCollectUserIdentity> userManager)
        {
            _authent2FA = authent2FA;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public string ReturnUrl { get; set; }

        [BindProperty]
        public string Username { get; set; }
        [BindProperty]
        public string Code { get; set; }
        [BindProperty]
        public string Password { get; set; }

        //* Les 6 code à saissir
        [BindProperty]
        public string Otp1 { get; set; }
        [BindProperty]
        public string Otp2 { get; set; }
        [BindProperty]
        public string Otp3 { get; set; }

        [BindProperty]
        public string Otp4 { get; set; }
        [BindProperty]
        public string Otp5 { get; set; }
        [BindProperty]
        public string Otp6 { get; set; }

        public void OnGet(string returnUrl = null)
        {

            Username = TempData["Username"] as string;
            Password = TempData["Password"] as string;
            returnUrl ??= Url.Content("~/");
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            Code = $"{Otp1}{Otp2}{Otp3}{Otp4}{Otp5}{Otp6}";

            if (string.IsNullOrEmpty(Code) || Code.Length != 6)
            {
                ModelState.AddModelError(string.Empty, "Veuillez entrer un code valide.");
                return Page();
            }

            bool isVerified = await _authent2FA.VerifyTwoFactorAuthentication(new TwoStepLoginViewModel { Code = Code, Username = Username });
            if (isVerified)
            {
                var user = await _userManager.FindByNameAsync(Username);
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "L'utilisateur " + Username + " n'existe pas.");
                    return Page();
                }
                var sinResult = await _signInManager.CheckPasswordSignInAsync(user, Password, false);

                if (!sinResult.Succeeded)
                {
                    ModelState.AddModelError(string.Empty, "Identifiant ou mot de passe invalide.");
                    return Page();
                }

                var result = await _signInManager.PasswordSignInAsync(Username, Password, false, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    Serilog.Log.Information("User logged in.");
                    Serilog.Log.Error(result.ToString());
                    return LocalRedirect(returnUrl);
                }

                if (result.IsLockedOut)
                {
                    Serilog.Log.Information("User account locked out.");
                    return RedirectToPage("./Lockout");
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return Page();
                }

            }

            ModelState.AddModelError("", "Code invalide");
            return Page();
        }
    }
}
