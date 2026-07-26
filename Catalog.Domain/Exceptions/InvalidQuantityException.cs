using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Domain.Exceptions
{
    public sealed class InvalidQuantityException: Exception
    {
        public InvalidQuantityException(int quantity)
            : base($"Quantity can not be negative. Recieved: {quantity}")
        {
        }
    }
}
