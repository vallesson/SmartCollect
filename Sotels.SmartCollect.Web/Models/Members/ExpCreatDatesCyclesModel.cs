namespace Sotels.SmartCollect.Web.Models.Members
{
    public class ExpCreatDatesCyclesModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public bool Isclosed { get; set; }
        public decimal? Stake { get; set; }
        public DateTime DateexpirationCycle { get; set; }
        public DateTime SuscribtionDayCycle { get; set; }
    }
}
