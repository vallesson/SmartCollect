using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.MapperProfile
{
    public class CountryProfile : AutoMapper.Profile
    {
        public CountryProfile()
        {
            CreateMap<Db.Country, Models.Country>();
            CreateMap<Models.Country, Db.Country>();
        }
    }
}
