using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectService.Models
{
    public class ExpCreatDatesCyclesModel
    {

        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int Cycledaycount { get; set; }
        public bool Isclosed { get; set; }
        public decimal? Stake { get; set; }
        public DateTime DateexpirationCycle { get; set; }
        public DateTime SuscribtionDayCycle { get; set; }
    }
}
