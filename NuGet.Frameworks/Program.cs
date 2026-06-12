#pragma warning disable
using NuGet.Frameworks;
using System.Runtime.Serialization;

AotExerciser.Exercise();

internal static class AotExerciser
{
    public static void Exercise()
    {
        ExerciseInterfaces();
        ExerciseFrameworkConstants();
        ExerciseNuGetFramework();
        ExerciseAssetTargetFallbackFramework();
        ExerciseCompatibilityListProvider();
        ExerciseCompatibilityMappingComparer();
        ExerciseCompatibilityProvider();
        ExerciseCompatibilityTable();
        ExerciseDefaultCompatibilityProvider();
        ExerciseDefaultFrameworkMappings();
        ExerciseDefaultFrameworkNameProvider();
        ExerciseDefaultPortableFrameworkMappings();
        ExerciseDualCompatibilityFramework();
        ExerciseFallbackFramework();
        ExerciseFrameworkException();
        ExerciseFrameworkExpander();
        ExerciseFrameworkNameHelpers();
        ExerciseFrameworkNameProvider();
        ExerciseFrameworkPrecedenceSorter();
        ExerciseFrameworkRange();
        ExerciseFrameworkRangeComparer();
        ExerciseFrameworkReducer();
        ExerciseFrameworkRuntimePair();
        ExerciseFrameworkSpecificMapping();
        ExerciseNuGetFrameworkExtensions();
        ExerciseNuGetFrameworkFullComparer();
        ExerciseNuGetFrameworkNameComparer();
        ExerciseNuGetFrameworkSorter();
        ExerciseNuGetFrameworkUtility();
        ExerciseOneWayCompatibilityMappingEntry();
    }

    private static void ExerciseInterfaces()
    {
        _ = typeof(IFrameworkCompatibilityListProvider);
        _ = typeof(IFrameworkCompatibilityProvider);
        _ = typeof(IFrameworkMappings);
        _ = typeof(IFrameworkNameProvider);
        _ = typeof(IFrameworkSpecific);
        _ = typeof(IPortableFrameworkMappings);
    }

