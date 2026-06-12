#pragma warning disable
using NuGet.Common;
using NuGet.Configuration;
using NuGet.DependencyResolver;
using NuGet.Frameworks;
using NuGet.LibraryModel;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.Protocol.Core.Types;
using NuGet.RuntimeModel;
using NuGet.Versioning;

AotExerciser.Exercise();

internal static class AotExerciser
{
    public static void Exercise()
    {
        ExerciseDisposition();
        ExerciseAnalyzeResult();
        ExerciseDowngradeResult();
        ExerciseGraphEdge();
        ExerciseGraphItem();
        ExerciseGraphItemKeyComparer();
        ExerciseGraphNode();
        ExerciseGraphOperations();
        ExerciseInterfaces();
        ExerciseLibraryRangeCacheKey();
        ExerciseLocalDependencyProvider();
        ExerciseLocalMatch();
        ExerciseLockFileCacheKey();
        ExercisePackagingUtility();
        ExerciseRemoteDependencyWalker();
        ExerciseRemoteMatch();
        ExerciseRemoteResolveResult();
        ExerciseRemoteWalkContext();
        ExerciseResolverUtility();
        ExerciseTracker();
        ExerciseVersionConflictResult();
    }

    private static void ExerciseDisposition()
    {
        var acceptable = Disposition.Acceptable;
        var rejected = Disposition.Rejected;
        var accepted = Disposition.Accepted;
        var potentiallyDowngraded = Disposition.PotentiallyDowngraded;
        var cycle = Disposition.Cycle;
    }

    private static void ExerciseAnalyzeResult()
    {
        var left = new AnalyzeResult<RemoteResolveResult>();
        var right = new AnalyzeResult<RemoteResolveResult>();
        _ = left.Downgrades;
        _ = left.VersionConflicts;
        _ = left.Cycles;
        left.Combine(right);
    }

    private static void ExerciseDowngradeResult()
    {
        var result = new DowngradeResult<RemoteResolveResult>();
        var from = CreateGraphNode("DowngradedFrom", "2.0.0");
        var to = CreateGraphNode("DowngradedTo", "1.0.0");
        result.DowngradedFrom = from;
        result.DowngradedTo = to;
        _ = result.DowngradedFrom;
        _ = result.DowngradedTo;
    }

    private static void ExerciseGraphEdge()
    {
        var outerItem = CreateGraphItem("Outer", "1.0.0");
        var innerItem = CreateGraphItem("Inner", "1.0.0");
        var outerDependency = CreateLibraryDependency("OuterDependency", "[1.0.0]");
        var innerDependency = CreateLibraryDependency("InnerDependency", "[1.0.0]");
        var outerEdge = new GraphEdge<RemoteResolveResult>(null!, outerItem, outerDependency);
        var edge = new GraphEdge<RemoteResolveResult>(outerEdge, innerItem, innerDependency);
        _ = edge.Edge;
        _ = edge.Item;
        _ = edge.OuterEdge;
    }

    private static void ExerciseGraphItem()
    {
        var key = CreateLibraryIdentity("GraphItem", "1.0.0");
        var item = new GraphItem<RemoteResolveResult>(key);
        var other = new GraphItem<RemoteResolveResult>(CreateLibraryIdentity("GraphItem", "1.0.0"));
        var data = new RemoteResolveResult { Match = CreateRemoteMatch(key), Dependencies = new List<LibraryDependency>() };
        item.Data = data;
        item.IsCentralTransitive = true;
        item.Key = key;
        _ = item.Data;
        _ = item.IsCentralTransitive;
        _ = item.Key;
        _ = item.Equals(other);
        _ = item.Equals((object)other);
        _ = item.GetHashCode();
    }

    private static void ExerciseGraphItemKeyComparer()
    {
        var comparer = GraphItemKeyComparer<RemoteResolveResult>.Instance;
        var x = CreateGraphItem("Comparer", "1.0.0");
        var y = CreateGraphItem("Comparer", "1.0.0");
        _ = comparer.Equals(x, y);
        _ = comparer.GetHashCode(x);
    }

