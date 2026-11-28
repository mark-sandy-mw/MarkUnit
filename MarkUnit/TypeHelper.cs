using System;
using System.Linq;

namespace MarkUnit
{
    internal static class TypeHelper
    {
        /// <summary>
        /// true if <paramref name="type"/> implements or inherits <typeparamref name="TInterface"/> (not if it is
        /// <typeparamref name="TInterface"/> itself). Compares GUIDs: the original code notes that
        /// <c>typeof(TInterface).IsAssignableFrom(type)</c> "does not work here".
        /// </summary>
        public static bool ImplementsInterface<TInterface>(this Type type)
        {
            return type.GetInterfaces().Any(i => i.GUID == typeof(TInterface).GUID);
        }
    }
}
