using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Domain.ValueObjects
{
    public sealed record ProductId(Guid Value)
    {
        public static ProductId New() => new(Guid.CreateVersion7());
        public static ProductId From(Guid value) => new(value);
        public override string ToString() => Value.ToString();
    }
}
