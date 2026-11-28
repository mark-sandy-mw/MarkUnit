using System;
using System.Linq;

namespace MarkUnit
{
    /// <summary>
    /// Type comparisons that also work between the reflection-only loaded types under test and the normally
    /// loaded types a rule refers to (<c>typeof(T)</c>). Those are different <see cref="Type"/> objects, so
    /// <c>==</c>, <c>IsSubclassOf</c> and <c>IsAssignableFrom</c> are always false between them.
    /// </summary>
    internal static class TypeHelper
    {
        /// <summary>
        /// true if <paramref name="type"/> implements or inherits <typeparamref name="TInterface"/> (not if it is
        /// <typeparamref name="TInterface"/> itself).
        /// </summary>
        public static bool ImplementsInterface<TInterface>(this Type type)
        {
            return type.GetInterfaces().Any(i => i.GUID == typeof(TInterface).GUID);
        }

        /// <summary>
        /// true if a base class of <paramref name="type"/> (not <paramref name="type"/> itself) is
        /// <paramref name="baseType"/>. An open generic <paramref name="baseType"/> such as <c>Repository&lt;&gt;</c>
        /// matches every constructed version of it.
        /// </summary>
        public static bool IsDerivedFrom(this Type type, Type baseType)
        {
            for (var current = type.BaseType; current != null; current = current.BaseType)
            {
                var candidate = baseType.IsGenericTypeDefinition && current.IsGenericType
                    ? current.GetGenericTypeDefinition()
                    : current;
                if (IsSameType(candidate, baseType))
                    return true;
            }

            return false;
        }

        /// <summary>Compares by full name and assembly name, so it works across load contexts.</summary>
        public static bool IsSameType(Type a, Type b)
        {
            return a.FullName == b.FullName
                   && string.Equals(a.Assembly.GetName().Name, b.Assembly.GetName().Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}
