using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Sotels.SmartCollect.Web.Data
{
    public class SmatCollectIdentityDbContext : IdentityDbContext<SmartCollectUserIdentity>
    {
        public SmatCollectIdentityDbContext(DbContextOptions<SmatCollectIdentityDbContext> options) : base(options)
        {
        }
    }
}
