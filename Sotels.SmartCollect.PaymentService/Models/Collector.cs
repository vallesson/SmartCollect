namespace Sotels.SmartCollect.PaymentService.Models
{
    public class Collector
    {
        public Guid Collectorid { get; set; }
        public decimal CommissionAmount { get; set; }
        public decimal Amount { get; set; }
        public bool CommissioIsfix { get; set; }
        public bool Isactive { get; set; }
        public string Contactpersonlastname { get; set; }
        public string Contactpersonfirstname { get; set; }
    }
    public class Zone
    {
        public string Zonecode { get; set; }
        public string Name { get; set; }
        public string StatusString { get; set; }
        public string CollectorName { get; set; }
        public Guid Collectorid { get; set; }
    }
}
