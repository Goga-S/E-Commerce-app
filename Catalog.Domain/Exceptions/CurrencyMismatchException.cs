using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalog.Domain.Exceptions
{
    public sealed class CurrencyMismatchException : Exception
    {
        public CurrencyMismatchException(string expected, string actual): 
            base($"Can not operate on Money with different currencies: {expected} vs {actual}"){ }
    }
}
