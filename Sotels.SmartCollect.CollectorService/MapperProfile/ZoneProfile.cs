namespace Sotels.SmartCollect.CollectorService.MapperProfile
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
