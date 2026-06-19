using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDK.ECommerce.Infrastructure.Models
{
    public interface IEntityWithTypedId<TId>
    {
        TId Id { protected set; get; }
    }
}
