#pragma warning disable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Frameworks;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.Protocol.Core.Types;
using NuGet.Resolver;
using NuGet.Versioning;

NuGetResolverAotExerciser.ExerciseAll();

internal static class NuGetResolverAotExerciser
{
    public static void ExerciseAll()
    {
        ExerciseCombinationSolver();
        ExerciseCompareWrapper();
        ExerciseDependencyBehavior();
        ExerciseNuGetResolverConstraintException();
        ExerciseNuGetResolverException();
        ExerciseNuGetResolverInputException();
        ExercisePackageResolver();
        ExercisePackageResolverContext();
        ExerciseResolverComparer();
        ExerciseResolverInputSort();
        ExerciseResolverPackage();
        ExerciseResolverUtility();
    }

    private static void ExerciseCombinationSolver()
    {
        _ = typeof(CombinationSolver<int>);

        CompareWrapper<int> comparer = new CompareWrapper<int>(CompareNumbersAscending);
        List<List<int>> groupedItems = new List<List<int>>
        {
            new List<int> { 2, 1 },
            new List<int> { 3, 2 },
        };

        IEnumerable<int>? diagnosticOutput = null;
        IEnumerable<int>? solution = CombinationSolver<int>.FindSolution(
            groupedItems,
            comparer,
            RejectNonMatchingNumbers,
            partialSolution => diagnosticOutput = partialSolution.ToList());

        _ = solution?.ToList();
        _ = diagnosticOutput?.ToList();
    }

    private static void ExerciseCompareWrapper()
    {
        _ = typeof(CompareWrapper<string>);

        CompareWrapper<string> comparer = new CompareWrapper<string>(StringComparer.Ordinal.Compare);
        _ = comparer.Compare("alpha", "beta");
    }

    private static void ExerciseDependencyBehavior()
    {
        _ = DependencyBehavior.Ignore;
        _ = DependencyBehavior.Lowest;
        _ = DependencyBehavior.HighestPatch;
        _ = DependencyBehavior.HighestMinor;
        _ = DependencyBehavior.Highest;
    }

    private static void ExerciseNuGetResolverConstraintException()
    {
        NuGetResolverConstraintException exception = new NuGetResolverConstraintException("constraint");
        TestNuGetResolverConstraintException deserialized = new TestNuGetResolverConstraintException(
            CreateSerializationInfo(exception),
            CreateStreamingContext());

        _ = exception.Message;
        _ = deserialized.Message;
    }

    private static void ExerciseNuGetResolverException()
    {
        NuGetResolverException exception = new NuGetResolverException("resolver");
        TestNuGetResolverException deserialized = new TestNuGetResolverException(
            CreateSerializationInfo(exception),
            CreateStreamingContext());

        _ = exception.Message;
        _ = deserialized.Message;
    }

    private static void ExerciseNuGetResolverInputException()
    {
        NuGetResolverInputException exception = new NuGetResolverInputException("input");
        TestNuGetResolverInputException deserialized = new TestNuGetResolverInputException(
            CreateSerializationInfo(exception),
            CreateStreamingContext());

        _ = exception.Message;
        _ = deserialized.Message;
    }

    private static void ExercisePackageResolver()
    {
        _ = typeof(PackageResolver);

        PackageResolver resolver = new PackageResolver();
        PackageResolverContext context = CreateSuccessfulContext();
        IEnumerable<PackageIdentity> resolved = resolver.Resolve(context, CancellationToken.None);

        _ = resolved.ToList();
    }

    private static void ExercisePackageResolverContext()
    {
        _ = typeof(PackageResolverContext);

        PackageResolverContext context = CreateSuccessfulContext();

        _ = context.AvailablePackages.ToList();
        _ = context.DependencyBehavior;
        _ = context.Log;
        _ = context.PackageSources.ToList();
        _ = context.PackagesConfig.ToList();
        _ = context.PreferredVersions.ToList();
        _ = context.RequiredPackageIds.ToList();
        _ = context.TargetIds.ToList();
    }

    private static void ExerciseResolverComparer()
    {
        _ = typeof(ResolverComparer);

        ResolverComparer comparer = new ResolverComparer(
            DependencyBehavior.Lowest,
            CreatePreferredVersions(),
            CreateTargetIds());

        ResolverPackage left = new ResolverPackage("B", new NuGetVersion(1, 0, 0));
        ResolverPackage right = new ResolverPackage("B", new NuGetVersion(2, 0, 0));

        _ = comparer.Compare(left, right);
    }

    private static void ExerciseResolverInputSort()
    {
        _ = typeof(ResolverInputSort);

        List<List<ResolverPackage>> grouped = CreateGroupedResolverPackages();
        PackageResolverContext context = CreateSuccessfulContext();
        List<List<ResolverPackage>> flattened = ResolverInputSort.TreeFlatten(grouped, context);

        _ = flattened.Select(group => group.First().Id).ToList();
    }

