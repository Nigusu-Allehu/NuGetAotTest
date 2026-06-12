#pragma warning disable
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using NuGet.Common;
using NuGet.Frameworks;
using NuGet.LibraryModel;
using NuGet.Versioning;

AotExerciser.Run();

internal static class AotExerciser
{
    public static void Run()
    {
        ExerciseCentralPackageVersion();
        ExerciseCentralPackageVersionNameComparer();
        ExerciseDownloadDependency();
        ExerciseFrameworkDependency();
        ExerciseFrameworkDependencyFlags();
        ExerciseFrameworkDependencyFlagsUtils();
        ExerciseKnownLibraryProperties();
        ExerciseLibrary();
        ExerciseLibraryDependency();
        ExerciseLibraryDependencyInfo();
        ExerciseLibraryDependencyReferenceType();
        ExerciseLibraryDependencyTarget();
        ExerciseLibraryDependencyTargetUtils();
        ExerciseLibraryExtensions();
        ExerciseLibraryIdentity();
        ExerciseLibraryIncludeFlags();
        ExerciseLibraryIncludeFlagUtils();
        ExerciseLibraryRange();
        ExerciseLibraryType();
        ExercisePrunePackageReference();

        Console.WriteLine("NuGet.LibraryModel AOT exerciser completed.");
    }

    private static void ExerciseCentralPackageVersion()
    {
        VersionRange versionRange = CreateVersionRange();
        var package = new CentralPackageVersion("PackageA", versionRange);
        var equalPackage = new CentralPackageVersion("packagea", versionRange);
        var differentPackage = new CentralPackageVersion("PackageB", VersionRange.Parse("[2.0.0]"));

        Consume(package.Name);
        Consume(package.VersionRange);
        Consume(package.Equals((CentralPackageVersion)null));
        Consume(package.Equals(equalPackage));
        Consume(package.Equals(differentPackage));
        Consume(package.Equals((object)equalPackage));
        Consume(package.GetHashCode());
        Consume(package.ToString());
    }

    private static void ExerciseCentralPackageVersionNameComparer()
    {
        VersionRange versionRange = CreateVersionRange();
        CentralPackageVersionNameComparer comparer = CentralPackageVersionNameComparer.Default;
        var left = new CentralPackageVersion("PackageA", versionRange);
        var right = new CentralPackageVersion("packagea", versionRange);
        var other = new CentralPackageVersion("PackageB", versionRange);

        Consume(comparer.Equals(left, right));
        Consume(comparer.Equals(left, other));
        Consume(comparer.Equals(left, null));
        Consume(comparer.GetHashCode(left));
    }

    private static void ExerciseDownloadDependency()
    {
        VersionRange versionRange = CreateVersionRange();
        var dependency = new DownloadDependency("PackageA", versionRange);
        var equalDependency = new DownloadDependency("packagea", versionRange);
        var otherDependency = new DownloadDependency("PackageB", VersionRange.Parse("[2.0.0]"));
        LibraryRange converted = dependency;

        Consume(dependency.Name);
        Consume(dependency.VersionRange);
        Consume(converted);
        Consume(dependency.CompareTo(null));
        Consume(dependency.CompareTo(equalDependency));
        Consume(dependency.CompareTo(otherDependency));
        Consume(dependency.Equals((DownloadDependency)null));
        Consume(dependency.Equals(equalDependency));
        Consume(dependency.Equals((object)equalDependency));
        Consume(dependency.GetHashCode());
        Consume(dependency.ToString());
    }

    private static void ExerciseFrameworkDependency()
    {
        var dependency = new FrameworkDependency("Microsoft.NETCore.App", FrameworkDependencyFlags.None);
        var equalDependency = new FrameworkDependency("microsoft.netcore.app", FrameworkDependencyFlags.None);
        var otherDependency = new FrameworkDependency("Microsoft.WindowsDesktop.App", FrameworkDependencyFlags.All);

        Consume(dependency.Name);
        Consume(dependency.PrivateAssets);
        Consume(dependency.CompareTo(null));
        Consume(dependency.CompareTo(equalDependency));
        Consume(dependency.CompareTo(otherDependency));
        Consume(dependency.Equals((FrameworkDependency)null));
        Consume(dependency.Equals(equalDependency));
        Consume(dependency.GetHashCode());
    }

    private static void ExerciseFrameworkDependencyFlags()
    {
        Consume(FrameworkDependencyFlags.None);
        Consume(FrameworkDependencyFlags.All);
    }

