using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.CollectorService.MapperProfile
{
    public class GenderProfile : AutoMapper.Profile
    {
        public GenderProfile()
        {
            CreateMap<Db.Gender, Models.Gender>();
            CreateMap<Models.Gender, Db.Gender>();
        }
    }
}
