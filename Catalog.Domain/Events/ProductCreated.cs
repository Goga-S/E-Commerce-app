using BuildingBlock.Domain;
using catalog.Domain.ValueObjects;
using Catalog.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catalog.Domain.Events
{
    public sealed record ProductCreated(ProductId ProductId, ProductName Name, Sku Sku) : IDomainEvent
    {
        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
    }
}
