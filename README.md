# MarkUnit

**Architectural unit tests for .NET.** MarkUnit lets you write your architecture down as rules
("the UI must not use the data layer", "every service implements its own interface", ...)
and check them automatically, in the same unit test run as the rest of your tests.

```csharp
var solution = Solution.Create().FromPath(@"C:\MyProject\bin\Debug").Matching("XY.*");

solution.EachClass().That().ImplementsInterface<IBackEndService>()
        .Should().BeDeclaredInAssemblyMatching("XY.Services")
        .Check();

solution.NoAssembly().That().Not().HasNameMatching("XY.DataController")
        .Should().ReferenceAssembliesMatching("System.Data")
        .Check();
```

When a rule is violated, `Check()` throws, so the test fails and the message says which rule broke
and which classes or assemblies broke it. This one comes from the [examples](Examples):

```
Failed: No class that is declared in a namespace matching '*.SampleShop.Web' should reference a namespace matching '*.SampleShop.Data'
The following components fail the architectual predicate:
LegacyReportController
```

> MarkUnit is in an **alpha** state: the API may still change and feedback is welcome.

## Why MarkUnit?

Architecture usually lives in diagrams, wiki pages and people's heads, and it erodes one
"just this once" shortcut at a time. Code reviews catch some of it, compilers catch none of it.
MarkUnit turns those conventions into tests:

- **Your architecture is checked on every build.** Rules are ordinary unit tests that run with
  MSTest, NUnit, xUnit or any other framework, locally and on the build server. A violation fails
  the build the moment it is introduced, not months later.
- **Rules read like sentences.** `EachClass().That().ImplementsInterfaceMatching("I*Repository").Should().BeDeclaredInAssemblyMatching("XY.Data")`
  is understandable without knowing MarkUnit, so the rule doubles as living documentation of
  the architecture.
- **Failures are actionable.** The exception message repeats the rule in plain words and lists
  every offending class or assembly by name.
- **It sees real dependencies, not just project references.** Besides assembly references,
  MarkUnit inspects each class: the types of its fields, constructor and method parameters,
  return values and local variables. So you can forbid one *namespace* from using another,
  even inside a single assembly.
- **Nothing of your code is executed.** Assemblies are loaded *reflection-only*: MarkUnit reads
  their metadata without running static constructors or any other code of yours.
- **No configuration, no extra tooling.** Reference the library, write a test, done. There are no
  XML rule files, no build tasks and no separate analysis step.
- **Escape hatches when the built-in vocabulary isn't enough.** Every check has an overload that
  takes a predicate over the name, the `Type` or the `Assembly`, so any rule you can express in C#
  can be checked.

## Getting started

### Requirements

- MarkUnit targets **.NET Framework 4.8** and loads the assemblies under test *reflection-only*,
  which is a .NET Framework feature. The test project that uses MarkUnit must run on .NET Framework,
  and the assemblies it checks must be .NET Framework assemblies.
