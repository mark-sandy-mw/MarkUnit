using MarkUnit.Assemblies;

namespace MarkUnit.Classes
{
    internal interface IClassCollector : ICollector<IClassInfo>
    {
        IFilter<IAssemblyInfo> Assemblies { get; set; }
    }
}
