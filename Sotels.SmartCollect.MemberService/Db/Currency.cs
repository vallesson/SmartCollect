namespace Sotels.SmartCollect.MemberService.Db
{
    public class Currency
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
