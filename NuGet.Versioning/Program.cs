#pragma warning disable

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using NuGet.Versioning;

NuGetVersioningApiExerciser.ExerciseAll();

public static class NuGetVersioningApiExerciser
{
    public static void ExerciseAll()
    {
        ExerciseFloatRange();
        ExerciseINuGetVersionable();
        ExerciseIVersionComparer();
        ExerciseIVersionRangeComparer();
        ExerciseNuGetVersion();
        ExerciseNuGetVersionFloatBehavior();
        ExerciseSemanticVersion();
        ExerciseSemanticVersionConverter();
        ExerciseVersionComparer();
        ExerciseVersionComparison();
        ExerciseVersionExtensions();
        ExerciseVersionFormatter();
        ExerciseVersionRange();
        ExerciseVersionRangeBase();
        ExerciseVersionRangeComparer();
        ExerciseVersionRangeFormatter();
    }

    private static void ExerciseFloatRange()
    {
        NuGetVersion minVersion = new NuGetVersion(1, 2, 3, "alpha");
        FloatRange floatRange1 = new FloatRange(NuGetVersionFloatBehavior.None);
        FloatRange floatRange2 = new FloatRange(NuGetVersionFloatBehavior.Patch, new NuGetVersion(1, 0, 0));
        FloatRange floatRange3 = new FloatRange(NuGetVersionFloatBehavior.Prerelease, minVersion, "alpha");
        FloatRange parsedFloatRange = FloatRange.Parse("1.2.*");
        _ = FloatRange.TryParse("*-*", out FloatRange? tryParsedFloatRange);

        _ = floatRange1.FloatBehavior;
        _ = floatRange1.HasMinVersion;
        _ = floatRange3.IncludePrerelease;
        _ = floatRange2.MinVersion;
        _ = floatRange3.OriginalReleasePrefix;
        _ = floatRange1.Satisfies(new NuGetVersion(1, 0, 0));
        _ = floatRange3.Satisfies(new NuGetVersion(1, 2, 3, "alpha.1"));
        _ = floatRange1.Equals(floatRange2);
        _ = floatRange1.Equals((object)floatRange2);
        _ = floatRange1.GetHashCode();
        _ = floatRange2.ToString();

        StringBuilder stringBuilder = new StringBuilder();
        floatRange3.ToString(stringBuilder);

        _ = parsedFloatRange;
        _ = tryParsedFloatRange;
    }

    private static void ExerciseINuGetVersionable()
    {
        _ = typeof(INuGetVersionable);
    }

    private static void ExerciseIVersionComparer()
    {
        _ = typeof(IVersionComparer);
    }

    private static void ExerciseIVersionRangeComparer()
    {
        _ = typeof(IVersionRangeComparer);
    }

    private static void ExerciseNuGetVersion()
    {
        NuGetVersion version1 = new NuGetVersion(1, 2, 3);
        NuGetVersion version2 = new NuGetVersion(1, 2, 3, "alpha");
        NuGetVersion version3 = new NuGetVersion(1, 2, 3, "alpha", "meta");
        NuGetVersion version4 = new NuGetVersion(1, 2, 3, new[] { "alpha", "1" }, "meta");
        NuGetVersion version5 = new NuGetVersion(1, 2, 3, 4);
        NuGetVersion version6 = new NuGetVersion(1, 2, 3, 4, "alpha", "meta");
        NuGetVersion version7 = new NuGetVersion(1, 2, 3, 4, new[] { "alpha", "1" }, "meta");
        NuGetVersion version8 = new NuGetVersion(new Version(1, 2, 3), "alpha", "meta");
        NuGetVersion version9 = new NuGetVersion(new Version(1, 2, 3, 4), new[] { "alpha", "1" }, "meta", "1.2.3.4-alpha.1+meta");
        NuGetVersion version10 = new NuGetVersion(version9);
        NuGetVersion version11 = new NuGetVersion("1.2.3-alpha+meta");
        NuGetVersion parsedVersion = NuGetVersion.Parse("2.3.4");
        _ = NuGetVersion.TryParse("3.4.5-beta", out NuGetVersion? tryParsedVersion);
        _ = NuGetVersion.TryParseStrict("4.5.6-rc.1", out NuGetVersion? tryParsedStrictVersion);

        _ = version5.IsLegacyVersion;
        _ = version4.IsSemVer2;
        _ = version9.OriginalVersion;
        _ = version7.Revision;
        _ = version8.Version;
        _ = version11.ToString();

        _ = version1;
        _ = version2;
        _ = version3;
        _ = version4;
        _ = version5;
        _ = version6;
        _ = version7;
        _ = version8;
        _ = version9;
        _ = version10;
        _ = parsedVersion;
        _ = tryParsedVersion;
        _ = tryParsedStrictVersion;
    }

