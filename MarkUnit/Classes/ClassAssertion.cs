using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.RegularExpressions;

namespace MarkUnit.Classes
{
    internal class ClassAssertion : AssertionBase<IClassInfo, IClassAssertion,IClassAssertionChain>, IClassAssertion
    {
        public ClassAssertion(IAssertionVerifier<IClassInfo> verifier) : base(verifier)
        {
            Chain = new ClassAssertionChain(this, Check);
        }

        public ClassAssertion(IItemSet<IClassInfo> items, bool negateAssertion)
            : this(CreateVerifier(items, negateAssertion)) { }
         
        public IClassAssertionChain HaveNameMatching(string pattern)
        {
            PredicateString.Add($"have a name matching '{pattern}'");
            return AppendCondition(s => s.Name.Matches(pattern));
        }

        public IClassAssertionChain HaveName(Expression<Predicate<string>> nameFilterExpression)
        {
            PredicateString.Add($"have a name matching '{nameFilterExpression}'");
            var nameFilter = nameFilterExpression.Compile();
            return AppendCondition(c => nameFilter(c.Name));
        }

        public IClassAssertionChain ReferenceNamespacesMatching(string pattern)
        {
            PredicateString.Add($"reference a namespace matching '{pattern}'");
            return AppendCondition(c => c.ReferencedNameSpaces.Any(n => n.Matches(pattern)));
        }

        public IClassAssertionChain ImplementInterfaceMatching(string pattern)
        {
            PredicateString.Add($"implement an interface matching '{pattern}'");
            return AppendCondition(c => c.ClassType.GetInterfaces().Any(i => i.Name.Matches(pattern)));
        }

        public IClassAssertionChain ImplementInterface<T>()
        {
            PredicateString.Add($"implement interface {typeof(T).Name}");
            return AppendCondition(c => c.ClassType.ImplementsInterface<T>());
        }

        public IInterfaceSubject ImplementInterface()
        {
            PredicateString.Add($"implement interface");
            return new InterfaceSubject(Verifier);
        }

        public IClassAssertionChain UsesClassMatching(string regExOnClassName, string regExOnMatchingClass)
        {
            PredicateString.Add($"uses a class matching the regex expressions('{regExOnClassName}','{regExOnMatchingClass}'");
            return AppendCondition(c => c.ReferencedClasses.Any(x => x.Name.MatchesRegEx(x.Name,regExOnClassName, regExOnMatchingClass)));
        }

        public IClassAssertionChain BeInAssembly(Expression<Predicate<Assembly>> assemblyFilterExpression)
        {
            PredicateString.Add($"be in an assembly matching '{assemblyFilterExpression}'");
            var filter = assemblyFilterExpression.Compile();
            return AppendCondition(c => filter(c.AssemblyInfo.Assembly.Assembly));
        }

        public IClassAssertionChain BeInAssemblyMatching(string pattern)
        {
            PredicateString.Add($"be in an assembly matching '{pattern}'");
            return AppendCondition(c => c.AssemblyInfo.Name.Matches(pattern));
        }

        public IClassAssertionChain BeDeclaredInNamespaceMatching(string pattern)
        {
            PredicateString.Add($"be declared in namespace matching '{pattern}'");
            return AppendCondition(c => c.Namespace.Matches(pattern));
        }

        public IClassAssertionChain Be(Expression<Predicate<Type>> typeFilterExpression)
        {
            PredicateString.Add($"be {typeFilterExpression}");
            var typePredicate = typeFilterExpression.Compile();
            return AppendCondition(c => typePredicate(c.ClassType));
        }
 
    }
}