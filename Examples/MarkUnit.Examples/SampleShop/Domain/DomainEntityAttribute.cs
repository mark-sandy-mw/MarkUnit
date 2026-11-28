using System;

namespace MarkUnit.Examples.SampleShop.Domain
{
    /// <summary>Marks the entities of the domain model.</summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DomainEntityAttribute : Attribute
    {
    }
}
