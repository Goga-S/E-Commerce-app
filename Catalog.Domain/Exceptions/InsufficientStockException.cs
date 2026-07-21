using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Domain.Exceptions
{
    public class InsufficientStockException: Exception
    {
        public int AttemptedAmount { get; }
        public int AvailableQuantity { get; }
        public InsufficientStockException(int attemptedAmount, int availableQuantity): base (
            $"Cannot decrease stock by {attemptedAmount}; only {availableQuantity} available.")
        {
            AttemptedAmount = attemptedAmount;
            AvailableQuantity = availableQuantity;
        }
    }
}
