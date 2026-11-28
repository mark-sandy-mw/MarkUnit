namespace MarkUnit
{
    /// <summary>
    /// The word a rule starts with: <c>EachClass()</c>, <c>NoClass()</c>, <c>OnlyAClass()</c>, ...
    /// </summary>
    internal enum Quantifier
    {
        /// <summary>Every item selected by the filters must satisfy the assertions.</summary>
        Each,

        /// <summary>No item selected by the filters may satisfy the assertions.</summary>
        No,

        /// <summary>
        /// Only items selected by the filters may satisfy the assertions, i.e. no item that is
        /// <em>not</em> selected by the filters may satisfy them.
        /// </summary>
        Only
    }

    internal static class QuantifierExtensions
    {
        /// <summary>true when the assertions must match no item (<see cref="Quantifier.No"/>, <see cref="Quantifier.Only"/>).</summary>
        public static bool NegatesAssertion(this Quantifier quantifier) => quantifier != Quantifier.Each;

        /// <summary>true when the filter conditions select the complement (<see cref="Quantifier.Only"/>).</summary>
        public static bool InvertsFilter(this Quantifier quantifier) => quantifier == Quantifier.Only;
    }
}
