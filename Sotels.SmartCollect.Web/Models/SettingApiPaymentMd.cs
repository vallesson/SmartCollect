using System.ComponentModel.DataAnnotations;

namespace Sotels.SmartCollect.Web.Models
{
    public class SettingApiPaymentMd
    {
        public Guid SettingApiPaymentId { get; set; }
        [Required(ErrorMessage = "CountryIsoCode est obligatoire")]
        public string CountryIsoCode { get; set; }
        
        public Guid MerchantId { get; set; }
        [Required(ErrorMessage = "ApiKey est obligatoire")]
        public string ApiKey { get; set; }
        [Required(ErrorMessage = "ReversalRate est obligatoire")]
        public decimal ReversalRate { get; set; }
        [Required(ErrorMessage = "MerchantId est obligatoire")]
        public string MerchantIdString { get; set; }
        [Required(ErrorMessage = "Code pays est obligatoire")]
        public string CountryCode { get; set; }
    }
}
