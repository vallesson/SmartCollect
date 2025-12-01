using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.Web.Models.UserProfiles
{
    public class UserProfileVM
    {
        public string Id { get; set; }
        [Display(Name = "Nom*:")]
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Name { get; set; }
        public string Label { get; set; }
    }
    public class ProfileMemberVM
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Name { get; set; }
        public string Username { get; set; }
        public string Firstname { get; set; }
        [Required(ErrorMessage = "Sélectionner un membre")]
        public string Id { get; set; }
    }
    public class AccessEntryVM
    {
        public string Label { get; set; }
        public string Module { get; set; }
        public ACE Right { get; set; }
    }


    public class ACE
    {
        public string Label { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class ProfilePermissionVM
    {
        public string Label { get; set; }
        public string Module { get; set; }
        public IEnumerable<ACE> Claims { get; set; }
    }
    public class Profiles
    {
        [Required(ErrorMessage = "Sélectionner un profil")]
        public string Id { get; set; }
        public string Name { get; set; }
    }
    public class CaissierByProfile
    {
        public string ProfileId { get; set; }
        public Guid AgencyId { get; set; }
    }
}
