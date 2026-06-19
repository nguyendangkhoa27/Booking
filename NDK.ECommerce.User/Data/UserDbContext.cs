using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NDK.ECommerce.Users.Models;

namespace NDK.ECommerce.Users.Data
{
    public class UserDbContext : IdentityDbContext<User,Role, long,IdentityUserClaim<long>, UserRole, IdentityUserLogin<long>, IdentityRoleClaim<long>, IdentityUserToken<long>>
    {
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserDbContext).Assembly);
            modelBuilder.UseOpenIddict();
            base.OnModelCreating(modelBuilder);
            CustomModelBuilder customModelBuilder = new CustomModelBuilder();
            customModelBuilder.Build(modelBuilder);
        }
    }
}
