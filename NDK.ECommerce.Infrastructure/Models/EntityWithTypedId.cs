using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDK.ECommerce.Infrastructure.Models
{
    public class EntityWithTypedId<TId> : IEntityWithTypedId<TId>
    {
        public virtual TId Id { get; set; }
    }
}
