namespace Sotels.SmartCollect.PaymentService.Db
{
    public class SettingApiPayment
    {
        public Guid SettingApiPaymentId { get; set; }
        public string CountryIsoCode { get; set; }
        public Guid MerchantId { get; set; }
        public string ApiKey { get; set; }
        public decimal ReversalRate { get; set; }
        public string CountryCode { get; set; }
    }

}
