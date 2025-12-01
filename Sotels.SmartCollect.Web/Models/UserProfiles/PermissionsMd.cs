namespace Sotels.SmartCollect.Web.Models.UserProfiles
{
    public enum AccountType
    {
        Undefined,
        Employee,
        Collector,
        Member
    }
    public class PermissionsMd
    {
        public string Module { get; set; }
        public string Droit { get; set; }
        public string Name { get; set; }
        public string Label { get; set; }
        public string Description { get; set; }
    }
}
