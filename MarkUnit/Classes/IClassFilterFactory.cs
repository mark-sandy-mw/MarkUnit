namespace MarkUnit.Classes
{
    internal interface IClassFilterFactory
    {
        IClassFilter Create(IClassSource classSource, Quantifier quantifier);
    }
}
