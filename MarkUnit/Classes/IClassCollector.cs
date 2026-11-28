using MarkUnit.Assemblies;

namespace MarkUnit.Classes
{
    internal interface IClassCollector : ICollector<IClassInfo>
    {
        IItemSet<IAssemblyInfo> Assemblies { get; set; }
    }
}
