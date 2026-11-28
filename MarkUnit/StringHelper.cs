using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Text.RegularExpressions;

namespace MarkUnit
{
    public static class StringHelper
    {
        /// <summary>
        /// true if <paramref name="name"/> matches the wildcard pattern
        /// <c>Regex.Replace(baseName, baseNamePattern, replacement)</c>.
        /// </summary>
        public static bool MatchesNameBasedOn(this string name, string baseName, string baseNamePattern, string replacement)
        {
            var expectedName = Regex.Replace(baseName, baseNamePattern, replacement);
            return name.Matches(expectedName);
        }

        private static readonly ConcurrentDictionary<string, Regex> WildcardRegexes = new ConcurrentDictionary<string, Regex>();

        /// <summary>
        /// Case-insensitive wildcard match of the whole <paramref name="text"/>: <c>*</c> matches any (possibly empty)
        /// sequence of characters anywhere in the pattern, every other character matches itself.
        /// An empty pattern matches everything.
        /// </summary>
        public static bool Matches(this string text, string pattern)
        {
            if (string.IsNullOrEmpty(pattern))
            {
                return true;
            }

            return WildcardRegexes.GetOrAdd(pattern, CreateWildcardRegex).IsMatch(text ?? string.Empty);
        }

        private static Regex CreateWildcardRegex(string pattern)
        {
            var regex = "^" + Regex.Escape(pattern).Replace(@"\*", ".*") + "$";
            return new Regex(regex, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);
        }
    }

    public static class TypeHelper
    {
        public static bool ImplementsInterface<TInterface>(this Type type)
        {
                return type.GetInterfaces().Any(i => i.GUID == typeof(TInterface).GUID);
                // return typeof(TInterface).IsAssignableFrom(c.ClassType); Does not work here
        }
    }
}