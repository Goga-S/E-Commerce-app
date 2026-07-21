using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Domain.Exceptions
{
    internal class InvalidStockAdjustmentException: Exception
    {
        public int AttemptedAmount { get; }

        public InvalidStockAdjustmentException(int attemptedAmount):base(
            $"Stock adjustment amount must be positive. Attempted: {attemptedAmount}.")
        {
            AttemptedAmount = attemptedAmount;
        }
    }
}
