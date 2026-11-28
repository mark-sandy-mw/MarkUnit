using System;
using System.Collections.Generic;
using System.Linq;

namespace MarkUnit
{
    /// <summary>
    /// A lazily filtered sequence of items. Every <see cref="AppendCondition"/> adds a <c>Where</c>;
    /// <see cref="Negate"/> inverts only the next appended condition.
    /// </summary>
    internal class ItemSet<T> : IItemSet<T>
    {
        public ItemSet(IEnumerable<T> items)
        {
            FilteredItems = items;
        }

        private bool Not { get; set; }

        public IEnumerable<T> FilteredItems { get; private set; }

        public void Materialize()
        {
            FilteredItems = FilteredItems.ToArray();
        }

        public void AppendCondition(Predicate<T> func)
        {
            FilteredItems = Not
                ? FilteredItems.Where(a => !func(a))
                : FilteredItems.Where(a => func(a));
            Not = false;
        }

        public void Negate()
        {
            Not = !Not;
        }
    }
}
