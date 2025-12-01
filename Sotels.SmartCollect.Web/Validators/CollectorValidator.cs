using FluentValidation;

namespace Sotels.SmartCollect.Web.Validators
{
    public class CollectorValidator: AbstractValidator<Models.Collector>
    {
        public CollectorValidator()
        {
            RuleFor(x => x.Contactpersonlastname).NotEmpty().WithMessage("Le nom est obligatoire.");

            RuleFor(x => x.Contactpersonfirstname).NotEmpty().WithMessage("Le prénom est obligatoire.");

            RuleFor(x => x.Agencyid).NotEmpty().WithMessage("L'agence est obligatoire.");

            RuleFor(x => x.Gendercode).NotEmpty().WithMessage("Le sexe est obligatoire.");

            RuleFor(x => x.Localisation).NotEmpty() .WithMessage("La localisation est obligatoire.");

            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("L'identifiant est obligatoire.")
                .Must(NotContainSpaces).WithMessage("L'identifiant ne doit pas contenir d'espaces.")
                .Length(6, 20).WithMessage("Le mot de passe doit contenir entre 6 et 20 caractères."); 

            RuleFor(x => x.Tel1).NotEmpty().WithMessage("Mobile est obligatoire.");

            When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
            {
                RuleFor(user => user.Email).EmailAddress().WithMessage("Veuillez entrer une adresse e-mail valide.");
            });

            When(x => x.CommissioIsfix is true, () => {
                RuleFor(x => x.CommissionAmount).GreaterThan(0).WithMessage("Le montant de commission doit être une valeur supérieure à 0.");
            });

            When(x => x.CommissioIsfix is false, () =>{
                RuleFor(x => x.RateCommission).GreaterThan(0).WithMessage("Le taux de commission doit être une valeur supérieure à 0.");
            });

                
        }

        private bool NotContainSpaces(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            return !username.Contains(' ');
        }
    }
}
