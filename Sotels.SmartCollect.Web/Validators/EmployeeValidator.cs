using FluentValidation;

namespace Sotels.SmartCollect.Web.Validators
{
    public class EmployeeValidator: AbstractValidator<Models.EmployeeModel>
    {
      public  EmployeeValidator()
        {
            RuleFor(x => x.Lastname).NotEmpty().WithMessage("Le nom est obligatoire.");

            RuleFor(x => x.Firstname).NotEmpty().WithMessage("Le prénom est obligatoire.");

            RuleFor(x => x.Mob1).NotEmpty().WithMessage("Mobile est obligatoire.");

            When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
            {
                RuleFor(user => user.Email).EmailAddress().WithMessage("Veuillez entrer une adresse e-mail valide.");
            });

            RuleFor(x => x.Gender).NotEmpty().WithMessage("Le sexe est obligatoire.");
            
            RuleFor(x => x.Login)
                .NotEmpty().WithMessage("L'identifiant est obligatoire.")
                .Must(NotContainSpaces).WithMessage("L'identifiant ne doit pas contenir d'espaces.")
                .Length(6, 20).WithMessage("L'identifiant doit contenir entre 6 et 20 caractères.");
        }
        private bool NotContainSpaces(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            return !username.Contains(' ');
        }
    }
     
}
