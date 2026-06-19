using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NDK.ECommerce.Infrastructure.Data;
using NDK.ECommerce.Users.Models;

namespace NDK.ECommerce.Users.Data
{
    public class CustomModelBuilder : ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().ToTable("Core_User");
            modelBuilder.Entity<Role>().ToTable("Core_Role");
            modelBuilder.Entity<IdentityUserClaim<long>>(b =>
            {
                b.HasKey(uc => uc.Id);
                b.ToTable("Core_UserClaim");
            });

            modelBuilder.Entity<IdentityRoleClaim<long>>(b =>
            {
                b.HasKey(rc => rc.Id);
                b.ToTable("Core_RoleClaim");
            });

            modelBuilder.Entity<IdentityUserLogin<long>>(b =>
            {
                b.ToTable("Core_UserLogin");
            });

            modelBuilder.Entity<IdentityUserToken<long>>(b =>
            {
                b.ToTable("Core_UserToken");
            });
            modelBuilder.Entity<UserRole>(b =>
            {
                b.HasKey(x => new { x.UserId, x.RoleId });
                b.HasOne(x => x.User).WithMany(x => x.Roles).HasForeignKey(x => x.UserId);
                b.HasOne(x => x.Role).WithMany(x => x.Users).HasForeignKey(x => x.RoleId);
                b.ToTable("Core_UserRole");
            });
           
        }

    }
}
