# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

MarkUnit is an alpha-stage .NET library for *architectural unit tests*: it loads a solution's assemblies via reflection and lets you assert layering rules with a fluent, sentence-like API, e.g.

```csharp
var solution = Solution.Create().FromPath(@"c:\myProjects").Matching("XY.*.dll");
solution.EachClass().That().ImplementsInterface<IBackEndService>()
        .Should().BeInAssemblyMatching("XY.Services").Check();
solution.NoAssembly().That().Not().HasNameMatching("XY.DataController")
        .Should().ReferenceAssembliesMatching("System.Data").Check();
```

Every rule chain must end with `Check()`. Naming convention: filter methods after `That()` are third person (`HasNameMatching`, `ImplementsInterface`), and assertion methods after `Should()` are plural (`HaveNameMatching`, `ImplementInterface`). The README's samples are slightly out of date (it says `FromAssembly`, the code has `FromMainAssembly`), so trust the interfaces in `MarkUnit/` over the README.

## Build and test

- Old-style (non-SDK) `.csproj` files targeting **.NET Framework 4.8**, with `packages.config` NuGet. You need Visual Studio's MSBuild (`dotnet build` won't work).
- **Packages**: `packages/` is gitignored, but some files under it are committed anyway: the `.nupkg` files and XML docs, but not the DLLs. On a fresh clone, restore them, either with a NuGet restore or by extracting the `lib/` and `build/` folders from each committed `.nupkg` into its package folder. When extracting, decode `%2B` to `+` in names like `portable-net45+win8+wp8+wpa81`.
- Build: `& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" MarkUnit.sln`. Code analysis is enabled, so expect around 100 CA warnings. They aren't errors.
- Tests use MSTest 1.2 + Moq 4.8. Run them with vstest after building:
  `& "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" Tests.MarkUnit.NET\bin\Debug\Tests.MarkUnit.dll`
  For a single test: `/Tests:<MethodName>`, or `/TestCaseFilter:"FullyQualifiedName~ClassRuleFixture"`.- Test fixtures mirror the source layout (`Tests.MarkUnit.NET/Classes/ClassRuleFixture.cs` tests `MarkUnit/Classes/ClassRule.cs`). Most types are `internal`; `InternalsVisibleTo("Tests.MarkUnit")` and `("DynamicProxyGenAssembly2")` (for Moq) are set in `MarkUnit/Properties/AssemblyInfo.cs`.

## Architecture

The fluent chain is a small grammar, and each grammatical position is its own interface/class. The same pattern exists twice, under `MarkUnit/Assemblies/` (`IAssemblyInfo`) and `MarkUnit/Classes/` (`IClassInfo`, plus `ClassMatchingInterfaceCondition` for the nested `Should().ImplementInterface().That()…` assertions). A change to one usually needs the same change in the other.

```
Solution.EachClass()/NoClass()/OnlyAClass()   -> ClassPredicate         (carries a Quantifier: Each/No/Only)
  .That()/.Which()                            -> ClassCondition         (TestCollectionBase: filter methods)
     .HasNameMatching(..)                     -> ClassFilterCondition   (FilterConditionBase: .And() / .Should())
  .Should()                                   -> ClassRule              (RuleBase: assertion methods)
     .BeInAssemblyMatching(..)                -> ClassLogicalLink       (AssertionChain<T>: .And() / .Check())
  .Check()                                    -> IAssertionVerifier.Verify()
```

- **`Quantifier`** comes from `Solution`. `NegatesAssertion()` (No, Only) means no filtered item may satisfy the assertions, and `InvertsFilter()` (Only) applies `Not()` to the filter. Below the predicate it travels as the `negateAssertion` bool.
- **`Filter<T>`** is the core: it wraps a lazy `IEnumerable<T>`, `AppendCondition` adds a `Where`, and `Negate()` inverts only the *next* appended condition. Subject filtering (`That`) and assertions (`Should`) each have their own `Filter<T>`. The assertion filter starts from the subject filter's items.
- **`AssertionVerifier<T>`** compares the two. Normally every subject must survive the assertions, and with `negateAssertion` nothing may survive. It reports the result to `TestResultLogger`, which writes to the console and throws `TestNotPassedException` (message = rule text + failing names) on failure.
- **Verifiers are created only in `RuleBase.CreateVerifier` / `Instances.CreateAssertionVerifier`.** Rule classes take an `IAssertionVerifier<T>` (tests pass a mock) and give their `AssertionChain` a `Check` callback.
- **`Instances`** is a hand-rolled service locator used instead of a DI container (Ninject is in `packages.config` but unused). The readers are cached singletons. `Instances.ImmediateCheck` (set by `Solution.WithImmediateCheck()`) is global and only suppresses the "Passed:" output.
- **Loading**: `IAssemblyCollector` (`AssemblyCollector` walks references from a main assembly, `DirectoryAssemblyCollector` scans a folder). `IAssemblyReader` and `IClassReader` wrap reflection. `ClassInfoCollector` fills in each class's referenced namespaces and classes. `AssemblyWrapper`, `IAssembly`, `IAssemblyUtils` and related types exist so the reflection layer can be mocked.
- **`PredicateString`** is a static, global string builder. Each fluent call appends words to it so the result log reads like the rule, and `Solution.EachClass()`/etc. reset it. It's global mutable state, so rules aren't thread-safe and every new fluent method must call `PredicateString.Add(...)`.
- **Pattern matching** (`StringHelper.Matches`): `*`-prefix/suffix wildcards only (exact, starts-with, ends-with, contains), case-insensitive. These aren't regexes, except `UsesClassMatching`, which uses `Regex.Replace`.

## Gotchas (current behavior)

- `Instances.ImmediateCheck` is static, so `WithImmediateCheck()` affects every later `Solution` in the process. Tests that set it must reset it (see `SolutionFixture`).
- `Instances.ClassCollector` is a single static instance shared across all `Solution`s, and `CreateClass` overwrites its `Assemblies` on each call.
- `TypeHelper.ImplementsInterface<T>` compares interface GUIDs because a code comment says `IsAssignableFrom` "does not work here". It only looks at the interfaces a type implements or inherits, never the type itself. So when you test an interface type `i` against `T`, also check `i.GUID == typeof(T).GUID` (see `ClassMatchingInterfaceCondition.ImplementsInterface<T>`).
