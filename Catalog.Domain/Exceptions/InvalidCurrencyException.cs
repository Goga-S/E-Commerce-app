using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Domain.Exceptions
{
    public sealed class InvalidCurrencyException : Exception
    {
        public InvalidCurrencyException(string currency)
            : base($"Currency must be a 3-letter ISO code. Received: '{currency}'.")
        {
        }
    }
}
