using System;
using System.Collections.Generic;

namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Employee
    {
        public Guid Idemployee { get; set; }
        public string Ididentity { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Email { get; set; }
        public string Job { get; set; }
        public string Address { get; set; }
        public string Mob1 { get; set; }
        public string Gender { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public bool Isactive { get; set; }
        public Guid? Agencyid { get; set; }
        public Guid? Locationid { get; set; }
        public string? Zonecode { get; set; }
    }
}
