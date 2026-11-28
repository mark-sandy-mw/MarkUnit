# MarkUnit
Architectual Unittesting

Add architectual constraints to your solution. Enforce strict layers by checking assembly and class dependencies.

Example:


    // We load a solution by specifying the path and a name filter. We could also specify any assembly. 
    var solution = Solution.Create().FromPath("c:\myProjects").Matching("XY.*"); 
    
    // We now declare our architectual rules and check them
    solution.EachClass().That().ImplementsInterface<IBackEndService>().Should().BeDeclaredInAssemblyMatching("XY.Services").Check();
    solution.NoAssembly().That().Not().HasNameMatching("XY.DataController").Should().ReferenceAssembliesMatching("System.Data").Check();
    ...
    

Basically, you will first create a solution, i.e. load all assemblies of your solution. There are two ways to do this. 
The first described above will load all assemblies (.dll and .exe files) from a given directory whose assembly name matches a certain pattern.
The second method is done by specifying the main assembly, e.g. the assembly of your 'program'.

    var solution = Solution.Create().FromMainAssembly(typeof(MainWindow).Assembly).Matching("XY.*");
	
This will load all assemblies that are referenced by the given assembly and their references. As this will also include all .NET and third party assemblies, you might consider filtering to use only the assemblies of your solution. Rules only check the assemblies (and their classes) that match the pattern; the pattern is matched against the assembly name, without ".dll".

    
The project is in it's alpha state and requires tests, review and code improvements.
    

You can now create your first constraint and check it.

   solution
     .EachClass()
	 .That()
	 .ImplementsInterface<IBackEndService>()
	 .Should()
	 .BeDeclaredInAssemblyMatching("XY.Services")
	 .Check();
	 
The last method to call must be 'Check()'. It evaluates the constraint and, if it fails, throws a `TestNotPassedException` whose message contains the constraint and all failing elements.

Method names follow one convention:

* Filters after `That()` are third person (`HasName…`, `IsDeclaredIn…`, `Implements…`), assertions after `Should()` are plural (`HaveName…`, `BeDeclaredIn…`, `Implement…`).
* `X(expression)` takes a predicate, `XMatching("pattern")` a wildcard pattern (`*` matches any characters, anywhere, e.g. `"XY.*.Services"`; case-insensitive), `XNamed("name")` an exact name.
* `…BasedOnClassName(…)` compares a name with one computed from the class name, e.g. `Should().ImplementInterface().That().HasNameBasedOnClassName()` for `MyClass : IMyClass`.