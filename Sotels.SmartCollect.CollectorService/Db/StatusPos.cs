namespace Sotels.SmartCollect.CollectorService.Db
{
    public partial class StatusPos
    {
        public StatusPos() {
            Pos = new HashSet<Pos>();
        }  
        public string StatusPosCode { get; set; }
        public string Value { get; set; }
        public virtual ICollection<Pos> Pos { get; set; }
    }
}
