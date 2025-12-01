using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectService.Models
{
    public class CollectResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Guid CollectId { get; set; }
        public DateTime Collectdate { get; set; }
    }
}
