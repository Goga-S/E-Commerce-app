using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlock.Domain
{
    public abstract class AggregateRoot<TId> : Entity<TId> where TId : notnull
    {
    }
}