    private static void ExerciseFrameworkConstants()
    {
        _ = FrameworkConstants.DotNetAll;
        _ = FrameworkConstants.EmptyVersion;
        _ = FrameworkConstants.MaxVersion;
        _ = FrameworkConstants.Version5;
        _ = FrameworkConstants.Version6;
        _ = FrameworkConstants.Version7;
        _ = FrameworkConstants.Version8;
        _ = FrameworkConstants.Version9;
        _ = FrameworkConstants.Version10;
        _ = FrameworkConstants.Version11;

        string[] specialIdentifiers =
        {
            FrameworkConstants.SpecialIdentifiers.Agnostic,
            FrameworkConstants.SpecialIdentifiers.Any,
            FrameworkConstants.SpecialIdentifiers.Unsupported,
        };
        _ = specialIdentifiers;

        string[] platformIdentifiers =
        {
            FrameworkConstants.PlatformIdentifiers.Windows,
            FrameworkConstants.PlatformIdentifiers.WindowsPhone,
        };
        _ = platformIdentifiers;

        string[] frameworkIdentifiers =
        {
            FrameworkConstants.FrameworkIdentifiers.AspNet,
            FrameworkConstants.FrameworkIdentifiers.AspNetCore,
            FrameworkConstants.FrameworkIdentifiers.Dnx,
            FrameworkConstants.FrameworkIdentifiers.DnxCore,
            FrameworkConstants.FrameworkIdentifiers.DotNet,
            FrameworkConstants.FrameworkIdentifiers.MonoAndroid,
            FrameworkConstants.FrameworkIdentifiers.MonoMac,
            FrameworkConstants.FrameworkIdentifiers.MonoTouch,
            FrameworkConstants.FrameworkIdentifiers.NanoFramework,
            FrameworkConstants.FrameworkIdentifiers.Native,
            FrameworkConstants.FrameworkIdentifiers.Net,
            FrameworkConstants.FrameworkIdentifiers.NetCore,
            FrameworkConstants.FrameworkIdentifiers.NetCoreApp,
            FrameworkConstants.FrameworkIdentifiers.NetMicro,
            FrameworkConstants.FrameworkIdentifiers.NetPlatform,
            FrameworkConstants.FrameworkIdentifiers.NetStandard,
            FrameworkConstants.FrameworkIdentifiers.NetStandardApp,
            FrameworkConstants.FrameworkIdentifiers.Portable,
            FrameworkConstants.FrameworkIdentifiers.Silverlight,
            FrameworkConstants.FrameworkIdentifiers.Tizen,
            FrameworkConstants.FrameworkIdentifiers.UAP,
            FrameworkConstants.FrameworkIdentifiers.WinRT,
            FrameworkConstants.FrameworkIdentifiers.Windows,
            FrameworkConstants.FrameworkIdentifiers.WindowsPhone,
            FrameworkConstants.FrameworkIdentifiers.WindowsPhoneApp,
            FrameworkConstants.FrameworkIdentifiers.XamarinIOs,
            FrameworkConstants.FrameworkIdentifiers.XamarinMac,
            FrameworkConstants.FrameworkIdentifiers.XamarinPlayStation3,
            FrameworkConstants.FrameworkIdentifiers.XamarinPlayStation4,
            FrameworkConstants.FrameworkIdentifiers.XamarinPlayStationVita,
            FrameworkConstants.FrameworkIdentifiers.XamarinTVOS,
            FrameworkConstants.FrameworkIdentifiers.XamarinWatchOS,
            FrameworkConstants.FrameworkIdentifiers.XamarinXbox360,
            FrameworkConstants.FrameworkIdentifiers.XamarinXboxOne,
        };
        _ = frameworkIdentifiers;

        NuGetFramework[] commonFrameworks =
        {
            FrameworkConstants.CommonFrameworks.AspNet,
            FrameworkConstants.CommonFrameworks.AspNet50,
            FrameworkConstants.CommonFrameworks.AspNetCore,
            FrameworkConstants.CommonFrameworks.AspNetCore50,
            FrameworkConstants.CommonFrameworks.Dnx,
            FrameworkConstants.CommonFrameworks.Dnx45,
            FrameworkConstants.CommonFrameworks.Dnx451,
            FrameworkConstants.CommonFrameworks.Dnx452,
            FrameworkConstants.CommonFrameworks.DnxCore,
            FrameworkConstants.CommonFrameworks.DnxCore50,
            FrameworkConstants.CommonFrameworks.DotNet,
            FrameworkConstants.CommonFrameworks.DotNet50,
            FrameworkConstants.CommonFrameworks.DotNet51,
            FrameworkConstants.CommonFrameworks.DotNet52,
            FrameworkConstants.CommonFrameworks.DotNet53,
            FrameworkConstants.CommonFrameworks.DotNet54,
            FrameworkConstants.CommonFrameworks.DotNet55,
            FrameworkConstants.CommonFrameworks.DotNet56,
            FrameworkConstants.CommonFrameworks.Native,
            FrameworkConstants.CommonFrameworks.Net10_0,
            FrameworkConstants.CommonFrameworks.Net11,
            FrameworkConstants.CommonFrameworks.Net11_0,
            FrameworkConstants.CommonFrameworks.Net2,
            FrameworkConstants.CommonFrameworks.Net35,
            FrameworkConstants.CommonFrameworks.Net4,
            FrameworkConstants.CommonFrameworks.Net403,
            FrameworkConstants.CommonFrameworks.Net45,
            FrameworkConstants.CommonFrameworks.Net451,
            FrameworkConstants.CommonFrameworks.Net452,
            FrameworkConstants.CommonFrameworks.Net46,
            FrameworkConstants.CommonFrameworks.Net461,
            FrameworkConstants.CommonFrameworks.Net462,
            FrameworkConstants.CommonFrameworks.Net463,
            FrameworkConstants.CommonFrameworks.Net47,
            FrameworkConstants.CommonFrameworks.Net471,
            FrameworkConstants.CommonFrameworks.Net472,
            FrameworkConstants.CommonFrameworks.Net48,
            FrameworkConstants.CommonFrameworks.Net481,
            FrameworkConstants.CommonFrameworks.Net50,
            FrameworkConstants.CommonFrameworks.Net60,
            FrameworkConstants.CommonFrameworks.Net70,
            FrameworkConstants.CommonFrameworks.Net80,
            FrameworkConstants.CommonFrameworks.Net90,
            FrameworkConstants.CommonFrameworks.NetCore45,
            FrameworkConstants.CommonFrameworks.NetCore451,
            FrameworkConstants.CommonFrameworks.NetCore50,
            FrameworkConstants.CommonFrameworks.NetCoreApp10,
            FrameworkConstants.CommonFrameworks.NetCoreApp11,
            FrameworkConstants.CommonFrameworks.NetCoreApp20,
            FrameworkConstants.CommonFrameworks.NetCoreApp21,
            FrameworkConstants.CommonFrameworks.NetCoreApp22,
            FrameworkConstants.CommonFrameworks.NetCoreApp30,
            FrameworkConstants.CommonFrameworks.NetCoreApp31,
            FrameworkConstants.CommonFrameworks.NetStandard,
            FrameworkConstants.CommonFrameworks.NetStandard10,
            FrameworkConstants.CommonFrameworks.NetStandard11,
            FrameworkConstants.CommonFrameworks.NetStandard12,
            FrameworkConstants.CommonFrameworks.NetStandard13,
            FrameworkConstants.CommonFrameworks.NetStandard14,
            FrameworkConstants.CommonFrameworks.NetStandard15,
            FrameworkConstants.CommonFrameworks.NetStandard16,
            FrameworkConstants.CommonFrameworks.NetStandard17,
            FrameworkConstants.CommonFrameworks.NetStandard20,
            FrameworkConstants.CommonFrameworks.NetStandard21,
            FrameworkConstants.CommonFrameworks.NetStandardApp15,
            FrameworkConstants.CommonFrameworks.SL4,
            FrameworkConstants.CommonFrameworks.SL5,
            FrameworkConstants.CommonFrameworks.Tizen3,
            FrameworkConstants.CommonFrameworks.Tizen4,
            FrameworkConstants.CommonFrameworks.Tizen6,
            FrameworkConstants.CommonFrameworks.UAP10,
            FrameworkConstants.CommonFrameworks.WP7,
            FrameworkConstants.CommonFrameworks.WP75,
            FrameworkConstants.CommonFrameworks.WP8,
            FrameworkConstants.CommonFrameworks.WP81,
            FrameworkConstants.CommonFrameworks.WPA81,
            FrameworkConstants.CommonFrameworks.Win10,
            FrameworkConstants.CommonFrameworks.Win8,
            FrameworkConstants.CommonFrameworks.Win81,
        };
        _ = commonFrameworks;
    }

