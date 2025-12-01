using Sotels.SmartCollect.Web.Validators;
using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.Web.Models
{
    public class EmployeeModel
    {
        public Guid? Agencyid { get; set; }
        public Guid? Locationid { get; set; }
        public string? Zonecode { get; set; }
        public Guid Idemployee { get; set; }
        public string Ididentity { get; set; } = null!;

        public string Firstname { get; set; } = null!;

       
        public string Lastname { get; set; } = null!;
        public string Statuemploye { get; set; } = null!;
        
        public string? Email { get; set; } = null!;
        public string? Job { get; set; }
        public string? Address { get; set; } = null!;
       
        public string Mob1 { get; set; } = null!;
        public string Gender { get; set; } = null!;
        
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool Isactive { get; set; }
        public bool MustChangePassword { get; set; } = false;
        public string? LocationName { get; set; } = null!;
        public string? AgencyName { get; set; }
        public string? ZonName { get; set; } = null!;
        public string? FullName { get; set; } = null!;

        public Guid? AgencyidUserCurrent { get; set; }
        public Guid? LocationidUserCurrent { get; set; }
        public string? ZonecodeUserCurrent { get; set; }
    }
    public class FileEmployeeImage
    {
        public IFormFile file { get; set; }
        public string Employees { get; set; }
    }
}
