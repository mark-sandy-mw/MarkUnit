# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

MarkUnit is an alpha-stage .NET library for *architectural unit tests*: it loads a solution's assemblies via reflection and lets you assert layering rules with a fluent, sentence-like API, e.g.

```csharp
var solution = Solution.Create().FromPath(@"c:\myProjects").Matching("XY.*.dll");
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
  `& "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" Tests.MarkUnit.NET\bin\Debug\Tests.MarkUnit.dll`
  For a single test: `/Tests:<MethodName>`, or `/TestCaseFilter:"FullyQualifiedName~ClassAssertionFixture"`.
- Test fixtures mirror the source layout (`Tests.MarkUnit.NET/Classes/ClassAssertionFixture.cs` tests `MarkUnit/Classes/ClassAssertion.cs`). Most types are `internal`; `InternalsVisibleTo("Tests.MarkUnit")` and `("DynamicProxyGenAssembly2")` (for Moq) are set in `MarkUnit/Properties/AssemblyInfo.cs`.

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
- **Verifiers are created only in `AssertionBase.CreateVerifier` / `Instances.CreateAssertionVerifier`.** Assertion classes take an `IAssertionVerifier<T>` (tests pass a mock) and give their assertion chain a `Check` callback.
- **`Instances`** is a hand-rolled service locator used instead of a DI container (Ninject is in `packages.config` but unused). The readers are cached singletons. `Instances.ImmediateCheck` (set by `Solution.WithImmediateCheck()`) is global and only suppresses the "Passed:" output.
- **Loading**: `IAssemblyCollector` (`AssemblyCollector` walks references from a main assembly, `DirectoryAssemblyCollector` scans a folder). `IAssemblyReader` and `IClassReader` wrap reflection. `ClassInfoCollector` fills in each class's referenced namespaces and classes. `AssemblyWrapper`, `IAssembly`, `IAssemblyUtils` and related types exist so the reflection layer can be mocked.
- **`PredicateString`** is a static, global string builder. Each fluent call appends words to it so the result log reads like the rule, and `Solution.EachClass()`/etc. reset it. It's global mutable state, so rules aren't thread-safe and every new fluent method must call `PredicateString.Add(...)`.
- **Pattern matching** (`StringHelper.Matches`): `*`-prefix/suffix wildcards only (exact, starts-with, ends-with, contains), case-insensitive. These aren't regexes. Only the `…BasedOnClassName(pattern, replacement)` overloads use a regex, via `StringHelper.MatchesNameBasedOn`: `Regex.Replace` on the class name produces a wildcard pattern.
- **DSL method naming** (keep new methods consistent): `X(Expression<…> xFilter)` takes a predicate, `XMatching(string pattern)` a wildcard, `XNamed(string name)` an exact name. Filters use the third person (`Has`/`Is`/`Implements`) and assertions the plural (`Have`/`Be`/`Implement`/`Reference`/`Use`). Compile expressions once, outside the per-item lambda, and add a matching `PredicateString.Add(...)` text.

## Gotchas (current behavior)

- `Instances.ImmediateCheck` is static, so `WithImmediateCheck()` affects every later `Solution` in the process. Tests that set it must reset it (see `SolutionFixture`).
- `Instances.ClassCollector` is a single static instance shared across all `Solution`s, and `CreateClass` overwrites its `Assemblies` on each call.
- `TypeHelper.ImplementsInterface<T>` compares interface GUIDs because a code comment says `IsAssignableFrom` "does not work here". It only looks at the interfaces a type implements or inherits, never the type itself. So when you test an interface type `i` against `T`, also check `i.GUID == typeof(T).GUID` (see `InterfaceAssertion.ImplementsInterface<T>`).
