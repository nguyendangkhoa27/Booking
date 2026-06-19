using Microsoft.EntityFrameworkCore;
using NDK.ECommerce.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDK.ECommerce.Infrastructure.Data
{
    public class Repository<T> : RepositoryWithTypedId<T, long>, IRepository<T> where T : class, IEntityWithTypedId<long>
    {
        public Repository(DbContext context) : base(context)
        {
        }
    }
}