    private static void ExerciseGraphNode()
    {
        var key = CreatePackageRange("GraphNode", "[1.0.0]");
        var node = new GraphNode<RemoteResolveResult>(key);
        var other = new GraphNode<RemoteResolveResult>(key, hasInnerNodes: true, hasParentNodes: true);
        var item = CreateGraphItem("GraphNode", "1.0.0");
        node.Disposition = Disposition.Accepted;
        node.InnerNodes = new List<GraphNode<RemoteResolveResult>> { other };
        node.Item = item;
        node.Key = key;
        node.OuterNode = other;
        _ = node.Disposition;
        _ = node.InnerNodes;
        _ = node.Item;
        _ = node.Key;
        _ = node.OuterNode;
        _ = node.ParentNodes;
        _ = node.ToString();
    }

    private static void ExerciseGraphOperations()
    {
        var root = CreateGraphRoot();
        var analyzeRoot = CreateGraphRoot();
        _ = analyzeRoot.Analyze();
        root.Dump(_ => { });
        root.ForEach(_ => { });
        root.ForEach(static (_, _) => { }, 42);
        new[] { root }.ForEach(_ => { });
        _ = root.GetId();
        _ = root.GetIdAndRange();
        _ = root.GetIdAndVersionOrRange();
        _ = root.GetPath();
        _ = root.GetPathWithLastRange();
        _ = root.GetVersionOrDefault();
        _ = root.GetVersionRange();
        _ = root.IsPackage();
        _ = root.Path("ChildA");
        var dictionary = GraphOperations.RentDowngradesDictionary();
        GraphOperations.ReleaseDowngradesDictionary(dictionary);
    }

    private static void ExerciseInterfaces()
    {
        _ = typeof(IDependencyProvider);
        _ = typeof(IRemoteDependencyProvider);
    }

    private static void ExerciseLibraryRangeCacheKey()
    {
        var defaultKey = new LibraryRangeCacheKey();
        var left = new LibraryRangeCacheKey(CreatePackageRange("Cache", "[1.0.0]"), CreateFramework(), alias: "alias");
        var right = new LibraryRangeCacheKey(CreatePackageRange("Cache", "[1.0.0]"), CreateFramework(), alias: "alias");
        _ = defaultKey;
        _ = left.Alias;
        _ = left.Framework;
        _ = left.LibraryRange;
        _ = left.Equals(right);
        _ = left.Equals((object)right);
        _ = left.GetHashCode();
        _ = left.ToString();
        _ = left == right;
        _ = left != right;
    }

    private static void ExerciseLocalDependencyProvider()
    {
        var provider = new DummyDependencyProvider(CreateLibraries());
        var localProvider = new LocalDependencyProvider(provider);
        var range = CreatePackageRange("Root", "[1.0.0]");
        var framework = CreateFramework();
        var cacheContext = CreateCacheContext();
        ExecuteAsync(() => localProvider.FindLibraryAsync(range, framework, cacheContext, NullLogger.Instance, CancellationToken.None));
        ExecuteAsync(() => localProvider.GetDependenciesAsync(CreateLibraryIdentity("Root", "1.0.0"), framework, cacheContext, NullLogger.Instance, CancellationToken.None));
        ExecuteAsync(() => localProvider.GetPackageDownloaderAsync(CreatePackageIdentity("Root", "1.0.0"), cacheContext, NullLogger.Instance, CancellationToken.None));
        ExecuteAsync(() => localProvider.GetAllVersionsAsync("Root", cacheContext, NullLogger.Instance, CancellationToken.None));
        _ = localProvider.IsHttp;
        _ = localProvider.Source;
        _ = localProvider.SourceRepository;
    }

    private static void ExerciseLocalMatch()
    {
        var provider = new DummyDependencyProvider(CreateLibraries());
        var match = new LocalMatch();
        var library = provider.GetLibrary(CreatePackageRange("Root", "[1.0.0]"), CreateFramework(), alias: null);
        match.LocalLibrary = library;
        match.LocalProvider = provider;
        _ = match.LocalLibrary;
        _ = match.LocalProvider;
    }

