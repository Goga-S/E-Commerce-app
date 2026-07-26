using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Domain.Exceptions
{
    public sealed class InvalidDiscountException : Exception
    {
        public InvalidDiscountException(decimal percentage)
            : base($"Discount percentage must be between 0 and 1. Received: {percentage}")
        {
        }
    }
}
