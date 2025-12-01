using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.MapperProfile
{
    public class CollectCycleProfile : AutoMapper.Profile
    {

        public CollectCycleProfile()
        {
            CreateMap<Db.Collectcycle, Models.Collectcycle>();
            CreateMap<Models.Collectcycle, Db.Collectcycle>();
        }

    }
}
