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
}
