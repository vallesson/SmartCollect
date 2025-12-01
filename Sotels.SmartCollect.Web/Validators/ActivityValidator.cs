using FluentValidation;

namespace Sotels.SmartCollect.Web.Validators
{
    public class ActivityValidator: AbstractValidator<Models.Collects.Activity>
    {
        public ActivityValidator() 
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Le nom du est obligatoire");

            RuleFor(x => x.Amount)
               .GreaterThan(0)
               .WithMessage("Le montant doit être une valeur supérieure à 0");
        }  
    }
}
