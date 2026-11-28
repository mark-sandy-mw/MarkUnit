using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace MarkUnit.Classes
{
    internal class ClassAssertion : AssertionBase<IClassInfo, IClassAssertion, IClassAssertionChain>, IClassAssertion
    {
        public ClassAssertion(IAssertionVerifier<IClassInfo> verifier) : base(verifier)
        {
            Chain = new ClassAssertionChain(this, Check);
        }

        public ClassAssertion(IItemSet<IClassInfo> items, bool negateAssertion)
            : this(CreateVerifier(items, negateAssertion)) { }

        public IClassAssertionChain Be(Expression<Predicate<Type>> typeFilter)
        {
            PredicateString.Add($"be {typeFilter}");
            var predicate = typeFilter.Compile();
            return AppendCondition(c => predicate(c.ClassType));
        }

        public IClassAssertionChain BeDeclaredInAssembly(Expression<Predicate<Assembly>> assemblyFilter)
        {
            PredicateString.Add($"be declared in an assembly matching {assemblyFilter}");
            var predicate = assemblyFilter.Compile();
            return AppendCondition(c => predicate(c.AssemblyInfo.Assembly.Assembly));
        }

        public IClassAssertionChain BeDeclaredInAssemblyMatching(string pattern)
        {
            PredicateString.Add($"be declared in an assembly matching '{pattern}'");
            return AppendCondition(c => c.AssemblyInfo.Name.Matches(pattern));
        }

        public IClassAssertionChain BeDeclaredInNamespaceMatching(string pattern)
        {
            PredicateString.Add($"be declared in a namespace matching '{pattern}'");
            return AppendCondition(c => c.Namespace.Matches(pattern));
        }

        public IClassAssertionChain HaveName(Expression<Predicate<string>> nameFilter)
        {
            PredicateString.Add($"have a name matching {nameFilter}");
            var predicate = nameFilter.Compile();
            return AppendCondition(c => predicate(c.Name));
        }

        public IClassAssertionChain HaveNameMatching(string pattern)
        {
            PredicateString.Add($"have a name matching '{pattern}'");
            return AppendCondition(c => c.Name.Matches(pattern));
        }

        public IClassAssertionChain ImplementInterface<TInterface>()
        {
            PredicateString.Add($"implement interface {typeof(TInterface).Name}");
            return AppendCondition(c => c.ClassType.ImplementsInterface<TInterface>());
        }

        public IInterfaceSubject ImplementInterface()
        {
            PredicateString.Add("implement an interface");
            return new InterfaceSubject(Verifier);
        }

        public IClassAssertionChain ImplementInterfaceMatching(string pattern)
        {
            PredicateString.Add($"implement an interface matching '{pattern}'");
            return AppendCondition(c => c.ClassType.GetInterfaces().Any(i => i.Name.Matches(pattern)));
        }

        public IClassAssertionChain ReferenceNamespacesMatching(string pattern)
        {
            PredicateString.Add($"reference a namespace matching '{pattern}'");
            return AppendCondition(c => c.ReferencedNameSpaces.Any(n => n.Matches(pattern)));
        }

        public IClassAssertionChain UseClassWithNameBasedOnClassName(string classNamePattern, string replacement)
        {
            PredicateString.Add($"use a class with a name based on the class name ('{classNamePattern}' -> '{replacement}')");
            return AppendCondition(c => c.ReferencedClasses.Any(r => r.Name.MatchesNameBasedOn(c.Name, classNamePattern, replacement)));
        }
    }
}
