using Microsoft.EntityFrameworkCore;

namespace NDK.ECommerce.Infrastructure.Data
{
    public interface ICustomModelBuilder
    {
        public void Build(ModelBuilder modelBuilder);
    }
}