    private static void ExerciseResolverPackage()
    {
        _ = typeof(ResolverPackage);

        PackageDependency dependency = CreateDependency("B", "[1.0.0, 3.0.0)");
        PackageDependencyInfo dependencyInfo = new PackageDependencyInfo(
            "A",
            new NuGetVersion(1, 0, 0),
            new[] { dependency });

        ResolverPackage fromInfo = new ResolverPackage(dependencyInfo, listed: true, absent: false);
        ResolverPackage idOnly = new ResolverPackage("B");
        ResolverPackage idAndVersion = new ResolverPackage("B", new NuGetVersion(1, 0, 0));
        ResolverPackage full = new ResolverPackage(
            "A",
            new NuGetVersion(1, 0, 0),
            new[] { dependency },
            listed: true,
            absent: false);

        _ = full.Absent;
        _ = full.Equals(fromInfo);
        _ = full.Equals((object)fromInfo);
        _ = full.FindDependencyRange("B");
        _ = full.GetHashCode();
        _ = full.ToString();
        _ = idOnly.ToString();
        _ = idAndVersion.ToString();
    }

    private static void ExerciseResolverUtility()
    {
        _ = typeof(ResolverUtility);

        List<ResolverPackage> chainPackages = CreateChainPackages();
        List<ResolverPackage> circularPackages = CreateCircularPackages();
        ResolverPackage dependencyOwner = new ResolverPackage(
            "Owner",
            new NuGetVersion(1, 0, 0),
            new[] { CreateDependency("Dependency", "[1.0.0, )") },
            listed: true,
            absent: false);
        PackageIdentity dependencyIdentity = new PackageIdentity("Dependency", new NuGetVersion(1, 0, 0));
        IEnumerable<PackageDependencyInfo> availablePackages = CreateDiagnosticAvailablePackages();
        List<PackageReference> packagesConfig = CreateDiagnosticPackagesConfig();
        List<PackageSource> packageSources = CreatePackageSources();
        List<ResolverPackage> brokenSolution = CreateBrokenSolution();
        HashSet<string> targets = new HashSet<string>(new[] { "A" }, StringComparer.OrdinalIgnoreCase);

        _ = ResolverUtility.FindFirstCircularDependency(circularPackages).ToList();
        _ = ResolverUtility.GetDiagnosticMessage(
            brokenSolution,
            availablePackages,
            packagesConfig,
            new[] { "A" },
            packageSources);
        _ = ResolverUtility.GetLowestDistanceFromTarget("C", targets, chainPackages);
        _ = ResolverUtility.IsDependencySatisfied(dependencyOwner.Dependencies.Single(), dependencyIdentity);
        _ = ResolverUtility.TopologicalSort(chainPackages).ToList();
    }

    private static PackageResolverContext CreateSuccessfulContext()
    {
        List<PackageReference> packagesConfig = new List<PackageReference>
        {
            new PackageReference(new PackageIdentity("B", new NuGetVersion(1, 0, 0)), NuGetFramework.AnyFramework),
        };

        PackageResolverContext context = new PackageResolverContext(
            DependencyBehavior.Lowest,
            CreateTargetIds(),
            new[] { "B" },
            packagesConfig,
            CreatePreferredVersions(),
            CreateAvailablePackages(),
            CreatePackageSources(),
            NullLogger.Instance);

        return context;
    }

    private static HashSet<PackageIdentity> CreatePreferredVersions()
    {
        HashSet<PackageIdentity> preferredVersions = new HashSet<PackageIdentity>(PackageIdentity.Comparer)
        {
            new PackageIdentity("B", new NuGetVersion(1, 0, 0)),
        };

        return preferredVersions;
    }

    private static HashSet<string> CreateTargetIds()
    {
        HashSet<string> targetIds = new HashSet<string>(new[] { "A" }, StringComparer.OrdinalIgnoreCase);
        return targetIds;
    }

    private static List<SourcePackageDependencyInfo> CreateAvailablePackages()
    {
        List<SourcePackageDependencyInfo> packages = new List<SourcePackageDependencyInfo>
        {
            CreateSourcePackage("A", "1.0.0", new[] { CreateDependency("B", "[1.0.0, 3.0.0)") }),
            CreateSourcePackage("B", "1.0.0"),
            CreateSourcePackage("B", "2.0.0"),
        };

        return packages;
    }

