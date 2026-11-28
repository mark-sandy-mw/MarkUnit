# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

MarkUnit is an alpha-stage .NET library for *architectural unit tests*: it loads a solution's assemblies via reflection and lets you assert layering rules with a fluent, sentence-like API, e.g.

```csharp
var solution = Solution.Create().FromPath(@"c:\myProjects").Matching("XY.*");
solution.EachClass().That().ImplementsInterface<IBackEndService>()
        .Should().BeDeclaredInAssemblyMatching("XY.Services").Check();
solution.NoAssembly().That().Not().HasNameMatching("XY.DataController")
        .Should().ReferenceAssembliesMatching("System.Data").Check();
```

Every rule chain must end with `Check()`, which throws `TestNotPassedException` when the rule fails. The README documents the method naming convention, and the "DSL method naming" bullet below repeats it.

## Build and test

- Old-style (non-SDK) `.csproj` files targeting **.NET Framework 4.8**, with `packages.config` NuGet. You need Visual Studio's MSBuild (`dotnet build` won't work).
- **Packages**: `packages/` is gitignored, but some files under it are committed anyway: the `.nupkg` files and XML docs, but not the DLLs. On a fresh clone, restore them, either with a NuGet restore or by extracting the `lib/` and `build/` folders from each committed `.nupkg` into its package folder. When extracting, decode `%2B` to `+` in names like `portable-net45+win8+wp8+wpa81`.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" MarkUnit.sln`. Code analysis is enabled, so expect around 100 CA warnings. They aren't errors.
- Tests use MSTest 1.2 + Moq 4.8. Run them with vstest after building:
  `& "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" Tests.MarkUnit.NET\bin\Debug\Tests.MarkUnit.dll Examples\MarkUnit.Examples\bin\Debug\MarkUnit.Examples.dll`
  For a single test: `/Tests:<MethodName>`, or `/TestCaseFilter:"FullyQualifiedName~ClassAssertionFixture"`.
- **`Examples/MarkUnit.Examples`** is a test project too: architecture rules for a small sample app (`SampleShop/`, with one deliberate violation in `LegacyReportController`) and MarkUnit's rules for itself (`MarkUnitArchitectureTests`). The README's examples are copied from it, so keep the two in sync. These end-to-end rules run against *reflection-only* loaded types, which is where bugs hide that mocked unit tests miss. Look for `WARNING! No matches` in their output: an `Each…` rule over an empty selection passes trivially.
- Test fixtures mirror the source layout (`Tests.MarkUnit.NET/Classes/ClassAssertionFixture.cs` tests `MarkUnit/Classes/ClassAssertion.cs`). `InternalsVisibleTo("Tests.MarkUnit")` and `("DynamicProxyGenAssembly2")` (for Moq) are set in `MarkUnit/Properties/AssemblyInfo.cs`.
- **Files and visibility**: one type per file, named after the type. Generic bases live in the `MarkUnit/` root (namespace `MarkUnit`), and subject-specific types live in `Assemblies/` or `Classes/`. Only these are `public`: `Solution`, `TestNotPassedException`, the stage interfaces and their generic bases (`ISubject`, `INegatable`, `IFilterChain`, `IAndChainable`, `ICheckable`), and the model interfaces (`IAssemblyInfo`, `IClassInfo`, `IAssembly`, `INamedComponent`). Everything else, including every other class, is `internal`.
- Old-style `.csproj`: every new `.cs` file needs a `<Compile Include>` entry, or it silently isn't built (that's how `SolutionFixture` once went untested).

## Architecture

The fluent chain is a small grammar with five stages. Every stage type is named **`{Subject}{Stage}`** (subject = `Assembly`, `Class` or `Interface`), and the class is named after its interface without the `I`. Keep new types in this scheme.

| Stage | Methods | Types (class example) | Generic base |
|---|---|---|---|
| Subject | `That()`, `Which()` | `IClassSubject` / `ClassSubject` | `ISubject<T>` |
| Filter | `Has…`, `Is…`, `Implements…`, `Not()` | `IClassFilter` / `ClassFilter` | `FilterBase<…>`, `INegatable<T>` |
| Filter chain | `And()`, `Should()` | `IClassFilterChain` / `ClassFilterChain` | `FilterChainBase<…>`, `IFilterChain<,>` |
| Assertion | `Have…`, `Be…`, `Reference…`, `Not()` | `IClassAssertion` / `ClassAssertion` | `AssertionBase<…>` |
| Assertion chain | `And()`, `Check()` | `IClassAssertionChain` / `ClassAssertionChain` | `AssertionChainBase<T>` |

`ChainBase<T>` (implementing `IAndChainable<T>`) is the shared base of both chain types. Assemblies and classes each have all five stages, under `MarkUnit/Assemblies/` and `MarkUnit/Classes/`, so a change to one usually needs the same change in the other. Interfaces have only `IInterfaceSubject` / `IInterfaceAssertion` / `IInterfaceAssertionChain`, for the nested `Should().ImplementInterface().That()…` assertions.

