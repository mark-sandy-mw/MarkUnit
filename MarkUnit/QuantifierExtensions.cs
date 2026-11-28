namespace MarkUnit
{
    internal static class QuantifierExtensions
    {
        /// <summary>true when the assertions must match no item (<see cref="Quantifier.No"/>, <see cref="Quantifier.Only"/>).</summary>
        public static bool NegatesAssertion(this Quantifier quantifier) => quantifier != Quantifier.Each;

        /// <summary>true when the filter conditions select the complement (<see cref="Quantifier.Only"/>).</summary>
        public static bool InvertsFilter(this Quantifier quantifier) => quantifier == Quantifier.Only;
    }
}
