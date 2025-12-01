using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sotels.SmartCollect.MemberService.MapperProfile
{
    public class MemberProfile : AutoMapper.Profile
    {
      
            public MemberProfile()
            {
                CreateMap<Db.Member, Models.Member>();
                CreateMap<Models.Member, Db.Member>();
            }
        
    }
}
