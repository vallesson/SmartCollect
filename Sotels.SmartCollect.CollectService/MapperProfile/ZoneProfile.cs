using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectService.MapperProfile
{
    public class ZoneProfile : AutoMapper.Profile
    {
        public ZoneProfile()
        {
            CreateMap<Db.Zone, Models.Zone>();
            CreateMap<Models.Zone, Db.Zone>();
        }
    }
}