    private static void ExerciseFrameworkDependencyFlagsUtils()
    {
        Consume(FrameworkDependencyFlagsUtils.Default);
        Consume(FrameworkDependencyFlagsUtils.GetFlagString(FrameworkDependencyFlags.None));
        Consume(FrameworkDependencyFlagsUtils.GetFlagString(FrameworkDependencyFlags.All));
        Consume(FrameworkDependencyFlagsUtils.GetFlags((IEnumerable<string>)new[] { "None", "All" }));
        Consume(FrameworkDependencyFlagsUtils.GetFlags((IEnumerable<string>)Array.Empty<string>()));
        Consume(FrameworkDependencyFlagsUtils.GetFlags((IEnumerable<string>)null));
        Consume(FrameworkDependencyFlagsUtils.GetFlags("None,All"));
        Consume(FrameworkDependencyFlagsUtils.GetFlags(string.Empty));
        Consume(FrameworkDependencyFlagsUtils.GetFlags((string)null));
    }

    private static void ExerciseKnownLibraryProperties()
    {
        Consume(KnownLibraryProperties.AssemblyPath);
        Consume(KnownLibraryProperties.FrameworkAssemblies);
        Consume(KnownLibraryProperties.FrameworkReferences);
        Consume(KnownLibraryProperties.LockFileLibrary);
        Consume(KnownLibraryProperties.LockFileTargetLibrary);
        Consume(KnownLibraryProperties.MSBuildProjectPath);
        Consume(KnownLibraryProperties.PackageSpec);
        Consume(KnownLibraryProperties.ProjectFrameworks);
        Consume(KnownLibraryProperties.ProjectRestoreMetadataFiles);
        Consume(KnownLibraryProperties.ProjectStyle);
        Consume(KnownLibraryProperties.TargetFrameworkInformation);
    }

    private static void ExerciseLibrary()
    {
        LibraryRange libraryRange = CreateLibraryRange("PackageA");
        LibraryIdentity identity = CreateLibraryIdentity("PackageA");
        LibraryDependency dependency = CreateLibraryDependency("PackageA");

        var emptyLibrary = new Library
        {
            LibraryRange = CreateLibraryRange("Empty"),
            Identity = CreateLibraryIdentity("Empty"),
            Dependencies = Array.Empty<LibraryDependency>(),
        };
        Consume(emptyLibrary.ToString());

        var library = new Library(libraryRange, identity, new[] { dependency });
        Consume(Library.IdentityComparer);
        Consume(library.LibraryRange);
        Consume(library.Identity);
        Consume(library.Dependencies);

        library.Resolved = false;
        Consume(library.Resolved);

        library.Path = "C:\\packages\\PackageA";
        Consume(library.Path);

        library.Items = new Dictionary<string, object>();
        library[KnownLibraryProperties.AssemblyPath] = "C:\\packages\\PackageA\\lib\\net10.0\\PackageA.dll";
        Consume(library.Items);
        Consume(library[KnownLibraryProperties.AssemblyPath]);

        library.LibraryRange = CreateLibraryRange("PackageB");
        library.Identity = CreateLibraryIdentity("PackageB");
        library.Dependencies = new[] { CreateLibraryDependency("PackageB") };
        Consume(library.LibraryRange);
        Consume(library.Identity);
        Consume(library.Dependencies);
        Consume(library.ToString());

        Consume(Library.IdentityComparer.Equals(library, library));
        Consume(Library.IdentityComparer.Equals(library, new Library(CreateLibraryRange("PackageB"), CreateLibraryIdentity("PackageB"), Array.Empty<LibraryDependency>())));
        Consume(Library.IdentityComparer.GetHashCode(library));
    }

