using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectorService.MapperProfile
{
    public class CollectorProfile : AutoMapper.Profile
    {
        public CollectorProfile()
        {
            CreateMap<Db.Collector, Models.Collector>();
            CreateMap<Models.Collector, Db.Collector>();
        }
    }
}
