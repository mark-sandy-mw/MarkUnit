using MarkUnit.Assemblies;
using MarkUnit.Classes;

namespace MarkUnit
{
    /// <summary>
    /// Hand-rolled service locator (no DI container on purpose). Loaders and the dependency analyzer are shared
    /// so their caches are reused across rules; sources are created per <see cref="Solution"/>.
    /// </summary>
    internal static class Services
    {
        /// <summary>Set by <see cref="Solution.WithImmediateCheck"/>: suppresses the "Passed:" output. Global.</summary>
        public static bool ImmediateCheck = false;

        private static IAssemblyLoader _assemblyLoader;
        private static IClassLoader _classLoader;
        private static IClassDependencyAnalyzer _dependencyAnalyzer;

        public static IAssemblyLoader AssemblyLoader => _assemblyLoader ?? (_assemblyLoader = new AssemblyLoader(new ReflectionApi()));

        public static IClassLoader ClassLoader => _classLoader ?? (_classLoader = new ClassLoader());

        public static IClassDependencyAnalyzer DependencyAnalyzer => _dependencyAnalyzer ?? (_dependencyAnalyzer = new ClassDependencyAnalyzer(AssemblyLoader));

        public static MainAssemblySource CreateMainAssemblySource() => new MainAssemblySource(AssemblyLoader);

        public static DirectoryAssemblySource CreateDirectoryAssemblySource() => new DirectoryAssemblySource(AssemblyLoader);

        public static IClassSource CreateClassSource() => new ClassSource(ClassLoader, DependencyAnalyzer);

        public static IAssertionVerifier<T> CreateAssertionVerifier<T>(IItemSet<T> items, IItemSet<T> assertions, bool negateAssertion) where T : INamedComponent
        {
            var testResultLogger = new TestResultLogger(reportPassed: !ImmediateCheck);
            return new AssertionVerifier<T>(items, assertions, negateAssertion, testResultLogger);
        }
    }
}
