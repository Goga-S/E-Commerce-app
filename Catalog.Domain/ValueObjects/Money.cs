using BuildingBlock.Domain;
using catalog.Domain.Exceptions;
using Catalog.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catalog.Domain.ValueObjects
{
    public sealed class Money : ValueObject
    {
        public decimal Amount { get; }
        public string Currency { get; } = default!;

        private Money(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }
        public static Money Create (decimal amount, string currency = "USD")
        {
            if (amount < 0) throw new InvalidPriceException(amount);
            if(string.IsNullOrWhiteSpace(currency)) throw new ArgumentException("Currency code is required.", nameof(currency));
            var normalized = currency.Trim().ToUpperInvariant();

            if(normalized.Length != 3) throw new ArgumentException("Currency code must be a 3-letter ISO code.", nameof(normalized));
            
            return new Money(amount, normalized);
        }

        public static Money Zero(string currency = "USD") => Create(0, currency);

        public Money Add(Money other)
        {
            EnsureSameCurrency(other);
            return new Money(Amount + other.Amount, Currency);
        }

        public Money Subtract(Money other)
        {
            EnsureSameCurrency(other);
            return Create(Amount - other.Amount, Currency);
        }

        public Money MultiplyBy(int quantity)
        {
           if(quantity < 0) throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity can not be negative.");
           return Create(Amount * quantity, Currency);
        }
        private void EnsureSameCurrency(Money other)
        {
            if (Currency != other.Currency) throw new CurrencyMismatchException(Currency, other.Currency);
        }

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }

        public override string ToString() => $"{Amount:0.00} {Currency}";
    }
}