- **`Quantifier`** comes from `Solution` (`EachClass()` → `Each`, `NoClass()` → `No`, `OnlyAClass()` → `Only`). `NegatesAssertion()` (No, Only) means no filtered item may satisfy the assertions, and `InvertsFilter()` (Only) applies `Not()` to the filter. Below the subject it travels as the `negateAssertion` bool.
- **`ItemSet<T>`** is the core: it wraps a lazy `IEnumerable<T>`, `AppendCondition` adds a `Where`, and `Negate()` inverts only the *next* appended condition. Filters (`That`) and assertions (`Should`) each have their own `ItemSet<T>`. The assertion set starts from the filtered items.
- **`AssertionVerifier<T>`** compares the two. Normally every filtered item must survive the assertions, and with `negateAssertion` nothing may survive. It reports the result to `TestResultLogger`, which writes to the console and throws `TestNotPassedException` (message = rule text + failing names) on failure.
- **Verifiers are created only in `AssertionBase.CreateVerifier` / `Services.CreateAssertionVerifier`.** Assertion classes take an `IAssertionVerifier<T>` (tests pass a mock) and give their assertion chain a `Check` callback.
- **`Services`** is a hand-rolled service locator used instead of a DI container (Ninject is in `packages.config` but unused). Loaders and the dependency analyzer are shared singletons (their caches are reused). Sources are created per `Solution` by the `Create…()` methods. `Services.ImmediateCheck` (set by `Solution.WithImmediateCheck()`) is global and only suppresses the "Passed:" output.
- **Loading**, with one suffix per job:
  - **`…Source`** decides *which* items a rule sees. `IAssemblySource.SolutionAssemblies` comes from `MainAssemblySource` (main assembly + references) or `DirectoryAssemblySource` (.dll/.exe in a folder), filtered by `Pattern` on the **assembly name**. `ClassSource` gives the classes of those assemblies. Both assembly and class rules start from `SolutionAssemblies`.
  - **`…Loader`** loads and caches. `AssemblyLoader` loads reflection-only and resolves references from `AssemblyPath`, then the GAC. `ClassLoader` reads the types of an assembly.
  - **`ClassDependencyAnalyzer.Analyze`** fills in each class's referenced classes and namespaces.
  - **`IReflectionApi`** wraps the static `Assembly`/`File`/`AppDomain` calls, and `IAssembly`/`AssemblyWrapper` wrap `System.Reflection.Assembly`, so the loading code can be mocked.
- **Model**: `IAssemblyInfo`/`AssemblyInfo` and `IClassInfo`/`ClassInfo` are what rules see. Properties are named after their type: `classInfo.Assembly` (an `IAssemblyInfo`) → `.Reflected` (an `IAssembly`) → `.Native` (the `System.Reflection.Assembly`). The nested interface assertions (`Should().ImplementInterface().That()…`) work on `IClassInfo` as well, and test `ClassType.GetInterfaces()`.
- **`PredicateString`** is a static, global string builder. Each fluent call appends words to it so the result log reads like the rule, and `Solution.EachClass()`/etc. reset it. It's global mutable state, so rules aren't thread-safe and every new fluent method must call `PredicateString.Add(...)`.
- **Pattern matching** (`StringHelper.Matches`): whole-string, case-insensitive (culture-invariant) wildcard match. `*` matches any characters anywhere in the pattern, every other character is literal, and an empty pattern matches everything. It's implemented as a cached, escaped regex, but the patterns aren't regexes. Only the `…BasedOnClassName(pattern, replacement)` overloads use a regex, via `StringHelper.MatchesNameBasedOn`: `Regex.Replace` on the class name produces a wildcard pattern.
- **DSL method naming** (keep new methods consistent): `X(Expression<…> xFilter)` takes a predicate, `XMatching(string pattern)` a wildcard, `XNamed(string name)` an exact name. Filters use the third person (`Has`/`Is`/`Implements`) and assertions the plural (`Have`/`Be`/`Implement`/`Reference`/`Use`). Compile expressions once, outside the per-item lambda, and add a matching `PredicateString.Add(...)` text.

## Gotchas (current behavior)

- `Services.ImmediateCheck` is static, so `WithImmediateCheck()` affects every later `Solution` in the process. Tests that set it must reset it (see `SolutionFixture`).
- `Services.AssemblyLoader` is shared, so `AllAssemblies` and its `AssemblyPath` are process-wide. Sources filter by their own pattern or directory, so this is harmless today, but don't rely on `IAssemblyLoader.AllAssemblies` for solution membership.
- **The types under test are loaded reflection-only, the types in a rule (`typeof(T)`) normally.** They are different `Type` objects, so `==`, `IsSubclassOf` and `IsAssignableFrom` are always false between them. Mocked unit tests don't notice, because they use normal types. Compare through `TypeHelper` instead: `ImplementsInterface<T>` (by GUID), `IsDerivedFrom` and `IsSameType` (by full name and assembly name).
- `TypeHelper.ImplementsInterface<T>` only looks at the interfaces a type implements or inherits, never the type itself. So when you test an interface type `i` against `T`, also check `i.GUID == typeof(T).GUID` (see `InterfaceAssertion.ImplementsInterface<T>`).
