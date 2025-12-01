using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Sotels.SmartCollect.Web.Const;
using Sotels.SmartCollect.Web.Data;
using Sotels.SmartCollect.Web.Interfaces;
using Sotels.SmartCollect.Web.Models;
using System.Text;

namespace Sotels.SmartCollect.Web.Services
{
    public class CollectorAccountService : ICollectorAccount
    {
        private readonly UserManager<SmartCollectUserIdentity> _userManager;
        private readonly SignInManager<SmartCollectUserIdentity> _signInManager;
        public CollectorAccountService(SignInManager<SmartCollectUserIdentity> signInManager,  UserManager<SmartCollectUserIdentity> userManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

    

        public async Task<StandardResultModel> LoginCollector(LoginCollectorMd loginCollectorMd)
        {
            var user = await _userManager.FindByNameAsync(loginCollectorMd.Username);
            if (user == null)
            {
                return new StandardResultModel { IsSuccess = false, Message =$"L'utilisateur {loginCollectorMd.Username} n'existe pas.",};
            }         

            var sinResult = await _signInManager.CheckPasswordSignInAsync(user, loginCollectorMd.Password, false);
            if (!sinResult.Succeeded)
            {
                return new StandardResultModel { UserId = user.Id, IsSuccess = false, Message = "Identifiant ou mot de passe invalide.", };
            }

            Nullable<bool> mustChangePassword = user.MustChangePassword;

            if (mustChangePassword.Value)
            {
                return new StandardResultModel { TempPassword = user.TempPassword, UserId = user.Id, IsSuccess = false, Message = "Vous devez changer de mot de passe.", MustChangePassword = true };
            }

            var result = await _signInManager.PasswordSignInAsync(loginCollectorMd.Username, loginCollectorMd.Password, false, lockoutOnFailure: false);
            if (result.Succeeded)
            {

                return new StandardResultModel { IsSuccess = true, Message = "Connecté !!!", UserId = user.Id };
            }
           
            if (result.IsLockedOut)
            {
                Serilog.Log.Warning("User account locked out.");
                return new StandardResultModel { IsSuccess = false, Message = "Compte utilisateur verrouillé.", UserId = user.Id };
            }
            
            return new StandardResultModel { IsSuccess = false, Message = "Tentative de connexion invalide.", UserId = user.Id};
           
        }

        public async Task<StandardResultModel> CreateUserAccount(SmartCollectUserIdentity smartCollectUserIdentity)
        {
            try
            {
                var newuser = await _userManager.FindByNameAsync(smartCollectUserIdentity.UserName);
                if (newuser == null)
                {
                    var result = await _userManager.CreateAsync(smartCollectUserIdentity, smartCollectUserIdentity.TempPassword);
                    await _userManager.AddToRoleAsync(smartCollectUserIdentity, SmartCollectRoles.BasicRole);

                    if (!result.Succeeded)
                    {
                        Serilog.Log.Error(result.Errors.First().Description);
                        return new StandardResultModel {  IsSuccess = false, Message = result.Errors.First().Description };
                    }
                    return new StandardResultModel { IsSuccess = true, UserId = smartCollectUserIdentity.Id, Message = "Utilisateur créé avec succèss" };
                }
                return new StandardResultModel { IsSuccess = false, Message = $"L'utilisateur {smartCollectUserIdentity.UserName} existe déjà." };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.ToString());
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
        }
        
        public async Task<StandardResultModel> ChangePasswordAsync(ChangePassMd changepassword)
        {
            try
            {
                var usertoreset = await _userManager.FindByIdAsync(changepassword.UserId);
                if (usertoreset == null) return new StandardResultModel { IsSuccess = false, Message = String.Empty };
                var userToken = await _userManager.GeneratePasswordResetTokenAsync(usertoreset);
                var resetUserPassCheck = await _userManager.ResetPasswordAsync(usertoreset, userToken, changepassword.NewPassword);
                if (!resetUserPassCheck.Succeeded)
                {
                    var msg = String.Join(Environment.NewLine, resetUserPassCheck.Errors.Select(e => $"{e.Code}-{e.Description}"));
                    Serilog.Log.Error(msg);
                    return new StandardResultModel { IsSuccess = false, Message = msg };
                }
                usertoreset.MustChangePassword = false;
                usertoreset.TempPassword = string.Empty;
                await _userManager.UpdateAsync(usertoreset);
                return new StandardResultModel { IsSuccess = true, Message = "Mot de passe changé" };
            }
            catch (Exception ex)
            {
                Serilog.Log.Error(ex.Message);
                return new StandardResultModel { IsSuccess = false, Message = "Erreur survenue" };
            }
        }
    }
}
