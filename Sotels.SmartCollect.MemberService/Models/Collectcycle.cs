using AutoMapper.Configuration.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.Models
{
    public class Collectcycle
    {
        public Guid Collectcycleid { get; set; }
        public Guid Memberid { get; set; }
        public decimal? Stake { get; set; }
        public Guid ActivityId { get; set; }
        public decimal? Negociatedcomission { get; set; }
        public DateTime Cyclesubscriptiondate { get; set; }
        public int? CycledayPaidcount {  get; set; }
        public DateTime EventDate { get; set; }
        public string Name { get; set; }
        public bool IsTontine { get; set; }
        public int Cycledaycount { get; set; }
        public bool Isclosed { get; set; }
        public string Type { get; set; }
        public string Statut { get; set; }
     public string MemberName {  get; set; }    
        public string CyclesubscriptiondateString { get; set; }     
    }
    public class SearchModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Guid Memberid { get; set; }
        public Guid ActivityId { get; set; }
        public Guid Collectorid { get; set; }
        public Guid Collectid { get; set; }
        public Guid? Agencyid { get; set; }
        public Guid? Locationid { get; set; }
        public string? CollectorStatus { get; set; }
        public string? ZoneCode { get; set; }
    }
}
