using catalog.Domain.Enums;
using catalog.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BuildingBlock.Domain;
using Catalog.Domain.ValueObjects;
using catalog.Domain.Events;
using Catalog.Domain.Exceptions;

namespace catalog.Domain.Entities
{
    public sealed class Product: AggregateRoot<ProductId>
    {
        public ProductName Name { get; private set; } = default!;
        public string? Description { get; private set; }
        public Money Price { get; private set; } = default!;
        public Sku Sku { get; private set; } = default!;
        public int Quantity { get; private set; }
        public ProductStatus Status { get; private set; }
        public Guid CategoryId { get; private set; }

        private Product() { }

        public static Product Create(ProductName name, string? description, Money price, Sku sku, Guid categoryId)
        {
            var product = new Product {
                Id = ProductId.New(),
                Name = name,
                Description = description,
                Price = price,
                Sku = sku,
                Quantity = 0,
                Status = ProductStatus.draft,
                CategoryId = categoryId
            };

            product.AddDomainEvent(new ProductCreated(product.Id, product.Name, product.Sku));
            return product;
        }

        public void ChangePrice(Money newPrice)
        {
            if (newPrice == Price) return;
            Price = newPrice;
            AddDomainEvent(new ProductPriceChanged());
        }

        public void IncreaseStock(int amount)
        {
            if (amount <= 0) throw new InvalidStockAdjustmentException(amount);
            Quantity += amount;
        }

        public void DecreaseStock(int amount)
        {
            if (amount <= 0) throw new InvalidStockAdjustmentException(amount);
            if (amount > Quantity) throw new InsufficientStockException(amount, Quantity);
            Quantity -= amount;
        }

        public void Discontinue()
        {
            if (Status == ProductStatus.discontinued) return;
            Status = ProductStatus.discontinued;
            AddDomainEvent(new ProductDiscontinued());
        }

    }
}
