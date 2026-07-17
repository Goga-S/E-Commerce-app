using catalog.Domain.Enums;
using catalog.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catalog.Domain.Entities
{
    public sealed class Product
    {
        public Guid Id { get; private set; }
        public ProductName Name { get; private set; } = default!;
        public string? Description { get; private set; }
        public Money Price { get; private set; } = default!;
        public Sku Sku { get; private set; } = default!;
        public int Quantity { get; private set; };
        public ProductStatus Status { get; private set; }
        public Guid CategoryId { get; private set; }

        private Product() { }

        public static Product Create(ProductName name, string? description, Money price, Sku sku, Guid categoryId)
        {
            var product = new Product {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                Price = price,
                Sku = sku,
                Quantity = 0,
                Status = ProductStatus.draft,
                CategoryId = categoryId
            };

            //product.AddDomainEvent(new ProductCreated(product.Id));
            return product;
        }

    }
}