    private static void ExerciseNuGetFramework()
    {
        var framework = new NuGetFramework(FrameworkConstants.FrameworkIdentifiers.NetCoreApp, new Version(8, 0));
        var copy = new NuGetFramework(framework);
        var stringConstructorFramework = new NuGetFramework(FrameworkConstants.FrameworkIdentifiers.NetStandard);
        var versionConstructorFramework = new NuGetFramework(FrameworkConstants.FrameworkIdentifiers.Net, new Version(4, 5));
        var profileFramework = new NuGetFramework(FrameworkConstants.FrameworkIdentifiers.Net, new Version(4, 5), "Client");
        var platformFramework = new NuGetFramework(FrameworkConstants.FrameworkIdentifiers.NetCoreApp, new Version(8, 0), FrameworkConstants.PlatformIdentifiers.Windows, new Version(10, 0));
        var portableFramework = NuGetFramework.Parse("portable-net45+win8");

        _ = framework.AllFrameworkVersions;
        _ = framework.DotNetFrameworkName;
        _ = platformFramework.DotNetPlatformName;
        _ = framework.Equals(copy);
        _ = framework.Framework;
        _ = framework.GetDotNetFrameworkName(CreateNameProvider());
        _ = framework.GetShortFolderName();
        _ = framework.GetShortFolderName(CreateNameProvider());
        _ = platformFramework.HasPlatform;
        _ = profileFramework.HasProfile;
        _ = NuGetFramework.AgnosticFramework.IsAgnostic;
        _ = NuGetFramework.AnyFramework.IsAny;
        _ = portableFramework.IsPCL;
        _ = framework.IsPackageBased;
        _ = framework.IsSpecificFramework;
        _ = NuGetFramework.UnsupportedFramework.IsUnsupported;
        _ = platformFramework.Platform;
        _ = platformFramework.PlatformVersion;
        _ = profileFramework.Profile;
        _ = framework.Version;

        _ = NuGetFramework.Parse("net8.0");
        _ = NuGetFramework.Parse("net8.0", CreateNameProvider());
        _ = NuGetFramework.ParseComponents(".NETCoreApp,Version=v8.0", "Windows,Version=10.0");
        _ = NuGetFramework.ParseFolder("net8.0");
        _ = NuGetFramework.ParseFolder("net8.0", CreateNameProvider());
        _ = NuGetFramework.ParseFrameworkName(".NETCoreApp,Version=v8.0", CreateNameProvider());
        _ = framework == copy;
        _ = framework != stringConstructorFramework;

        _ = NuGetFramework.AgnosticFramework;
        _ = NuGetFramework.AnyFramework;
        _ = NuGetFramework.Comparer;
        _ = NuGetFramework.FrameworkNameComparer;
        _ = NuGetFramework.UnsupportedFramework;
        _ = NuGetFramework.Comparer.Equals(framework, copy);
        _ = NuGetFramework.Comparer.GetHashCode(framework);
        _ = NuGetFramework.FrameworkNameComparer.Equals(framework, copy);
        _ = NuGetFramework.FrameworkNameComparer.GetHashCode(framework);

        _ = framework.Equals((object?)copy);
        _ = framework.GetHashCode();
        _ = framework.ToString();

        _ = stringConstructorFramework;
        _ = versionConstructorFramework;
    }

