using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Interfaces;

namespace Sotels.SmartCollect.Web.Areas.Identity.Pages.Account
{
    [AllowAnonymous]
    public class ResetPasswordModel : PageModel
    {
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly Icollector _icollector;
        private readonly Imember _member;
        public ResetPasswordModel(Icollector icollector, UserManager<SmartCollectUserIdentity> userManager, Imember imember)
        {
            _icollector = icollector;
            _userManager = userManager;
            _member = imember;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [DisplayName("Identifiant:")]
            [Required(ErrorMessage = "Entrer l'identifiant")]
            public string Username { get; set; }
            public string Email { get; set; }

            [Display(Name = "Mot de passe:")]
            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            [Display(Name = "Confirmer mot de passe:")]
            public string ConfirmPassword { get; set; }

            public string Code { get; set; }
        }

        public IActionResult OnGet(string code = null)
        {
            if (code == null)
            {
                return BadRequest("A code must be supplied for password reset.");
            }
            else
            {
                Input = new InputModel
                {
                    Code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code))
                };
                return Page();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {


            var user = await _userManager.FindByNameAsync(Input.Username);

            if (Input.Password.Length < 8)
            {
                ModelState.AddModelError(string.Empty, "Au moins 8 caractères.");
                return Page();
            }
            string PasswordPattern = @"^(?=.*[0-9])(?=.*[!@#$%^&*])[0-9a-zA-Z!@#$%^&*0-9]{10,}$";

            bool resl = Regex.IsMatch(Input.Password, PasswordPattern);

            if (!resl)
            {
                ModelState.AddModelError(string.Empty, "Une lettre minuscule.Une lettre majuscule. Un chiffre.Un Caractère spécial. ");
                return Page();
            }


            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "L'utilisateur " + Input.Username + " n'existe pas.");
                return Page();
                // Don't reveal that the user does not exist
                //  return RedirectToPage("./ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                if (user.MustChangePassword)
                {
                    user.MustChangePassword = false;
                    user.TempPassword = String.Empty;

                    var collector = await _icollector.GetCollectorByLogin(Input.Username);

                    if ( collector.Collectorid != Guid.Empty)
                    {
                        Models.Collector collector1 = new Models.Collector()
                        {
                            Collectorid = collector.Collectorid,
                            Name = collector.Name,
                            Collectorcode = collector.Collectorcode,
                            Contactpersonlastname = collector.Contactpersonlastname,
                            Contactpersonfirstname = collector.Contactpersonfirstname,
                            Gendercode = collector.Gendercode,
                            Contactpersondob = collector.Contactpersondob,
                            Nationnality = collector.Nationnality,
                            Tel1 = collector.Tel1,
                            Tel2 = collector.Tel2,
                            Ididentity = collector.Ididentity,
                            Password = string.Empty,
                            Login = collector.Login,
                            Email = collector.Email,
                            Isactive = collector.Isactive,
                            Mustchangepass = false,
                            Maxallowedamountperday = collector.Maxallowedamountperday
                        };

                        await _icollector.UpdateCollector(collector1);

                    }
                    else
                    {
                        var memb = await _member.GetMemberByLogin(Input.Username);
                        if (memb.Memberid != Guid.Empty)
                        {
                            memb.Password = string.Empty;
                            memb.Mustchangepass = false;
                            var res = await _member.ResetPassword(memb);
                        }
                    }

                    await _userManager.UpdateAsync(user);

                }
                return RedirectToPage("./Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return Page();
        }
    }
}