    private static void ExerciseNuGetVersionFloatBehavior()
    {
        _ = NuGetVersionFloatBehavior.None;
        _ = NuGetVersionFloatBehavior.Prerelease;
        _ = NuGetVersionFloatBehavior.Revision;
        _ = NuGetVersionFloatBehavior.Patch;
        _ = NuGetVersionFloatBehavior.Minor;
        _ = NuGetVersionFloatBehavior.Major;
        _ = NuGetVersionFloatBehavior.AbsoluteLatest;
        _ = NuGetVersionFloatBehavior.PrereleaseRevision;
        _ = NuGetVersionFloatBehavior.PrereleasePatch;
        _ = NuGetVersionFloatBehavior.PrereleaseMinor;
        _ = NuGetVersionFloatBehavior.PrereleaseMajor;
    }

    private static void ExerciseSemanticVersion()
    {
        SemanticVersion semanticVersion1 = new SemanticVersion(1, 2, 3);
        SemanticVersion semanticVersion2 = new SemanticVersion(1, 2, 3, "alpha");
        SemanticVersion semanticVersion3 = new SemanticVersion(1, 2, 3, "alpha", "meta");
        SemanticVersion semanticVersion4 = new SemanticVersion(1, 2, 3, new[] { "alpha", "1" }, "meta");
        SemanticVersion semanticVersion5 = new SemanticVersion(semanticVersion4);
        SemanticVersion parsedSemanticVersion = SemanticVersion.Parse("2.3.4-beta+meta");
        _ = SemanticVersion.TryParse("3.4.5-rc.1", out SemanticVersion? tryParsedSemanticVersion);

        _ = semanticVersion4.Major;
        _ = semanticVersion4.Minor;
        _ = semanticVersion4.Patch;
        _ = semanticVersion4.Release;
        _ = semanticVersion4.ReleaseLabels;
        _ = semanticVersion4.HasMetadata;
        _ = semanticVersion4.IsPrerelease;
        _ = semanticVersion4.Metadata;
        _ = semanticVersion1.CompareTo((object)semanticVersion2);
        _ = semanticVersion1.CompareTo(semanticVersion2);
        _ = semanticVersion1.CompareTo(semanticVersion2, VersionComparison.VersionReleaseMetadata);
        _ = semanticVersion1.Equals((object)semanticVersion2);
        _ = semanticVersion1.Equals(semanticVersion2);
        _ = semanticVersion1.Equals(semanticVersion2, VersionComparison.VersionRelease);
        _ = semanticVersion4.GetHashCode();
        _ = semanticVersion4.ToFullString();
        _ = semanticVersion4.ToNormalizedString();
        _ = semanticVersion4.ToString("F", VersionFormatter.Instance);
        _ = semanticVersion4.ToString();
        _ = semanticVersion1 == semanticVersion2;
        _ = semanticVersion1 != semanticVersion2;
        _ = semanticVersion1 < semanticVersion2;
        _ = semanticVersion1 <= semanticVersion2;
        _ = semanticVersion2 > semanticVersion1;
        _ = semanticVersion2 >= semanticVersion1;

        _ = semanticVersion3;
        _ = semanticVersion5;
        _ = parsedSemanticVersion;
        _ = tryParsedSemanticVersion;
    }

    private static void ExerciseSemanticVersionConverter()
    {
        SemanticVersionConverter converter = new SemanticVersionConverter();
        SemanticVersion semanticVersion = new SemanticVersion(1, 2, 3, "alpha", "meta");

        _ = converter.CanConvertFrom(null, typeof(string));
        _ = converter.CanConvertTo(null, typeof(string));
        _ = converter.ConvertFrom(null, CultureInfo.InvariantCulture, "1.2.3-alpha+meta");
        _ = converter.ConvertTo(null, CultureInfo.InvariantCulture, semanticVersion, typeof(string));
    }