    private static void ExerciseAssetTargetFallbackFramework()
    {
        IReadOnlyList<NuGetFramework> fallbacks = CreateFallbackFrameworks();
        var framework = new AssetTargetFallbackFramework(FrameworkConstants.CommonFrameworks.Net80, fallbacks);
        var other = new AssetTargetFallbackFramework(FrameworkConstants.CommonFrameworks.Net80, fallbacks);

        _ = framework.AsFallbackFramework();
        _ = framework.Equals(other);
        _ = framework.Fallback;
        _ = framework.RootFramework;
        _ = framework.Equals((object?)other);
        _ = framework.GetHashCode();
    }

    private static void ExerciseCompatibilityListProvider()
    {
        _ = CompatibilityListProvider.Default;
        _ = CompatibilityListProvider.Default.GetFrameworksSupporting(FrameworkConstants.CommonFrameworks.Net80).ToArray();

        var provider = new CompatibilityListProvider(CreateNameProvider(), new CompatibilityProvider(CreateNameProvider()));
        _ = provider.GetFrameworksSupporting(FrameworkConstants.CommonFrameworks.Net80).ToArray();
    }

    private static void ExerciseCompatibilityMappingComparer()
    {
        var entry = CreateCompatibilityMappingEntry();
        var other = CreateCompatibilityMappingEntry();
        var comparer = CompatibilityMappingComparer.Instance;

        _ = comparer;
        _ = comparer.Equals(entry, other);
        _ = comparer.GetHashCode(entry);
    }

    private static void ExerciseCompatibilityProvider()
    {
        var provider = new CompatibilityProvider(CreateNameProvider());
        _ = provider.IsCompatible(FrameworkConstants.CommonFrameworks.Net80, FrameworkConstants.CommonFrameworks.NetStandard20);
    }

    private static void ExerciseCompatibilityTable()
    {
        NuGetFramework[] frameworks = CreateCandidateFrameworks();
        var table = new CompatibilityTable(frameworks);
        var customTable = new CompatibilityTable(frameworks, CreateNameProvider(), new CompatibilityProvider(CreateNameProvider()));

        _ = table.GetNearest(FrameworkConstants.CommonFrameworks.Net80).ToArray();
        _ = table.HasFramework(FrameworkConstants.CommonFrameworks.NetStandard20);
        _ = table.TryGetCompatible(FrameworkConstants.CommonFrameworks.Net80, out IEnumerable<NuGetFramework>? compatibleFrameworks);
        _ = compatibleFrameworks?.ToArray();

        _ = customTable.GetNearest(FrameworkConstants.CommonFrameworks.Net80).ToArray();
    }

    private static void ExerciseDefaultCompatibilityProvider()
    {
        _ = DefaultCompatibilityProvider.Instance;

        var provider = new DefaultCompatibilityProvider();
        _ = provider.IsCompatible(FrameworkConstants.CommonFrameworks.Net80, FrameworkConstants.CommonFrameworks.NetStandard20);
    }

