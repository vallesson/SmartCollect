using FileHelpers;

namespace Sotels.SmartCollect.Web.Models.Tms
{
    [DelimitedRecord(",")]
    [IgnoreEmptyLines()]
    [IgnoreFirst]
    public class TpeToUpload
    {
        [FieldOrder(1)]
        public string Serialnumber { get; set; }
        [FieldOrder(2)]
        public string Imei { get; set; }
        [FieldOrder(3)]
        public string Locationstatuscode { get; set; }
    }
    public class LocationTpeToUpload
    {
        public string Code { get; set; }
        public string Serialnumber { get; set; }

    }
    public class UploadAgentDocFiles
    {
        public IFormFile File { get; set; }
        public string AgentdocumentMd { get; set; }
        public string Location { get; set; }
        public string Agency { get; set; }
        public string Zone { get; set; }    
        public string PosList { get; set; }
    }
}
