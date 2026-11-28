# MarkUnit examples

Runnable examples of architecture rules. They are built and run with the rest of `MarkUnit.sln`,
so every example here is known to work with the current version of the library.

| File | What it shows |
|---|---|
| [`MarkUnit.Examples/SampleShopArchitectureTests.cs`](MarkUnit.Examples/SampleShopArchitectureTests.cs) | Layering, placement, naming-convention and assembly rules for a small layered application |
| [`MarkUnit.Examples/SampleShop/`](MarkUnit.Examples/SampleShop) | That application: `Web` → `Services` → `Domain` ← `Data`, with one deliberate layering violation (`LegacyReportController`) |
| [`MarkUnit.Examples/MarkUnitArchitectureTests.cs`](MarkUnit.Examples/MarkUnitArchitectureTests.cs) | MarkUnit checking its own conventions (naming scheme, public API, dependencies) |

Run them after building the solution:

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\Common7\IDE\Extensions\TestPlatform\vstest.console.exe" Examples\MarkUnit.Examples\bin\Debug\MarkUnit.Examples.dll
```

In your own project the setup is the same: create a .NET Framework test project, reference
`MarkUnit.dll`, load your application with `Solution.Create().FromMainAssembly(...)` or
`.FromPath(...)`, and write one test per rule.