    private static void ExerciseDefaultFrameworkMappings()
    {
        _ = DefaultFrameworkMappings.Instance;

        var mappings = new DefaultFrameworkMappings();
        _ = mappings.CompatibilityMappings.ToArray();
        _ = mappings.EquivalentFrameworkPrecedence.ToArray();
        _ = mappings.EquivalentFrameworks.ToArray();
        _ = mappings.EquivalentProfiles.ToArray();
        _ = mappings.FullNameReplacements.ToArray();
        _ = mappings.IdentifierShortNames.ToArray();
        _ = mappings.IdentifierSynonyms.ToArray();
        _ = mappings.NonPackageBasedFrameworkPrecedence.ToArray();
        _ = mappings.PackageBasedFrameworkPrecedence.ToArray();
        _ = mappings.ProfileShortNames.ToArray();
        _ = mappings.ShortNameReplacements.ToArray();
        _ = mappings.SubSetFrameworks.ToArray();
    }

    private static void ExerciseDefaultFrameworkNameProvider()
    {
        _ = DefaultFrameworkNameProvider.Instance;
        _ = new DefaultFrameworkNameProvider();
    }

    private static void ExerciseDefaultPortableFrameworkMappings()
    {
        _ = DefaultPortableFrameworkMappings.Instance;

        var mappings = new DefaultPortableFrameworkMappings();
        _ = mappings.CompatibilityMappings.ToArray();
        _ = mappings.ProfileFrameworks.ToArray();
        _ = mappings.ProfileOptionalFrameworks.ToArray();
    }

    private static void ExerciseDualCompatibilityFramework()
    {
        var framework = new DualCompatibilityFramework(FrameworkConstants.CommonFrameworks.Net80, FrameworkConstants.CommonFrameworks.Native);
        var other = new DualCompatibilityFramework(FrameworkConstants.CommonFrameworks.Net80, FrameworkConstants.CommonFrameworks.Native);

        _ = framework.AsFallbackFramework();
        _ = framework.Equals(other);
        _ = framework.RootFramework;
        _ = framework.SecondaryFramework;
        _ = framework.Equals((object?)other);
        _ = framework.GetHashCode();
    }

    private static void ExerciseFallbackFramework()
    {
        IReadOnlyList<NuGetFramework> fallbacks = CreateFallbackFrameworks();
        var framework = new FallbackFramework(FrameworkConstants.CommonFrameworks.Net80, fallbacks);
        var other = new FallbackFramework(FrameworkConstants.CommonFrameworks.Net80, fallbacks);

        _ = framework.Equals(other);
        _ = framework.Fallback;
        _ = framework.Equals((object?)other);
        _ = framework.GetHashCode();
    }

    private static void ExerciseFrameworkException()
    {
        var exception = new FrameworkException("aot");
        var info = new SerializationInfo(typeof(FrameworkException), new FormatterConverter());
        exception.GetObjectData(info, new StreamingContext(StreamingContextStates.All));
        _ = new SerializableFrameworkException(info, new StreamingContext(StreamingContextStates.All));
    }

    private static void ExerciseFrameworkExpander()
    {
        var defaultExpander = new FrameworkExpander();
        var customExpander = new FrameworkExpander(CreateNameProvider());

        _ = defaultExpander.Expand(FrameworkConstants.CommonFrameworks.Net80).ToArray();
        _ = customExpander.Expand(FrameworkConstants.CommonFrameworks.Net80).ToArray();
    }

    private static void ExerciseFrameworkNameHelpers()
    {
        _ = FrameworkNameHelpers.GetFolderName("net", "45", "client");
        _ = FrameworkNameHelpers.GetPortableProfileNumberString(111);
        _ = FrameworkNameHelpers.GetVersion("4.5");
        _ = FrameworkNameHelpers.GetVersionString(new Version(4, 5));
    }