    private static List<List<ResolverPackage>> CreateGroupedResolverPackages()
    {
        List<List<ResolverPackage>> grouped = new List<List<ResolverPackage>>
        {
            new List<ResolverPackage>
            {
                new ResolverPackage(
                    "A",
                    new NuGetVersion(1, 0, 0),
                    new[] { CreateDependency("B", "[1.0.0, )") },
                    listed: true,
                    absent: false),
            },
            new List<ResolverPackage>
            {
                new ResolverPackage(
                    "B",
                    new NuGetVersion(1, 0, 0),
                    new[] { CreateDependency("C", "[1.0.0, )") },
                    listed: true,
                    absent: false),
            },
            new List<ResolverPackage>
            {
                new ResolverPackage("C", new NuGetVersion(1, 0, 0)),
            },
        };

        return grouped;
    }

    private static List<ResolverPackage> CreateChainPackages()
    {
        List<ResolverPackage> packages = new List<ResolverPackage>
        {
            new ResolverPackage(
                "A",
                new NuGetVersion(1, 0, 0),
                new[] { CreateDependency("B", "[1.0.0, )") },
                listed: true,
                absent: false),
            new ResolverPackage(
                "B",
                new NuGetVersion(1, 0, 0),
                new[] { CreateDependency("C", "[1.0.0, )") },
                listed: true,
                absent: false),
            new ResolverPackage("C", new NuGetVersion(1, 0, 0)),
        };

        return packages;
    }

    private static List<ResolverPackage> CreateCircularPackages()
    {
        List<ResolverPackage> packages = new List<ResolverPackage>
        {
            new ResolverPackage(
                "X",
                new NuGetVersion(1, 0, 0),
                new[] { CreateDependency("Y", "[1.0.0, )") },
                listed: true,
                absent: false),
            new ResolverPackage(
                "Y",
                new NuGetVersion(1, 0, 0),
                new[] { CreateDependency("X", "[1.0.0, )") },
                listed: true,
                absent: false),
        };

        return packages;
    }

    private static List<ResolverPackage> CreateBrokenSolution()
    {
        List<ResolverPackage> packages = new List<ResolverPackage>
        {
            new ResolverPackage(
                "A",
                new NuGetVersion(1, 0, 0),
                new[] { CreateDependency("Missing", "[1.0.0, )") },
                listed: true,
                absent: false),
        };

        return packages;
    }

    private static IEnumerable<PackageDependencyInfo> CreateDiagnosticAvailablePackages()
    {
        List<PackageDependencyInfo> packages = new List<PackageDependencyInfo>
        {
            new PackageDependencyInfo("A", new NuGetVersion(1, 0, 0), new[] { CreateDependency("Missing", "[1.0.0, )") }),
        };

        return packages;
    }

    private static List<PackageReference> CreateDiagnosticPackagesConfig()
    {
        List<PackageReference> packagesConfig = new List<PackageReference>
        {
            new PackageReference(new PackageIdentity("A", new NuGetVersion(1, 0, 0)), NuGetFramework.AnyFramework),
        };

        return packagesConfig;
    }

    private static List<PackageSource> CreatePackageSources()
    {
        List<PackageSource> packageSources = new List<PackageSource>
        {
            new PackageSource("https://example.test/v3/index.json", "Example", isEnabled: true),
        };

        return packageSources;
    }

    private static SourcePackageDependencyInfo CreateSourcePackage(
        string id,
        string version,
        IEnumerable<PackageDependency>? dependencies = null)
    {
        SourcePackageDependencyInfo package = new SourcePackageDependencyInfo(
            id,
            NuGetVersion.Parse(version),
            dependencies ?? Array.Empty<PackageDependency>(),
            listed: true,
            source: null);

        return package;
    }

    private static PackageDependency CreateDependency(string id, string range)
    {
        PackageDependency dependency = new PackageDependency(id, VersionRange.Parse(range));
        return dependency;
    }

    private static SerializationInfo CreateSerializationInfo(Exception exception)
    {
        SerializationInfo serializationInfo = new SerializationInfo(exception.GetType(), new FormatterConverter());
        exception.GetObjectData(serializationInfo, CreateStreamingContext());
        return serializationInfo;
    }

    private static StreamingContext CreateStreamingContext()
    {
        StreamingContext streamingContext = new StreamingContext(StreamingContextStates.All);
        return streamingContext;
    }

    private static int CompareNumbersAscending(int left, int right)
    {
        return left.CompareTo(right);
    }

    private static bool RejectNonMatchingNumbers(int left, int right)
    {
        return left != right;
    }

    private sealed class TestNuGetResolverException : NuGetResolverException
    {
        public TestNuGetResolverException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    private sealed class TestNuGetResolverConstraintException : NuGetResolverConstraintException
    {
        public TestNuGetResolverConstraintException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    private sealed class TestNuGetResolverInputException : NuGetResolverInputException
    {
        public TestNuGetResolverInputException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