    private static void ExerciseLockFileCacheKey()
    {
        var left = new LockFileCacheKey(CreateFramework(), runtimeIdentifier: "win-x64", targetAlias: "alias");
        var right = new LockFileCacheKey(CreateFramework(), runtimeIdentifier: "win-x64", targetAlias: "alias");
        _ = left.Name;
        _ = left.RuntimeIdentifier;
        _ = left.TargetAlias;
        _ = left.TargetFramework;
        _ = left.Equals(right);
        _ = left.Equals((object)right);
        _ = left.GetHashCode();
        _ = left.ToString();
    }

    private static void ExercisePackagingUtility()
    {
        var dependency = new PackageDependency(
            id: "Packaging",
            versionRange: VersionRange.Parse("[1.0.0, 2.0.0)"),
            include: new[] { "compile", "runtime" },
            exclude: new[] { "build" });
        _ = PackagingUtility.GetLibraryDependencyFromNuspec(dependency);
    }

    private static void ExerciseRemoteDependencyWalker()
    {
        var walker = new RemoteDependencyWalker(CreateRemoteWalkContext());
        ExecuteAsync(() => walker.WalkAsync(CreatePackageRange("Root", "[1.0.0]"), CreateFramework(), "win-x64", CreateRuntimeGraph(), recursive: true));

        var libraryRange = CreatePackageRange("Root", "[1.0.0]");
        HashSet<LibraryDependency> runtimeDependencies = null!;
        _ = RemoteDependencyWalker.EvaluateRuntimeDependencies(ref libraryRange, "win-x64", CreateRuntimeGraph(), ref runtimeDependencies);
        _ = RemoteDependencyWalker.IsGreaterThanOrEqualTo(VersionRange.Parse("2.0.0-*"), VersionRange.Parse("1.0.0"));
        RemoteDependencyWalker.MergeRuntimeDependencies(new HashSet<LibraryDependency> { CreateLibraryDependency("RuntimeDependency", "[1.0.0]") }, CreateGraphNode("MergeTarget", "1.0.0"));
    }

    private static void ExerciseRemoteMatch()
    {
        var left = CreateRemoteMatch(CreateLibraryIdentity("Remote", "1.0.0"));
        var right = CreateRemoteMatch(CreateLibraryIdentity("Remote", "1.0.0"));
        left.Library = CreateLibraryIdentity("Remote", "1.0.0");
        left.Path = @"remote\path";
        left.Provider = CreateRemoteProvider(CreateLibraries());
        _ = left.Library;
        _ = left.Path;
        _ = left.Provider;
        _ = left.Equals(right);
        _ = left.Equals((object)right);
        _ = left.GetHashCode();
    }

    private static void ExerciseRemoteResolveResult()
    {
        var result = new RemoteResolveResult();
        result.Dependencies = new List<LibraryDependency> { CreateLibraryDependency("Dependency", "[1.0.0]") };
        result.Match = CreateRemoteMatch(CreateLibraryIdentity("Resolved", "1.0.0"));
        _ = result.Dependencies;
        _ = result.Match;
    }

    private static void ExerciseRemoteWalkContext()
    {
        var context = CreateRemoteWalkContext();
        var libraryRange = CreatePackageRange("Root", "[1.0.0]");
        _ = context.CacheContext;
        _ = context.FilterDependencyProvidersForLibrary(libraryRange);
        ExecuteAsync(() => ResolverUtility.FindLibraryCachedAsync(libraryRange, CreateFramework(), runtimeIdentifier: null, targetAlias: null, context, CancellationToken.None));
        ExecuteAsync(() => context.GetUnresolvedRemoteMatchesAsync());
        context.IsMsBuildBased = true;
        _ = context.IsMsBuildBased;
        _ = context.LocalLibraryProviders;
        _ = context.LockFileLibraries;
        _ = context.Logger;
        _ = context.PackageSourceMapping;
        _ = context.ProjectLibraryProviders;
        _ = context.RemoteLibraryProviders;
    }

