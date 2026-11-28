namespace MarkUnit
{
    /// <summary>Returned by <c>EachClass()</c>, <c>NoAssembly()</c>, ...: <c>That()</c>/<c>Which()</c> start the filters.</summary>
    public interface ISubject<out TFilter>
    {
        TFilter That();
        TFilter Which();
    }
}
