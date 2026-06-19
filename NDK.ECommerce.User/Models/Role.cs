using Microsoft.AspNetCore.Identity;
using NDK.ECommerce.Infrastructure.Models;

namespace NDK.ECommerce.Users.Models
{
    public class Role : IdentityRole<long>, IEntityWithTypedId<long>
    {
        public IList<UserRole> Users { get; set; }
    }
}