    private static void ExerciseResolverUtility()
    {
        var context = CreateRemoteWalkContext();
        var libraryRange = CreatePackageRange("Root", "[1.0.0]");
        var framework = CreateFramework();
        var cacheContext = CreateCacheContext();
        var providers = new[] { CreateRemoteProvider(CreateLibraries()) };
        var projectProvider = new DummyDependencyProvider(CreateLibraries());

        ExecuteAsync(() => ResolverUtility.FindLibraryByVersionAsync(libraryRange, framework, providers, cacheContext, NullLogger.Instance, CancellationToken.None));
        ExecuteAsync(() => ResolverUtility.FindLibraryCachedAsync(libraryRange, framework, runtimeIdentifier: null, targetAlias: null, context, CancellationToken.None));
        ExecuteAsync(() => ResolverUtility.FindLibraryEntryAsync(libraryRange, framework, runtimeIdentifier: null, targetAlias: null, context, CancellationToken.None));
        ExecuteAsync(() => ResolverUtility.FindPackageLibraryMatchCachedAsync(libraryRange, context, CancellationToken.None));
        ExecuteAsync(() => ResolverUtility.FindProjectMatchAsync(new LibraryRange("Root", VersionRange.Parse("[1.0.0]"), LibraryDependencyTarget.Project | LibraryDependencyTarget.ExternalProject), framework, new[] { projectProvider }, CancellationToken.None));
    }

    private static void ExerciseTracker()
    {
        var tracker = new Tracker<RemoteResolveResult>();
        var v1 = CreateGraphItem("Tracked", "1.0.0");
        var v2 = CreateGraphItem("Tracked", "2.0.0");
        tracker.Track(v1);
        tracker.Track(v2);
        _ = tracker.GetDisputes(v1);
        _ = tracker.IsAmbiguous(v1);
        _ = tracker.IsBestVersion(v1);
        _ = tracker.IsDisputed(v1);
        tracker.MarkAmbiguous(v1);
    }

    private static void ExerciseVersionConflictResult()
    {
        var result = new VersionConflictResult<RemoteResolveResult>();
        result.Selected = CreateGraphNode("Selected", "2.0.0");
        result.Conflicting = CreateGraphNode("Conflicting", "1.0.0");
        _ = result.Selected;
        _ = result.Conflicting;
    }

    private static GraphNode<RemoteResolveResult> CreateGraphRoot()
    {
        var rootLibrary = CreateLibrary("Root", "1.0.0", CreateLibraryDependency("ChildA", "[1.0.0]"), CreateLibraryDependency("ChildB", "[1.0.0]"));
        var childALibrary = CreateLibrary("ChildA", "1.0.0", CreateLibraryDependency("Grandchild", "[1.0.0]"));
        var childBLibrary = CreateLibrary("ChildB", "1.0.0");
        var grandchildLibrary = CreateLibrary("Grandchild", "1.0.0");

        var root = CreateGraphNode(rootLibrary.Identity.Name, rootLibrary.Identity.Version.ToNormalizedString(), rootLibrary.Dependencies);
        var childA = CreateGraphNode(childALibrary.Identity.Name, childALibrary.Identity.Version.ToNormalizedString(), childALibrary.Dependencies);
        var childB = CreateGraphNode(childBLibrary.Identity.Name, childBLibrary.Identity.Version.ToNormalizedString(), childBLibrary.Dependencies);
        var grandchild = CreateGraphNode(grandchildLibrary.Identity.Name, grandchildLibrary.Identity.Version.ToNormalizedString(), grandchildLibrary.Dependencies);

        childA.OuterNode = root;
        childB.OuterNode = root;
        grandchild.OuterNode = childA;

        root.InnerNodes.Add(childA);
        root.InnerNodes.Add(childB);
        childA.InnerNodes.Add(grandchild);

        return root;
    }

