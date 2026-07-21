using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuildingBlock.Domain
{
    public abstract class ValueObject
    {
        protected abstract IEnumerable<object?> GetEqualityComponents();
        public override bool Equals(object? obj)
        {
            if(obj is not ValueObject other || GetType() != other.GetType())
                return false;
            return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
        }

        public override int GetHashCode()
        {
           return GetEqualityComponents().Aggregate(1,(hash, obj) => HashCode.Combine(hash, obj?.GetHashCode() ?? 0));
        }

        public static bool operator ==(ValueObject? left, ValueObject? right) => left is null ?
            right is null : left.Equals(right);

        public static bool operator !=(ValueObject? left, ValueObject? right) => !(left == right);
    }
}