    private static void ExerciseLibraryDependency()
    {
        LibraryRange range = CreateLibraryRange("PackageA");
        var defaultDependency = new LibraryDependency
        {
            LibraryRange = range,
            IncludeType = LibraryIncludeFlags.Runtime | LibraryIncludeFlags.Build,
            SuppressParent = LibraryIncludeFlagUtils.DefaultSuppressParent,
            NoWarn = default,
            AutoReferenced = true,
            GeneratePathProperty = true,
            VersionCentrallyManaged = true,
            ReferenceType = LibraryDependencyReferenceType.Direct,
            Aliases = "AliasA",
            VersionOverride = VersionRange.Parse("[2.0.0]")
        };
        var rangeDependency = new LibraryDependency(CreateLibraryRange("PackageB"));
        var copyDependency = new LibraryDependency(defaultDependency);

        Consume(defaultDependency.LibraryRange);
        Consume(defaultDependency.IncludeType);
        Consume(defaultDependency.SuppressParent);
        Consume(defaultDependency.NoWarn);
        Consume(defaultDependency.Name);
        Consume(defaultDependency.AutoReferenced);
        Consume(defaultDependency.VersionCentrallyManaged);
        Consume(defaultDependency.ReferenceType);
        Consume(defaultDependency.GeneratePathProperty);
        Consume(defaultDependency.Aliases);
        Consume(defaultDependency.VersionOverride);
        Consume(rangeDependency);
        Consume(copyDependency);
        Consume(defaultDependency.Equals((LibraryDependency)null));
        Consume(defaultDependency.Equals(copyDependency));
        Consume(defaultDependency.Equals((object)copyDependency));
        Consume(defaultDependency.GetHashCode());
        Consume(defaultDependency.ToString());
    }

    private static void ExerciseLibraryDependencyInfo()
    {
        LibraryIdentity identity = CreateLibraryIdentity("PackageA");
        NuGetFramework framework = CreateFramework();
        LibraryDependency dependency = CreateLibraryDependency("PackageA");

        var info = new LibraryDependencyInfo(identity, resolved: true, framework, new[] { dependency });
        LibraryDependencyInfo created = LibraryDependencyInfo.Create(identity, framework, new[] { dependency });
        LibraryDependencyInfo unresolved = LibraryDependencyInfo.CreateUnresolved(identity, framework);

        Consume(info.Library);
        Consume(info.Resolved);
        Consume(info.Framework);
        Consume(info.Dependencies);
        Consume(created);
        Consume(unresolved);
    }

    private static void ExerciseLibraryDependencyReferenceType()
    {
        Consume(LibraryDependencyReferenceType.None);
        Consume(LibraryDependencyReferenceType.Transitive);
        Consume(LibraryDependencyReferenceType.Direct);
    }

    private static void ExerciseLibraryDependencyTarget()
    {
        Consume(LibraryDependencyTarget.None);
        Consume(LibraryDependencyTarget.Package);
        Consume(LibraryDependencyTarget.Project);
        Consume(LibraryDependencyTarget.ExternalProject);
        Consume(LibraryDependencyTarget.Assembly);
        Consume(LibraryDependencyTarget.Reference);
        Consume(LibraryDependencyTarget.WinMD);
        Consume(LibraryDependencyTarget.PackageProjectExternal);
        Consume(LibraryDependencyTarget.All);
    }

    private static void ExerciseLibraryDependencyTargetUtils()
    {
        Consume(LibraryDependencyTarget.Package.AsString());
        Consume(LibraryDependencyTarget.PackageProjectExternal.AsString());
        Consume(LibraryDependencyTargetUtils.GetFlagString(LibraryDependencyTarget.None));
        Consume(LibraryDependencyTargetUtils.GetFlagString(LibraryDependencyTarget.All));
        Consume(LibraryDependencyTargetUtils.GetFlagString(LibraryDependencyTarget.Package | LibraryDependencyTarget.Reference));
        Consume(LibraryDependencyTargetUtils.Parse(null));
        Consume(LibraryDependencyTargetUtils.Parse(string.Empty));
        Consume(LibraryDependencyTargetUtils.Parse("package"));
        Consume(LibraryDependencyTargetUtils.Parse("package, project, externalproject, assembly, reference, winmd, all"));
    }

    private static void ExerciseLibraryExtensions()
    {
        var library = new Library(CreateLibraryRange("PackageA"), CreateLibraryIdentity("PackageA"), new[] { CreateLibraryDependency("PackageA") })
        {
            Items = new Dictionary<string, object>
            {
                ["StringValue"] = "hello",
                ["IntValue"] = 42,
            }
        };
        LibraryRange libraryRange = CreateLibraryRange("PackageA");
        LibraryRange otherRange = new LibraryRange("PackageA", LibraryDependencyTarget.Project);
        LibraryRange unrelatedRange = new LibraryRange("PackageB", LibraryDependencyTarget.Reference);

        Consume(library.GetItem<string>("StringValue"));
        Consume(library.GetItem<int>("IntValue"));
        Consume(library.GetItem<string>("Missing"));
        Consume(library.GetRequiredItem<string>("StringValue"));

        try
        {
            Consume(library.GetRequiredItem<string>("Missing"));
        }
        catch (KeyNotFoundException ex)
        {
            Consume(ex.Message);
        }

        Consume(libraryRange.IsEclipsedBy(otherRange));
        Consume(libraryRange.IsEclipsedBy(unrelatedRange));
    }

