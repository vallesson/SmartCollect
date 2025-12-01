using FluentValidation;

namespace Sotels.SmartCollect.Web.Validators
{
    public class ZoneValidator: AbstractValidator<Models.Zone>
    {
        public ZoneValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Le nom est obligatoire");
            RuleFor(x => x.Agencyid).NotEmpty().WithMessage("L'agence est obligatoire");

        }  
    }
}
