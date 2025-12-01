using FluentValidation;

namespace Sotels.SmartCollect.Web.Validators
{
    public class MemberValidator: AbstractValidator<Models.Member>
    {
        public MemberValidator() 
        {
            RuleFor(x => x.Contactpersonlastname).NotEmpty().WithMessage("Le nom est obligatoire.");

            RuleFor(x => x.Contactpersonfirstname).NotEmpty().WithMessage("Le prénom est obligatoire.");      

            RuleFor(x => x.Gendercode).NotEmpty().WithMessage("Le sexe est obligatoire.");          

            RuleFor(x => x.Nationnality).NotEmpty().WithMessage("La nationalité est obligatoire.");

            RuleFor(x => x.Zonecode).NotEmpty().WithMessage("La zone est obligatoire.");

            RuleFor(x => x.IdentityDocumentReference).NotEmpty().WithMessage("La référence pièce est obligatoire.");

            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("L'identifiant est obligatoire")
                .Must(NotContainSpaces).WithMessage("L'identifiant ne doit pas contenir d'espaces.")
                .Length(6, 20).WithMessage("Le mot de passe doit contenir entre 6 et 20 caractères.");

            RuleFor(x => x.Tel1).NotEmpty().WithMessage("Mobile est obligatoire.");

            When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
            {
                RuleFor(user => user.Email).EmailAddress().WithMessage("Veuillez entrer une adresse e-mail valide.");
            });
        }

        private bool NotContainSpaces(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            return !username.Contains(' ');
        }
    }
}