    private static void ExerciseFrameworkNameProvider()
    {
        var defaultMappings = new DefaultFrameworkMappings();
        var defaultPortableMappings = new DefaultPortableFrameworkMappings();
        IFrameworkMappings[] mappings = { defaultMappings };
        IPortableFrameworkMappings[] portableMappings = { defaultPortableMappings };
        var provider = new FrameworkNameProvider(mappings, portableMappings);
        var precedence = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        provider.AddFrameworkPrecedenceMappings(precedence, new[]
        {
            FrameworkConstants.FrameworkIdentifiers.Net,
            FrameworkConstants.FrameworkIdentifiers.NetCoreApp,
        });

        _ = provider.CompareEquivalentFrameworks(FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Net48);
        _ = provider.CompareFrameworks(FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Net48);
        _ = provider.GetCompatibleCandidates().ToArray();
        _ = provider.GetFullNameReplacement(FrameworkConstants.CommonFrameworks.Net45);
        _ = provider.GetNetStandardVersions().ToArray();
        _ = provider.GetShortNameReplacement(FrameworkConstants.CommonFrameworks.Net45);
        _ = provider.GetVersionString(FrameworkConstants.FrameworkIdentifiers.Net, new Version(4, 5));

        _ = provider.TryGetCompatibilityMappings(FrameworkConstants.CommonFrameworks.Net45, out IEnumerable<FrameworkRange>? compatibilityMappings);
        _ = compatibilityMappings?.ToArray();
        _ = provider.TryGetEquivalentFrameworks(CreateNetFrameworkRange(), out IEnumerable<NuGetFramework>? equivalentFrameworksByRange);
        _ = equivalentFrameworksByRange?.ToArray();
        _ = provider.TryGetEquivalentFrameworks(FrameworkConstants.CommonFrameworks.Net45, out IEnumerable<NuGetFramework>? equivalentFrameworks);
        _ = equivalentFrameworks?.ToArray();
        _ = provider.TryGetIdentifier("net", out string? identifier);
        _ = identifier;
        _ = provider.TryGetPlatformVersion("10.0", out Version? platformVersion);
        _ = platformVersion;
        _ = provider.TryGetPortableCompatibilityMappings(111, out IEnumerable<FrameworkRange>? portableCompatibilityMappings);
        _ = portableCompatibilityMappings?.ToArray();
        _ = provider.TryGetPortableFrameworks(111, true, out IEnumerable<NuGetFramework>? portableFrameworksWithOptional);
        _ = portableFrameworksWithOptional?.ToArray();
        _ = provider.TryGetPortableFrameworks(111, out IEnumerable<NuGetFramework>? portableFrameworksByNumber);
        _ = portableFrameworksByNumber?.ToArray();
        _ = provider.TryGetPortableFrameworks("Profile111", true, out IEnumerable<NuGetFramework>? portableFrameworksByProfile);
        _ = portableFrameworksByProfile?.ToArray();
        _ = provider.TryGetPortableFrameworks("net45+win8", out IEnumerable<NuGetFramework>? portableFrameworksByShortNames);
        _ = portableFrameworksByShortNames?.ToArray();
        _ = provider.TryGetPortableProfile(new[] { FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Win8 }, out int portableProfileNumber);
        _ = portableProfileNumber;
        _ = provider.TryGetPortableProfileNumber("Profile111", out int parsedPortableProfileNumber);
        _ = parsedPortableProfileNumber;
        _ = provider.TryGetProfile(FrameworkConstants.FrameworkIdentifiers.Net, "Client", out string? profile);
        _ = profile;
        _ = provider.TryGetShortIdentifier(FrameworkConstants.FrameworkIdentifiers.Net, out string? identifierShortName);
        _ = identifierShortName;
        _ = provider.TryGetShortProfile(FrameworkConstants.FrameworkIdentifiers.Net, "Client", out string? profileShortName);
        _ = profileShortName;
        _ = provider.TryGetSubSetFrameworks(FrameworkConstants.FrameworkIdentifiers.Net, out IEnumerable<string>? subSetFrameworks);
        _ = subSetFrameworks?.ToArray();
        _ = provider.TryGetVersion("4.5", out Version? version);
        _ = version;
    }

    private static void ExerciseFrameworkPrecedenceSorter()
    {
        var sorter = new FrameworkPrecedenceSorter(CreateNameProvider(), allEquivalent: true);
        _ = sorter.Compare(FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Net48);
    }