- There is no NuGet package yet: build `MarkUnit.sln` (see [Building from source](#building-from-source))
  and reference `MarkUnit.dll` from your test project.

### Your first rule

```csharp
[TestClass]
public class ArchitectureTests
{
    private static readonly Solution Solution =
        Solution.Create()
                .FromMainAssembly(typeof(MainWindow).Assembly)   // the application's entry assembly
                .Matching("XY.*");                               // only check your own assemblies

    [TestMethod]
    public void Ui_Should_NotUseTheDataLayerDirectly()
    {
        Solution.NoClass().That().IsDeclaredInAssemblyMatching("XY.Ui")
                .Should().ReferenceNamespacesMatching("XY.Data*")
                .Check();
    }
}
```

## How a rule is built

Every rule is one sentence with the same five parts:

```
Solution.EachClass()      .That().IsDeclaredInAssemblyMatching("XY.Ui")   .Should().Not().ReferenceNamespacesMatching("XY.Data*")   .Check();
         └ who ┘                  └──────────── which ones ─────────────┘          └──────────── what must hold ─────────────┘   └ verify ┘
```

1. **Load the solution**: `Solution.Create()` followed by
   - `.FromPath(directory)`: all `.dll` and `.exe` files in a directory, or
   - `.FromMainAssembly(assembly)`: an assembly and, recursively, everything it references.

   Add `.Matching("XY.*")` to restrict the solution to your own assemblies. The pattern is matched
   against the assembly name, without `.dll`. Rules only ever look at these assemblies and their
   classes; referenced framework and third-party assemblies only appear as references.
2. **Say who the rule is about**, which also decides how strict it is:

   | Start | Meaning |
   |---|---|
   | `EachClass()` / `EachAssembly()` | every selected item must satisfy the assertions |
   | `NoClass()` / `NoAssembly()` | no selected item may satisfy the assertions |
   | `OnlyAClass()` / `OnlyAnAssembly()` | no item *outside* the selection may satisfy the assertions |

3. **Select the items** with `That()` (or `Which()`) and one or more filters, joined with `And()`.
   Without filters, every class or assembly is selected.
4. **State what must hold** with `Should()` and one or more assertions, joined with `And()`.
5. **Verify** with `Check()`. A rule without `Check()` is never evaluated.

`Not()` negates the condition that follows it, both among the filters and among the assertions:
`That().Not().HasNameMatching("*Test")`, `Should().Not().ReferenceNamespacesMatching("XY.Data*")`.

## Naming conventions

The methods follow one set of rules, so you can usually guess the name you need:

- **Filters** (after `That()`) use the third person: `HasName…`, `IsDeclaredIn…`, `Implements…`.
  **Assertions** (after `Should()`) use the plural: `HaveName…`, `BeDeclaredIn…`, `Implement…`, `Reference…`.
- The suffix tells you what the argument is:

  | Form | Argument | Example |
  |---|---|---|
  | `X(expression)` | a predicate | `HasName(n => n.EndsWith("Controller"))` |
  | `XMatching("pattern")` | a wildcard pattern | `IsDeclaredInAssemblyMatching("XY.*.Services")` |
  | `XNamed("name")` | an exact name | `ReferenceAssemblyNamed("System.Data")` |

- **Wildcard patterns** are case-insensitive and must match the whole name. `*` stands for any
  characters (including none) and may appear anywhere: `"XY.*"`, `"*Service"`, `"*Repository*"`,
  `"XY.*.Services"`. Every other character, including `.`, matches itself. An empty pattern matches everything.
- `…BasedOnClassName(…)` compares a name with one derived from the class's own name, e.g. for
  "`MyService` implements `IMyService`".

## Reference

### Classes

**Filters** (`EachClass().That()…`)

| Method | Selects classes that … |
|---|---|
| `HasName(n => …)`, `HasNameMatching("*Controller")` | have a matching name |
| `IsDeclaredInAssembly(a => …)`, `IsDeclaredInAssemblyMatching("XY.*")`, `IsDeclaredInAssemblyNamed("XY.Core")` | are declared in a matching assembly |
| `IsDeclaredInNamespaceMatching("XY.Domain*")` | are declared in a matching namespace |
| `ImplementsInterface<IService>()`, `ImplementsInterfaceMatching("I*Service")` | implement an interface |
| `IsDerivedFrom<ControllerBase>()` | derive, directly or indirectly, from a class |
| `HasAttribute<SerializableAttribute>()` | carry an attribute |
| `Is(t => t.IsAbstract)` | satisfy any predicate on their `Type` |

**Assertions** (`…Should()…`)

| Method | The classes must … |
|---|---|
| `HaveName(n => …)`, `HaveNameMatching("*Service")` | have a matching name |
| `BeDeclaredInAssembly(a => …)`, `BeDeclaredInAssemblyMatching("XY.Services")` | be declared in a matching assembly |
| `BeDeclaredInNamespaceMatching("XY.Services*")` | be declared in a matching namespace |
| `ImplementInterface<IService>()`, `ImplementInterfaceMatching("I*Service")` | implement an interface |
| `ReferenceNamespacesMatching("XY.Data*")` | use a type from a matching namespace |
| `UseClassWithNameBasedOnClassName("(.*)Service$", "$1Repository")` | use a class whose name is derived from their own (`OrderService` uses `OrderRepository`) |
| `Be(t => t.IsSealed)` | satisfy any predicate on their `Type` |
| `ImplementInterface().That()…` | implement at least one interface that satisfies the following conditions (see below) |

**Interface conditions** (`…Should().ImplementInterface().That()…`)

| Method | At least one implemented interface … |
|---|---|
| `HasName(n => …)`, `HasNameMatching("I*Service")` | has a matching name |
| `HasNameBasedOnClassName()` | is named like the class with an `I` prefix (`MyClass` → `IMyClass`) |
| `HasNameBasedOnClassName(t => "I" + t.Name + "*")` | matches a pattern computed from the class |
| `HasNameBasedOnClassName("(.*)Impl$", "I$1")` | matches a regex replacement of the class name (`OrderImpl` → `IOrder`) |
| `ImplementsInterface<IDisposable>()` | is, or derives from, the given interface |
| `IsDeclaredInAssembly(a => …)`, `IsDeclaredInAssemblyMatching("XY.Contracts")` | is declared in a matching assembly |
| `Is(t => …)` | satisfies any predicate on its `Type` |

### Assemblies

| Filters (`EachAssembly().That()…`) | Assertions (`…Should()…`) |
|---|---|
| `HasName(n => …)` | `HaveName(n => …)` |
| `HasNameMatching("XY.*")` | `ReferenceAssemblies(a => …)` |
| | `ReferenceAssembliesMatching("System.Data*")` |
| | `ReferenceAssemblyNamed("System.Data")` |

## Examples

The [`Examples`](Examples) folder contains a small layered application (`Web` → `Services` →
`Domain` ← `Data`) and the architecture rules for it, as a runnable test project that is part of
the solution. Some of them:

```csharp
// Layering: the domain doesn't depend on any other layer. Rules are plain C#, so loops are fine.
foreach (var layer in new[] { "*.SampleShop.Data", "*.SampleShop.Services", "*.SampleShop.Web" })
{
    shop.NoClass().That().IsDeclaredInNamespaceMatching("*.SampleShop.Domain")
        .Should().ReferenceNamespacesMatching(layer)
        .Check();
}

// Placement: controllers live in the web layer and derive from ControllerBase.
shop.EachClass().That().HasNameMatching("*Controller")
    .Should().BeDeclaredInNamespaceMatching("*.SampleShop.Web")
    .And().Be(t => t.BaseType.Name == "ControllerBase")
    .Check();

// "Only": no class outside the data layer may be a repository.
shop.OnlyAClass().That().IsDeclaredInNamespaceMatching("*.SampleShop.Data")
    .Should().HaveNameMatching("*Repository*")
    .Check();

// Conventions: every service implements an interface named after it (OrderService : IOrderService).
shop.EachClass().That().IsDeclaredInNamespaceMatching("*.SampleShop.Services")
    .Should().ImplementInterface().That().HasNameBasedOnClassName()
    .Check();

// Repositories implement their interface from the domain.
shop.EachClass().That().IsDerivedFrom<RepositoryBase>()
    .Should().HaveNameMatching("*Repository")
    .And().ImplementInterface().That().HasNameBasedOnClassName()
    .And().Is(i => i.Namespace.EndsWith(".SampleShop.Domain"))
    .Check();

// Assemblies: nothing in the application talks to the database directly.
shop.NoAssembly().That().HasNameMatching("*")
    .Should().ReferenceAssembliesMatching("System.Data*")
    .Check();
```

The sample application contains one deliberate layering violation, and
`Web_Should_NotUseTheDataLayer` shows how MarkUnit reports it. The examples also include
MarkUnit checking its *own* conventions: every stage class implements the interface named after
it, only `Solution` and `TestNotPassedException` are public classes, and the library doesn't
depend on a test framework.

## Output

Every checked rule is written to the console, so the test log documents what was verified:

```
Passed: Each class that has attribute 'DomainEntityAttribute' should be declared in a namespace matching '*.SampleShop.Domain'
```

To keep the log short, call `.WithImmediateCheck()` on the solution: passing rules are then not
printed and only failures are reported. The setting is global for the test run.

If the filters of a rule select nothing, the rule text contains `WARNING! No matches`: an
`Each…` rule over an empty selection passes trivially, which usually means the filter is wrong.

## Limitations

- **.NET Framework only** (reflection-only loading); .NET Core / .NET 5+ assemblies aren't supported.
- **Dependencies come from signatures and local variables**, not from the method bodies' IL: a
  class that calls a static method of another class without having it in a field, parameter,
  return value or local variable is not seen as using it. Public fields, base classes and
  implemented interfaces are not counted as dependencies either.
- **Inherited public methods are included**, among them those of `System.Object`. So every class
  "references" the `System` namespace, and rules such as `Not().ReferenceNamespacesMatching("System*")`
  can't pass.
- **Rules aren't thread-safe**: the rule text is collected in shared state, so don't evaluate rules in parallel.

## Building from source

The projects are classic (non-SDK) .NET Framework 4.8 projects and need Visual Studio's MSBuild:

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" MarkUnit.sln
& "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" Tests.MarkUnit.NET\bin\Debug\Tests.MarkUnit.dll Examples\MarkUnit.Examples\bin\Debug\MarkUnit.Examples.dll
```

The NuGet packages use `packages.config`. If the build can't find them, restore the packages
(e.g. with Visual Studio or `nuget restore MarkUnit.sln`) first.