    private static void ExerciseVersionComparer()
    {
        VersionComparer comparer1 = new VersionComparer();
        VersionComparer comparer2 = new VersionComparer(VersionComparison.VersionRelease);
        SemanticVersion semanticVersion1 = new SemanticVersion(1, 0, 0, "alpha");
        SemanticVersion semanticVersion2 = new SemanticVersion(1, 0, 0);

        _ = VersionComparer.Default;
        _ = VersionComparer.Version;
        _ = VersionComparer.VersionRelease;
        _ = VersionComparer.VersionReleaseMetadata;
        _ = VersionComparer.Get(VersionComparison.VersionReleaseMetadata);
        _ = VersionComparer.Compare(semanticVersion1, semanticVersion2, VersionComparison.VersionRelease);
        _ = comparer1.Compare(semanticVersion1, semanticVersion2);
        _ = comparer2.Equals(semanticVersion1, semanticVersion2);
        _ = comparer2.GetHashCode(semanticVersion1);
    }

    private static void ExerciseVersionComparison()
    {
        _ = VersionComparison.Default;
        _ = VersionComparison.Version;
        _ = VersionComparison.VersionRelease;
        _ = VersionComparison.VersionReleaseMetadata;
    }

    private static void ExerciseVersionExtensions()
    {
        VersionRange idealRange = VersionRange.Parse("[1.0.0, 3.0.0)");
        List<VersionedItem> items = new List<VersionedItem>
        {
            new VersionedItem(new NuGetVersion(1, 0, 0)),
            new VersionedItem(new NuGetVersion(2, 0, 0)),
            new VersionedItem(new NuGetVersion(2, 5, 0)),
        };
        List<INuGetVersionable> versionables = new List<INuGetVersionable>(items);

        _ = VersionExtensions.FindBestMatch(items, idealRange, item => item.Version);
        _ = VersionExtensions.FindBestMatch(versionables, idealRange);
    }

    private static void ExerciseVersionFormatter()
    {
        VersionFormatter formatter = new VersionFormatter();
        NuGetVersion version = new NuGetVersion(1, 2, 3, 4, "alpha", "meta");

        _ = VersionFormatter.Instance;
        _ = formatter.Format("NFVRMxyzr", version, CultureInfo.InvariantCulture);
        _ = formatter.GetFormat(typeof(ICustomFormatter));
    }

    private static void ExerciseVersionRange()
    {
        FloatRange floatRange = new FloatRange(NuGetVersionFloatBehavior.Prerelease, new NuGetVersion(1, 2, 3, "alpha"), "alpha");
        VersionRange versionRange1 = new VersionRange(new NuGetVersion(1, 0, 0));
        VersionRange versionRange2 = new VersionRange(new NuGetVersion(1, 0, 0), floatRange);
        VersionRange versionRange3 = new VersionRange(versionRange2, floatRange);
        VersionRange versionRange4 = new VersionRange(new NuGetVersion(1, 0, 0), true, new NuGetVersion(2, 0, 0), false, floatRange, "[1.0.0, 2.0.0)");
        VersionRange parsedRange1 = VersionRange.Parse("1.2.*");
        VersionRange parsedRange2 = VersionRange.Parse("[1.0.0, 2.0.0)", false);
        _ = VersionRange.TryParse("(, 3.0.0]", out VersionRange? tryParsedRange1);
        _ = VersionRange.TryParse("[1.0.0, 4.0.0)", false, out VersionRange? tryParsedRange2);

        List<VersionRange> ranges = new List<VersionRange>
        {
            versionRange1,
            versionRange4,
        };
        List<NuGetVersion> versions = new List<NuGetVersion>
        {
            new NuGetVersion(1, 0, 0),
            new NuGetVersion(1, 5, 0),
            new NuGetVersion(2, 0, 0),
        };

        _ = VersionRange.All;
        _ = VersionRange.AllFloating;
        _ = VersionRange.AllStable;
        _ = VersionRange.AllStableFloating;
        _ = VersionRange.None;
        _ = VersionRange.Combine(ranges, VersionComparer.VersionRelease);
        _ = VersionRange.Combine(ranges);
        _ = VersionRange.Combine(versions, VersionComparer.VersionRelease);
        _ = VersionRange.Combine(versions);
        _ = VersionRange.CommonSubSet(ranges, VersionComparer.VersionRelease);
        _ = VersionRange.CommonSubSet(ranges);
        _ = versionRange4.Equals(versionRange3);
        _ = versionRange4.Equals((object)versionRange3);
        _ = versionRange2.FindBestMatch(versions);
        _ = versionRange2.Float;
        _ = versionRange4.HasLowerAndUpperBounds;
        _ = versionRange4.HasLowerBound;
        _ = versionRange4.HasUpperBound;
        _ = versionRange2.IsFloating;
        _ = versionRange4.IsMaxInclusive;
        _ = versionRange4.IsMinInclusive;
        _ = versionRange4.MaxVersion;
        _ = versionRange4.MinVersion;
        _ = versionRange4.OriginalString;
        _ = versionRange4.GetHashCode();
        _ = versionRange2.IsBetter(new NuGetVersion(1, 2, 3, "alpha"), new NuGetVersion(1, 2, 4, "alpha"));
        _ = versionRange2.PrettyPrint();
        _ = VersionRange.Parse("[1.0.0]");
        _ = versionRange2.ToLegacyShortString();
        _ = versionRange4.ToLegacyString();
        _ = VersionRange.Parse("1.2.3-*").ToNonSnapshotRange();
        _ = versionRange4.ToNormalizedString();
        _ = versionRange2.ToShortString();
        _ = versionRange4.ToString("P", VersionRangeFormatter.Instance);
        _ = versionRange4.ToString();

        _ = versionRange1;
        _ = parsedRange1;
        _ = parsedRange2;
        _ = tryParsedRange1;
        _ = tryParsedRange2;
    }