    private static void ExerciseLibraryIdentity()
    {
        var emptyIdentity = new LibraryIdentity
        {
            Name = "PackageA",
            Version = NuGetVersion.Parse("1.0.0"),
            Type = LibraryType.Package,
        };
        var identity = new LibraryIdentity("PackageA", NuGetVersion.Parse("1.0.0"), LibraryType.Package);
        var equalIdentity = new LibraryIdentity("packagea", NuGetVersion.Parse("1.0.0"), LibraryType.Package);
        var otherIdentity = new LibraryIdentity("PackageB", NuGetVersion.Parse("2.0.0"), LibraryType.Project);
        LibraryRange converted = identity;

        Consume(emptyIdentity.Name);
        Consume(emptyIdentity.Version);
        Consume(emptyIdentity.Type);
        Consume(identity.Name);
        Consume(identity.Version);
        Consume(identity.Type);
        Consume(converted);
        Consume(identity.CompareTo(null));
        Consume(identity.CompareTo(equalIdentity));
        Consume(identity.CompareTo(otherIdentity));
        Consume(identity.Equals((LibraryIdentity)null));
        Consume(identity.Equals(equalIdentity));
        Consume(identity.Equals((object)equalIdentity));
        Consume(identity == equalIdentity);
        Consume(identity != otherIdentity);
        Consume(identity.GetHashCode());
        Consume(identity.ToString());
    }

    private static void ExerciseLibraryIncludeFlags()
    {
        Consume(LibraryIncludeFlags.None);
        Consume(LibraryIncludeFlags.Runtime);
        Consume(LibraryIncludeFlags.Compile);
        Consume(LibraryIncludeFlags.Build);
        Consume(LibraryIncludeFlags.Native);
        Consume(LibraryIncludeFlags.ContentFiles);
        Consume(LibraryIncludeFlags.Analyzers);
        Consume(LibraryIncludeFlags.BuildTransitive);
        Consume(LibraryIncludeFlags.All);
    }

    private static void ExerciseLibraryIncludeFlagUtils()
    {
        Consume(LibraryIncludeFlagUtils.DefaultSuppressParent);
        Consume(LibraryIncludeFlagUtils.NoContent);
        Consume(LibraryIncludeFlags.Runtime.AsString());
        Consume((LibraryIncludeFlags.Build | LibraryIncludeFlags.BuildTransitive).AsString());
        Consume(LibraryIncludeFlagUtils.GetFlagString(LibraryIncludeFlags.None));
        Consume(LibraryIncludeFlagUtils.GetFlagString(LibraryIncludeFlags.All));
        Consume(LibraryIncludeFlagUtils.GetFlagString(LibraryIncludeFlags.Runtime | LibraryIncludeFlags.Compile));
        Consume(LibraryIncludeFlagUtils.GetFlags((IEnumerable<string>)new[] { "runtime", "compile", "buildtransitive", "all" }));
        Consume(LibraryIncludeFlagUtils.GetFlags("runtime, build", LibraryIncludeFlags.None));
        Consume(LibraryIncludeFlagUtils.GetFlags(string.Empty, LibraryIncludeFlags.All));
    }

    private static void ExerciseLibraryRange()
    {
        var emptyRange = new LibraryRange
        {
            Name = "PackageA",
            VersionRange = CreateVersionRange(),
            TypeConstraint = LibraryDependencyTarget.Package,
        };
        var nameOnlyRange = new LibraryRange("PackageA");
        var nameAndTargetRange = new LibraryRange("PackageA", LibraryDependencyTarget.Project);
        var fullRange = new LibraryRange("PackageA", CreateVersionRange(), LibraryDependencyTarget.Reference);
        var copyRange = new LibraryRange(fullRange);
        var equivalentRange = new LibraryRange("packagea", CreateVersionRange(), LibraryDependencyTarget.Reference);
        var differentRange = new LibraryRange("PackageB", VersionRange.Parse("[3.0.0]"), LibraryDependencyTarget.ExternalProject);

        Consume(emptyRange.Name);
        Consume(emptyRange.VersionRange);
        Consume(emptyRange.TypeConstraint);
        Consume(nameOnlyRange);
        Consume(nameAndTargetRange);
        Consume(fullRange);
        Consume(copyRange);
        Consume(fullRange.ToLockFileDependencyGroupString());
        Consume(fullRange.TypeConstraintAllows(LibraryDependencyTarget.Reference));
        Consume(fullRange.TypeConstraintAllows(LibraryDependencyTarget.Package));
        Consume(fullRange.TypeConstraintAllowsAnyOf(LibraryDependencyTarget.Reference | LibraryDependencyTarget.Package));
        Consume(fullRange.TypeConstraintAllowsAnyOf(LibraryDependencyTarget.Package));
        Consume(fullRange.Equals((LibraryRange)null));
        Consume(fullRange.Equals(equivalentRange));
        Consume(fullRange.Equals((object)equivalentRange));
        Consume(fullRange == equivalentRange);
        Consume(fullRange != differentRange);
        Consume(fullRange.GetHashCode());
        Consume(fullRange.ToString());
    }

