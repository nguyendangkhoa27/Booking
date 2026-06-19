using NDK.ECommerce.Infrastructure.Models;
using Microsoft.IdentityModel;
using Microsoft.AspNetCore.Identity;

namespace NDK.ECommerce.Users.Models
{
    public class User : IdentityUser<long>, IEntityWithTypedId<long>
    {
        public string FullName { get; set; }
        public bool IsActive { get; set; }
        public IList<UserRole> Roles { get; set; } = new List<UserRole>();

    }
}