    private static void ExerciseVersionRangeBase()
    {
        _ = typeof(VersionRangeBase);

        VersionRangeBase versionRangeBase = new VersionRange(new NuGetVersion(1, 0, 0), true, new NuGetVersion(3, 0, 0), false);
        VersionRangeBase otherVersionRangeBase = new VersionRange(new NuGetVersion(1, 0, 0), true, new NuGetVersion(2, 0, 0), true);

        _ = versionRangeBase.HasLowerAndUpperBounds;
        _ = versionRangeBase.HasLowerBound;
        _ = versionRangeBase.HasUpperBound;
        _ = versionRangeBase.IsMaxInclusive;
        _ = versionRangeBase.IsMinInclusive;
        _ = versionRangeBase.MaxVersion;
        _ = versionRangeBase.MinVersion;
        _ = versionRangeBase.Satisfies(new NuGetVersion(1, 5, 0));
        _ = versionRangeBase.Satisfies(new NuGetVersion(1, 5, 0), VersionComparer.VersionRelease);
        _ = versionRangeBase.Satisfies(new NuGetVersion(1, 5, 0), VersionComparison.VersionRelease);
        _ = versionRangeBase.Equals(otherVersionRangeBase);
        _ = versionRangeBase.Equals(otherVersionRangeBase, VersionComparer.Version);
        _ = versionRangeBase.Equals(otherVersionRangeBase, VersionComparison.VersionReleaseMetadata);
        _ = versionRangeBase.Equals(otherVersionRangeBase, VersionRangeComparer.Default);
        _ = versionRangeBase.Equals((object)otherVersionRangeBase);
        _ = versionRangeBase.GetHashCode();
        _ = versionRangeBase.IsSubSetOrEqualTo(otherVersionRangeBase);
        _ = versionRangeBase.IsSubSetOrEqualTo(otherVersionRangeBase, VersionComparer.VersionRelease);
    }

    private static void ExerciseVersionRangeComparer()
    {
        VersionRangeComparer comparer1 = new VersionRangeComparer();
        VersionRangeComparer comparer2 = new VersionRangeComparer(VersionComparison.VersionRelease);
        VersionRangeComparer comparer3 = new VersionRangeComparer(VersionComparer.VersionReleaseMetadata);
        VersionRangeBase range1 = new VersionRange(new NuGetVersion(1, 0, 0), true, new NuGetVersion(2, 0, 0), false);
        VersionRangeBase range2 = new VersionRange(new NuGetVersion(1, 0, 0), true, new NuGetVersion(2, 0, 0), true);

        _ = VersionRangeComparer.Default;
        _ = VersionRangeComparer.VersionRelease;
        _ = VersionRangeComparer.Get(VersionComparison.VersionReleaseMetadata);
        _ = comparer1.Equals(range1, range2);
        _ = comparer2.GetHashCode(range1);
        _ = comparer3;
    }

    private static void ExerciseVersionRangeFormatter()
    {
        VersionRangeFormatter formatter = new VersionRangeFormatter();
        VersionRange range = VersionRange.Parse("1.2.*");

        _ = VersionRangeFormatter.Instance;
        _ = formatter.Format("PNDTAFLSU", range, CultureInfo.InvariantCulture);
        _ = formatter.GetFormat(typeof(VersionRange));
    }

    private sealed class VersionedItem : INuGetVersionable
    {
        public VersionedItem(NuGetVersion version)
        {
            Version = version;
        }

        public NuGetVersion Version { get; }
    }
}