    private static void ExerciseLibraryType()
    {
        LibraryType defaultType = new LibraryType();
        LibraryType parsedKnown = LibraryType.Parse("package");
        LibraryType parsedUnknown = LibraryType.Parse("custom");

        Consume(LibraryType.Project);
        Consume(LibraryType.ExternalProject);
        Consume(LibraryType.Package);
        Consume(LibraryType.Assembly);
        Consume(LibraryType.Reference);
        Consume(LibraryType.WinMD);
        Consume(LibraryType.Unresolved);
        Consume(defaultType.Value);
        Consume(defaultType.IsKnown);
        Consume(parsedKnown.Value);
        Consume(parsedKnown.IsKnown);
        Consume(parsedUnknown.Value);
        Consume(parsedUnknown.IsKnown);
        Consume(parsedKnown.Equals(LibraryType.Package));
        Consume(parsedKnown.Equals((object)LibraryType.Package));
        Consume(parsedKnown == LibraryType.Package);
        Consume(parsedKnown != parsedUnknown);
        Consume(parsedKnown.GetHashCode());
        Consume(parsedKnown.ToString());

        string defaultTypeString = defaultType;
        string packageTypeString = LibraryType.Package;
        Consume(defaultTypeString);
        Consume(packageTypeString);
    }

    private static void ExercisePrunePackageReference()
    {
        VersionRange versionRange = VersionRange.Parse("(,2.0.0]");
        var reference = new PrunePackageReference("PackageA", versionRange);
        var equalReference = new PrunePackageReference("packagea", versionRange);
        var createdReference = PrunePackageReference.Create("PackageA", "2.0.0");

        Consume(reference.Name);
        Consume(reference.VersionRange);
        Consume(createdReference);
        Consume(reference.Equals((PrunePackageReference)null));
        Consume(reference.Equals(equalReference));
        Consume(reference.Equals((object)equalReference));
        Consume(reference.GetHashCode());
        Consume(reference.ToString());

        try
        {
            Consume(PrunePackageReference.Create("PackageA", string.Empty));
        }
        catch (ArgumentException ex)
        {
            Consume(ex.Message);
        }
    }

    private static LibraryDependency CreateLibraryDependency(string name)
    {
        return new LibraryDependency(CreateLibraryRange(name))
        {
            IncludeType = LibraryIncludeFlags.All,
            SuppressParent = LibraryIncludeFlagUtils.DefaultSuppressParent,
            NoWarn = ImmutableArray<NuGetLogCode>.Empty,
            AutoReferenced = false,
            GeneratePathProperty = false,
            VersionCentrallyManaged = false,
            ReferenceType = LibraryDependencyReferenceType.Direct,
            Aliases = "Alias",
            VersionOverride = VersionRange.Parse("[1.0.0]"),
        };
    }

    private static LibraryIdentity CreateLibraryIdentity(string name)
    {
        return new LibraryIdentity(name, NuGetVersion.Parse("1.0.0"), LibraryType.Package);
    }

    private static LibraryRange CreateLibraryRange(string name)
    {
        return new LibraryRange(name, CreateVersionRange(), LibraryDependencyTarget.Package);
    }

    private static NuGetFramework CreateFramework()
    {
        return NuGetFramework.Parse("net10.0");
    }

    private static VersionRange CreateVersionRange()
    {
        return VersionRange.Parse("[1.0.0, 2.0.0)");
    }

    private static void Consume<T>(T value)
    {
        GC.KeepAlive(value);
    }
}