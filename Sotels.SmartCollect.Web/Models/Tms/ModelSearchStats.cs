namespace Sotels.SmartCollect.Web.Models.Tms
{
    public class ModelSearchStats
    {
        public DateTime datedebut { get; set; }
        public DateTime datefin { get; set; }
        public string SerialNumber { get; set; }
        public bool SerachByDate { get; set; }
        public Guid LocationId { get; set; }
        public Guid Vendorid { get; set; }
        public Guid Gameevntid { get; set; }
        public Guid AgencyId { get; set; }
        public string Login { get; set; }
    }
    public class CreateTmsResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string ResultCode { get; set; }
    }
}
