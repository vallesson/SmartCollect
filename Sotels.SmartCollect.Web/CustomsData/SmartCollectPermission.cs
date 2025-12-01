namespace Sotels.SmartCollect.Web.CustomsData
{
    public class SmartCollectPermission
    {
        public string Label { get; set; }
        public string Module { get; set; }
        public IEnumerable<ACE> Claims { get; set; }
    }
    public class AccessEntry
    {
        public string Label { get; set; }
        public string Module { get; set; }
        public ACE Right { get; set; }
    }
    public class ACE
    {
        public string Label { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
  

    public class DefaultRole
    {
        public string Label { get; set; }
        public string Name { get; set; }
    }
}
