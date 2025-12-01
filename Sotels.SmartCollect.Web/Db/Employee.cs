using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.Web.Db
{
    public partial class Employee
    {
        public Guid Idemployee { get; set; }
        public string Ididentity { get; set; } = null!;
        public string Firstname { get; set; } = null!;
        public string Lastname { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Job { get; set; }
        public string Address { get; set; } = null!;
        public string Mob1 { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public string Login { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool Isactive { get; set; }
        public Guid? Agencyid { get; set; }
        public Guid? Locationid { get; set; }
        public string? Zonecode { get; set; }
    }
}
