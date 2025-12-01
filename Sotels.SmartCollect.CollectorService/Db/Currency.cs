namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class Currency
    {
        public Currency()
        {
            Country = new HashSet<Country>();
        }

        public string Code { get; set; }
        public string Name { get; set; }
        public string Symbol { get; set; }

        public virtual ICollection<Country> Country { get; set; }
    }
}
