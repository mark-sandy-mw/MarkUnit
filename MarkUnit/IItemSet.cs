using System;
using System.Collections.Generic;

namespace MarkUnit
{
    internal interface IItemSet<T>
    {
        IEnumerable<T> FilteredItems { get; }
        void AppendCondition(Predicate<T> func);
        void Materialize();
        void Negate();
    }
}
