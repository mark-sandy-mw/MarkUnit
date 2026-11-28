using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    internal class InterfaceAssertion
        : AssertionBase<IInterface, IInterfaceAssertion, IInterfaceAssertionChain>,
         IInterfaceAssertion
    {
        private const string InterfacePrefixPattern = "(^.*$)";
        private const string InterfacePrefixReplacement = "I$1";

        public InterfaceAssertion(IAssertionVerifier<IInterface> verifier) : base(verifier)
        {
            Chain = new InterfaceAssertionChain(this, Check);
        }

        public InterfaceAssertion(IItemSet<IInterface> items, bool negateAssertion)
            : this(CreateVerifier(items, negateAssertion)) { }

        public IInterfaceAssertionChain HasName(Expression<Predicate<string>> nameFilter)
        {
            PredicateString.Add($"has a name matching {nameFilter}");
            var predicate = nameFilter.Compile();
            return AppendInterfaceCondition((c, i) => predicate(i.Name));
        }

        public IInterfaceAssertionChain HasNameMatching(string pattern)
        {
            PredicateString.Add($"has a name matching '{pattern}'");
            return AppendInterfaceCondition((c, i) => i.Name.Matches(pattern));
        }

        public IInterfaceAssertionChain HasNameBasedOnClassName()
        {
            PredicateString.Add("has a name based on the class name (MyClass implements IMyClass)");
            return AppendNameBasedOnClassName(InterfacePrefixPattern, InterfacePrefixReplacement);
        }

        public IInterfaceAssertionChain HasNameBasedOnClassName(Expression<Func<Type, string>> patternFromClass)
        {
            PredicateString.Add($"has a name based on the class name ({patternFromClass})");
            var createPattern = patternFromClass.Compile();
            return AppendInterfaceCondition((c, i) => i.Name.Matches(createPattern(c.ClassType)));
        }

        public IInterfaceAssertionChain HasNameBasedOnClassName(string classNamePattern, string replacement)
        {
            PredicateString.Add($"has a name based on the class name ('{classNamePattern}' -> '{replacement}')");
            return AppendNameBasedOnClassName(classNamePattern, replacement);
        }

        public IInterfaceAssertionChain ImplementsInterface<TInterface>()
        {
            PredicateString.Add($"implements {typeof(TInterface).Name}");
            return AppendInterfaceCondition((c, i) => i.GUID == typeof(TInterface).GUID || i.ImplementsInterface<TInterface>());
        }

        public IInterfaceAssertionChain Is(Expression<Predicate<Type>> typeFilter)
        {
            PredicateString.Add($"is {typeFilter}");
            var predicate = typeFilter.Compile();
            return AppendInterfaceCondition((c, i) => predicate(i));
        }

        public IInterfaceAssertionChain IsDeclaredInAssembly(Expression<Predicate<Assembly>> assemblyFilter)
        {
            PredicateString.Add($"is declared in an assembly matching {assemblyFilter}");
            var predicate = assemblyFilter.Compile();
            return AppendInterfaceCondition((c, i) => predicate(i.Assembly));
        }

        public IInterfaceAssertionChain IsDeclaredInAssemblyMatching(string pattern)
        {
            PredicateString.Add($"is declared in an assembly matching '{pattern}'");
            return AppendInterfaceCondition((c, i) => i.Assembly.GetName().Name.Matches(pattern));
        }

        private IInterfaceAssertionChain AppendNameBasedOnClassName(string classNamePattern, string replacement)
        {
            return AppendInterfaceCondition((c, i) => i.Name.MatchesNameBasedOn(c.Name, classNamePattern, replacement));
        }

        /// <summary>The class passes when at least one of its interfaces satisfies <paramref name="interfaceCondition"/>.</summary>
        private IInterfaceAssertionChain AppendInterfaceCondition(Func<IClassInfo, Type, bool> interfaceCondition)
        {
            return AppendCondition(c => c.ClassType.GetInterfaces().Any(i => interfaceCondition(c, i)));
        }
    }

    public interface IInterfaceAssertionChain : IAndChainable<IInterfaceAssertion>, ICheckable { }

    internal class InterfaceAssertionChain
        : AssertionChainBase<IInterfaceAssertion>,
          IInterfaceAssertionChain
    {
        public InterfaceAssertionChain(IInterfaceAssertion assertion, Action check)
            : base(assertion, check) { }
    }
}
