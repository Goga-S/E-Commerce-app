using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace catalog.Domain.Exceptions
{
    public sealed class InvalidPriceException : Exception
    {
        public InvalidPriceException(decimal amount) :
            base($"Price can not be negative. Received: {amount}") { }
    }
}
