using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Sotels.SmartCollect.Web.Data;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using IdentityModel;

namespace Sotels.SmartCollect.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class LoginModel : PageModel
    {
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(SignInManager<SmartCollectUserIdentity> signInManager,
            ILogger<LoginModel> logger,
            UserManager<SmartCollectUserIdentity> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        public string ReturnUrl { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public class InputModel
        {

            [Required(ErrorMessage = "Entrer l'identifiant.")]
            [Display(Name = "Identifiant:")]
            public string Username { get; set; }

            [Display(Name = "Mot de passe")]
            [Required(ErrorMessage = "Entrer le mot de passe.")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Display(Name = "Remember me?")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            // Clear the existing external cookie to ensure a clean login process
            //await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            var user = await _userManager.FindByNameAsync(Input.Username);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "L'utilisateur " + Input.Username + " n'existe pas.");
                return Page();
            }

            var sinResult = await _signInManager.CheckPasswordSignInAsync(user, Input.Password, false);

            if (!sinResult.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "Identifiant ou mot de passe invalide.");
                return Page();
            }

            Nullable<bool> mustChangePassword = user.MustChangePassword;

            if (mustChangePassword.Value)
            {
                await _signInManager.SignOutAsync();
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                return RedirectToPage("./ResetPassword", new { code = code });
            }

            if (user.TwoFactorEnabled)
            {
                TempData["Username"] = Input.Username;
                TempData["Password"] = Input.Password;
                return RedirectToPage("./LoginTwoStep");
            }

            // This doesn't count login failures towards account lockout
            // To enable password failures to trigger account lockout, set lockoutOnFailure: true
            var result = await _signInManager.PasswordSignInAsync(Input.Username, Input.Password, Input.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {

                var userCalims = await _userManager.GetClaimsAsync(user);
                var identity = new ClaimsIdentity(userCalims, CookieAuthenticationDefaults.AuthenticationScheme, JwtClaimTypes.PreferredUserName, JwtClaimTypes.Role);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
                _logger.LogInformation("User logged in.");
                return LocalRedirect(returnUrl);
            }



            if (result.IsLockedOut)
            {
                _logger.LogWarning("User account locked out.");
                return RedirectToPage("./Lockout");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                return Page();
            }



            // If we got this far, something failed, redisplay form
            return Page();
        }
    }
}