    private static GraphNode<RemoteResolveResult> CreateGraphNode(string name, string version, IEnumerable<LibraryDependency>? dependencies = null)
    {
        var identity = CreateLibraryIdentity(name, version);
        return new GraphNode<RemoteResolveResult>(CreatePackageRange(name, $"[{version}]"))
        {
            Item = new GraphItem<RemoteResolveResult>(identity)
            {
                Data = new RemoteResolveResult
                {
                    Match = CreateRemoteMatch(identity),
                    Dependencies = (dependencies ?? Array.Empty<LibraryDependency>()).ToList(),
                },
            },
        };
    }

    private static GraphItem<RemoteResolveResult> CreateGraphItem(string name, string version)
    {
        var identity = CreateLibraryIdentity(name, version);
        return new GraphItem<RemoteResolveResult>(identity)
        {
            Data = new RemoteResolveResult
            {
                Match = CreateRemoteMatch(identity),
                Dependencies = new List<LibraryDependency>(),
            },
        };
    }

    private static Library[] CreateLibraries()
    {
        var grandchild = CreateLibrary("Grandchild", "1.0.0");
        var childA = CreateLibrary("ChildA", "1.0.0", CreateLibraryDependency("Grandchild", "[1.0.0]"));
        var childB = CreateLibrary("ChildB", "1.0.0");
        var root = CreateLibrary(
            "Root",
            "1.0.0",
            CreateLibraryDependency("ChildA", "[1.0.0]"),
            CreateLibraryDependency("ChildB", "[1.0.0]"));

        return new[] { root, childA, childB, grandchild };
    }

    private static Library CreateLibrary(string name, string version, params LibraryDependency[] dependencies)
    {
        var identity = CreateLibraryIdentity(name, version);
        return new Library(CreatePackageRange(name, $"[{version}]"), identity, dependencies);
    }

    private static LibraryDependency CreateLibraryDependency(string name, string versionRange)
    {
        return new LibraryDependency(CreatePackageRange(name, versionRange));
    }

    private static LibraryIdentity CreateLibraryIdentity(string name, string version)
    {
        return new LibraryIdentity(name, NuGetVersion.Parse(version), LibraryType.Package);
    }

    private static LibraryRange CreatePackageRange(string name, string versionRange)
    {
        return new LibraryRange(name, VersionRange.Parse(versionRange), LibraryDependencyTarget.Package);
    }

    private static NuGetFramework CreateFramework()
    {
        return NuGetFramework.Parse("net10.0");
    }

    private static PackageIdentity CreatePackageIdentity(string id, string version)
    {
        return new PackageIdentity(id, NuGetVersion.Parse(version));
    }

    private static SourceCacheContext CreateCacheContext()
    {
        return new SourceCacheContext();
    }

    private static RuntimeGraph CreateRuntimeGraph()
    {
        return new RuntimeGraph(
            new[]
            {
                new RuntimeDescription(
                    "win-x64",
                    inheritedRuntimes: null,
                    runtimeDependencySets: new[]
                    {
                        new RuntimeDependencySet(
                            "Root",
                            new[]
                            {
                                new RuntimePackageDependency("Root", VersionRange.Parse("[2.0.0]")),
                                new RuntimePackageDependency("RuntimeDependency", VersionRange.Parse("[1.0.0]")),
                            })
                    })
            });
    }

    private static RemoteWalkContext CreateRemoteWalkContext()
    {
        var cacheContext = CreateCacheContext();
        var packageSourceMapping = new PackageSourceMapping(new Dictionary<string, IReadOnlyList<string>>
        {
            ["mapped"] = new[] { "Root", "ChildA", "ChildB", "Grandchild", "RuntimeDependency" },
        });
        var context = new RemoteWalkContext(cacheContext, packageSourceMapping, NullLogger.Instance)
        {
            IsMsBuildBased = true,
        };

        var libraries = CreateLibraries();
        var remoteProvider = CreateRemoteProvider(libraries);
        var localProvider = CreateRemoteProvider(libraries, sourceName: "local");
        var projectProvider = new DummyDependencyProvider(libraries);

        context.RemoteLibraryProviders.Add(remoteProvider);
        context.LocalLibraryProviders.Add(localProvider);
        context.ProjectLibraryProviders.Add(projectProvider);
        context.LockFileLibraries[new LockFileCacheKey(CreateFramework(), runtimeIdentifier: null, targetAlias: null)] = new List<LibraryIdentity>
        {
            CreateLibraryIdentity("Root", "1.0.0"),
        };

        return context;
    }

