using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectorService.Models
{
    public class CollectorModelResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Guid IdCollector { get; set; }
        public Collector Collector { get; set; }
    }
}