    private static void ExerciseFrameworkRange()
    {
        var range = CreateNetFrameworkRange();
        var other = CreateNetFrameworkRange();
        var rangeWithBounds = new FrameworkRange(FrameworkConstants.CommonFrameworks.NetStandard10, FrameworkConstants.CommonFrameworks.NetStandard21, includeMin: false, includeMax: true);

        _ = range.Equals(other);
        _ = range.FrameworkIdentifier;
        _ = rangeWithBounds.IncludeMax;
        _ = rangeWithBounds.IncludeMin;
        _ = range.Max;
        _ = range.Min;
        _ = range.Satisfies(FrameworkConstants.CommonFrameworks.Net46);
        _ = range.Equals((object?)other);
        _ = range.GetHashCode();
        _ = range.ToString();
    }

    private static void ExerciseFrameworkRangeComparer()
    {
        var comparer = FrameworkRangeComparer.Instance;
        var range = CreateNetFrameworkRange();
        var other = CreateNetFrameworkRange();

        _ = comparer;
        _ = comparer.Equals(range, other);
        _ = comparer.GetHashCode(range);
    }

    private static void ExerciseFrameworkReducer()
    {
        NuGetFramework[] frameworks = CreateCandidateFrameworks();
        var defaultReducer = new FrameworkReducer();
        var customReducer = new FrameworkReducer(CreateNameProvider(), new CompatibilityProvider(CreateNameProvider()));

        _ = defaultReducer.GetNearest(FrameworkConstants.CommonFrameworks.Net80, frameworks);
        _ = defaultReducer.ReduceDownwards(frameworks).ToArray();
        _ = defaultReducer.ReduceEquivalent(frameworks).ToArray();
        _ = defaultReducer.ReduceUpwards(frameworks).ToArray();

        _ = customReducer.GetNearest(FrameworkConstants.CommonFrameworks.Net80, frameworks);
    }

    private static void ExerciseFrameworkRuntimePair()
    {
        var pair = new FrameworkRuntimePair(FrameworkConstants.CommonFrameworks.Net80, "win-x64");
        var other = new FrameworkRuntimePair(FrameworkConstants.CommonFrameworks.Net80, "linux-x64");

        _ = pair.CompareTo(other);
        _ = pair.Equals(other);
        _ = pair.Framework;
        _ = pair.Name;
        _ = pair.RuntimeIdentifier;
        _ = pair.Equals((object?)other);
        _ = pair.GetHashCode();
        _ = pair.ToString();
        _ = FrameworkRuntimePair.GetTargetGraphName(FrameworkConstants.CommonFrameworks.Net80, "win-x64");
    }

    private static void ExerciseFrameworkSpecificMapping()
    {
        var mapping = new FrameworkSpecificMapping(FrameworkConstants.FrameworkIdentifiers.Net, "Client", "client");
        var other = new FrameworkSpecificMapping(FrameworkConstants.FrameworkIdentifiers.Net, new KeyValuePair<string, string>("Client", "client"));

        _ = mapping.FrameworkIdentifier;
        _ = mapping.Mapping;
        _ = other;
    }

    private static void ExerciseNuGetFrameworkExtensions()
    {
        FrameworkSpecificItem[] items = CreateFrameworkSpecificItems();

        _ = NuGetFrameworkExtensions.GetNearest(items, FrameworkConstants.CommonFrameworks.Net80);
        _ = NuGetFrameworkExtensions.IsDesktop(FrameworkConstants.CommonFrameworks.Net48);
    }

    private static void ExerciseNuGetFrameworkFullComparer()
    {
        var comparer = NuGetFrameworkFullComparer.Instance;
        _ = comparer;
        _ = comparer.Equals(FrameworkConstants.CommonFrameworks.Net80, FrameworkConstants.CommonFrameworks.Net80);
        _ = comparer.GetHashCode(FrameworkConstants.CommonFrameworks.Net80);
    }

    private static void ExerciseNuGetFrameworkNameComparer()
    {
        var comparer = NuGetFrameworkNameComparer.Instance;
        _ = comparer;
        _ = comparer.Equals(FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Net48);
        _ = comparer.GetHashCode(FrameworkConstants.CommonFrameworks.Net45);
    }

    private static void ExerciseNuGetFrameworkSorter()
    {
        var sorter = NuGetFrameworkSorter.Instance;
        _ = sorter;
        _ = sorter.Compare(FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Net48);
    }

