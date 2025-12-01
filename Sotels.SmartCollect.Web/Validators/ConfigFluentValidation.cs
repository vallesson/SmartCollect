using FluentValidation;

namespace Sotels.SmartCollect.Web.Validators
{
    public static class ConfigFluentValidation
    {
        public static void DataValidation(IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<ZoneValidator>();
            services.AddValidatorsFromAssemblyContaining<CollectorValidator>();
            services.AddValidatorsFromAssemblyContaining<MemberValidator>();
            services.AddValidatorsFromAssemblyContaining<EmployeeValidator>();
            services.AddValidatorsFromAssemblyContaining<ActivityValidator>();
        }
    }
}
