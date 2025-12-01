namespace Sotels.SmartCollect.Web.Models.Tms
{
    public class TpeCreationResult
    {
        public bool IsSuccess { get; set; }
        public string ResultCode { get; set; }
        public string ErrorMessage { get; set; }
        public virtual IEnumerable<PosMd> pos { get; set; }
        public string PosSN { get; set; }
    }
}