    private static void ExerciseNuGetFrameworkUtility()
    {
        FrameworkSpecificItem[] frameworkSpecificItems = CreateFrameworkSpecificItems();
        FrameworkSpecificItem[] selectorItems = CreateFrameworkSpecificItems();

        _ = NuGetFrameworkUtility.GetNearest(selectorItems, FrameworkConstants.CommonFrameworks.Net80, item => item.TargetFramework);
        _ = NuGetFrameworkUtility.GetNearest(selectorItems, FrameworkConstants.CommonFrameworks.Net80, CreateNameProvider(), new CompatibilityProvider(CreateNameProvider()), item => item.TargetFramework);
        _ = NuGetFrameworkUtility.GetNearest(frameworkSpecificItems, FrameworkConstants.CommonFrameworks.Net80);
        _ = NuGetFrameworkUtility.GetNearest(frameworkSpecificItems, FrameworkConstants.CommonFrameworks.Net80, CreateNameProvider(), new CompatibilityProvider(CreateNameProvider()));
        _ = NuGetFrameworkUtility.IsCompatibleWithFallbackCheck(new FallbackFramework(FrameworkConstants.CommonFrameworks.Net80, CreateFallbackFrameworks()), FrameworkConstants.CommonFrameworks.NetStandard20);
        _ = NuGetFrameworkUtility.IsNetCore50AndUp(FrameworkConstants.CommonFrameworks.NetCore50);
    }

    private static void ExerciseOneWayCompatibilityMappingEntry()
    {
        var entry = CreateCompatibilityMappingEntry();
        var other = CreateCompatibilityMappingEntry();

        _ = entry.Equals(other);
        _ = entry.SupportedFrameworkRange;
        _ = entry.TargetFrameworkRange;
        _ = OneWayCompatibilityMappingEntry.Comparer;
        _ = entry.ToString();
    }

    private static IFrameworkNameProvider CreateNameProvider()
    {
        IFrameworkMappings[] mappings = { new DefaultFrameworkMappings() };
        IPortableFrameworkMappings[] portableMappings = { new DefaultPortableFrameworkMappings() };
        return new FrameworkNameProvider(mappings, portableMappings);
    }

    private static NuGetFramework[] CreateCandidateFrameworks()
    {
        return new[]
        {
            FrameworkConstants.CommonFrameworks.Net45,
            FrameworkConstants.CommonFrameworks.Net48,
            FrameworkConstants.CommonFrameworks.Net80,
            FrameworkConstants.CommonFrameworks.NetStandard20,
            FrameworkConstants.CommonFrameworks.Win8,
        };
    }

    private static IReadOnlyList<NuGetFramework> CreateFallbackFrameworks()
    {
        return new[]
        {
            FrameworkConstants.CommonFrameworks.NetStandard20,
            FrameworkConstants.CommonFrameworks.Net462,
        };
    }

    private static FrameworkRange CreateNetFrameworkRange()
    {
        return new FrameworkRange(FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Net48);
    }

    private static OneWayCompatibilityMappingEntry CreateCompatibilityMappingEntry()
    {
        var targetFramework = new FrameworkRange(FrameworkConstants.CommonFrameworks.Net45, FrameworkConstants.CommonFrameworks.Net48);
        var supportedFramework = new FrameworkRange(FrameworkConstants.CommonFrameworks.NetStandard10, FrameworkConstants.CommonFrameworks.NetStandard21);
        return new OneWayCompatibilityMappingEntry(targetFramework, supportedFramework);
    }

    private static FrameworkSpecificItem[] CreateFrameworkSpecificItems()
    {
        return new[]
        {
            new FrameworkSpecificItem(FrameworkConstants.CommonFrameworks.Net45),
            new FrameworkSpecificItem(FrameworkConstants.CommonFrameworks.NetStandard20),
            new FrameworkSpecificItem(FrameworkConstants.CommonFrameworks.Net80),
        };
    }

    private sealed class FrameworkSpecificItem : IFrameworkSpecific
    {
        public FrameworkSpecificItem(NuGetFramework targetFramework)
        {
            TargetFramework = targetFramework;
        }

        public NuGetFramework TargetFramework { get; }
    }

    private sealed class SerializableFrameworkException : FrameworkException
    {
        public SerializableFrameworkException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}