    private static RemoteMatch CreateRemoteMatch(LibraryIdentity identity)
    {
        return new RemoteMatch
        {
            Library = identity,
            Path = $"{identity.Name}.nupkg",
            Provider = CreateRemoteProvider(CreateLibraries()),
        };
    }

    private static DummyRemoteDependencyProvider CreateRemoteProvider(IEnumerable<Library> libraries, bool isHttp = false, string sourceName = "mapped")
    {
        return new DummyRemoteDependencyProvider(libraries, isHttp, sourceName);
    }

    private static void ExecuteAsync(Func<Task> action)
    {
        try
        {
            action().GetAwaiter().GetResult();
        }
        catch
        {
        }
    }

    private sealed class DummyDependencyProvider : IDependencyProvider
    {
        private readonly Dictionary<string, Library> _libraries;

        public DummyDependencyProvider(IEnumerable<Library> libraries)
        {
            _libraries = libraries.ToDictionary(static library => library.Identity.Name, StringComparer.OrdinalIgnoreCase);
        }

        public Library? GetLibrary(LibraryRange libraryRange, NuGetFramework targetFramework)
        {
            return GetLibrary(libraryRange, targetFramework, alias: null);
        }

        public Library? GetLibrary(LibraryRange libraryRange, NuGetFramework targetFramework, string? alias)
        {
            _libraries.TryGetValue(libraryRange.Name, out var library);
            return library;
        }

        public bool SupportsType(LibraryDependencyTarget libraryTypeFlag)
        {
            return (libraryTypeFlag & (LibraryDependencyTarget.Project | LibraryDependencyTarget.ExternalProject | LibraryDependencyTarget.Package)) != 0;
        }
    }

    private sealed class DummyRemoteDependencyProvider : IRemoteDependencyProvider
    {
        private readonly Dictionary<string, Library> _libraries;

        public DummyRemoteDependencyProvider(IEnumerable<Library> libraries, bool isHttp, string sourceName)
        {
            _libraries = libraries.ToDictionary(static library => library.Identity.Name, StringComparer.OrdinalIgnoreCase);
            IsHttp = isHttp;
            Source = new PackageSource($"https://example.test/{sourceName}", sourceName);
            SourceRepository = new SourceRepository(Source, Array.Empty<Lazy<INuGetResourceProvider>>());
        }

        public bool IsHttp { get; }

        public PackageSource Source { get; }

        public SourceRepository SourceRepository { get; }

        public Task<LibraryIdentity> FindLibraryAsync(LibraryRange libraryRange, NuGetFramework targetFramework, SourceCacheContext cacheContext, ILogger logger, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _libraries.TryGetValue(libraryRange.Name, out var library);
            return Task.FromResult(library?.Identity)!;
        }

        public Task<IEnumerable<NuGetVersion>> GetAllVersionsAsync(string id, SourceCacheContext cacheContext, ILogger logger, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            IEnumerable<NuGetVersion> versions = _libraries.TryGetValue(id, out var library)
                ? new[] { library.Identity.Version }
                : Array.Empty<NuGetVersion>();
            return Task.FromResult(versions);
        }

        public Task<LibraryDependencyInfo> GetDependenciesAsync(LibraryIdentity libraryIdentity, NuGetFramework targetFramework, SourceCacheContext cacheContext, ILogger logger, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_libraries.TryGetValue(libraryIdentity.Name, out var library))
            {
                return Task.FromResult(LibraryDependencyInfo.Create(library.Identity, targetFramework, library.Dependencies));
            }

            return Task.FromResult(LibraryDependencyInfo.CreateUnresolved(libraryIdentity, targetFramework));
        }

        public Task<IPackageDownloader> GetPackageDownloaderAsync(PackageIdentity packageIdentity, SourceCacheContext cacheContext, ILogger logger, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IPackageDownloader>(null!);
        }
    }
}
