namespace MarkUnit.Classes
{
    /// <summary>Finds the classes a class uses (fields, constructor/method signatures and local variables).</summary>
    internal interface IClassDependencyAnalyzer
    {
        void Analyze(IClassInfo classInfo);
    }
}
