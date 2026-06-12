#pragma warning disable

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Frameworks;
using NuGet.LibraryModel;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.ProjectModel;
using NuGet.Protocol;
using NuGet.RuntimeModel;
using NuGet.Versioning;
using Newtonsoft.Json.Linq;

NuGetProjectModelApiExerciser.ExerciseAll();

public static class NuGetProjectModelApiExerciser
{
    public static void ExerciseAll()
    {
        ExerciseType_0000_NuGet_ProjectModel_AssetsLogMessage();
        ExerciseType_0001_NuGet_ProjectModel_BuildAction();
        ExerciseType_0002_NuGet_ProjectModel_CacheFile();
        ExerciseType_0003_NuGet_ProjectModel_CacheFileFormat();
        ExerciseType_0004_NuGet_ProjectModel_CentralTransitiveDependencyGroup();
        ExerciseType_0005_NuGet_ProjectModel_DependencyGraphSpec();
        ExerciseType_0006_NuGet_ProjectModel_ExternalProjectReference();
        ExerciseType_0007_NuGet_ProjectModel_FileFormatException();
        ExerciseType_0008_NuGet_ProjectModel_HashObjectWriter();
        ExerciseType_0009_NuGet_ProjectModel_IAssetsLogMessage();
        ExerciseType_0010_NuGet_ProjectModel_IExternalProjectReferenceProvider();
        ExerciseType_0011_NuGet_ProjectModel_JTokenExtensions();
        ExerciseType_0012_NuGet_ProjectModel_JsonPackageSpecReader();
        ExerciseType_0013_NuGet_ProjectModel_LockFile();
        ExerciseType_0014_NuGet_ProjectModel_LockFileContentFile();
        ExerciseType_0015_NuGet_ProjectModel_LockFileDependency();
        ExerciseType_0016_NuGet_ProjectModel_LockFileDependencyIdVersionComparer();
        ExerciseType_0017_NuGet_ProjectModel_LockFileExtensions();
        ExerciseType_0018_NuGet_ProjectModel_LockFileFormat();
        ExerciseType_0019_NuGet_ProjectModel_LockFileItem();
        ExerciseType_0020_NuGet_ProjectModel_LockFileLibrary();
        ExerciseType_0021_NuGet_ProjectModel_LockFileReadFlags();
        ExerciseType_0022_NuGet_ProjectModel_LockFileRuntimeTarget();
        ExerciseType_0023_NuGet_ProjectModel_LockFileTarget();
        ExerciseType_0024_NuGet_ProjectModel_LockFileTargetLibrary();
        ExerciseType_0025_NuGet_ProjectModel_LockFileUtilities();
        ExerciseType_0026_NuGet_ProjectModel_LockFileValidationResult();
        ExerciseType_0027_NuGet_ProjectModel_PackageDependencyType();
        ExerciseType_0028_NuGet_ProjectModel_PackageSpec();
        ExerciseType_0029_NuGet_ProjectModel_PackageSpecExtensions();
        ExerciseType_0030_NuGet_ProjectModel_PackageSpecOperations();
        ExerciseType_0031_NuGet_ProjectModel_PackageSpecReferenceDependencyProvider();
        ExerciseType_0032_NuGet_ProjectModel_PackageSpecUtility();
        ExerciseType_0033_NuGet_ProjectModel_PackageSpecWriter();
        ExerciseType_0034_NuGet_ProjectModel_PackagesConfigProjectRestoreMetadata();
        ExerciseType_0035_NuGet_ProjectModel_PackagesLockFile();
        ExerciseType_0036_NuGet_ProjectModel_PackagesLockFileFormat();
        ExerciseType_0037_NuGet_ProjectModel_PackagesLockFileTarget();
        ExerciseType_0038_NuGet_ProjectModel_PackagesLockFileUtilities();
        ExerciseType_0038a_NuGet_ProjectModel_PackagesLockFileUtilities_LockFileValidityWithMatchedResults();
        ExerciseType_0039_NuGet_ProjectModel_ProjectFileDependencyGroup();
        ExerciseType_0040_NuGet_ProjectModel_ProjectLockFile_LockFileDependencyComparerWithoutContentHash();
        ExerciseType_0041_NuGet_ProjectModel_ProjectRestoreMetadata();
        ExerciseType_0042_NuGet_ProjectModel_ProjectRestoreMetadataFile();
        ExerciseType_0043_NuGet_ProjectModel_ProjectRestoreMetadataFrameworkInfo();
        ExerciseType_0044_NuGet_ProjectModel_ProjectRestoreReference();
        ExerciseType_0045_NuGet_ProjectModel_ProjectRestoreSettings();
        ExerciseType_0046_NuGet_ProjectModel_ProjectStyle();
        ExerciseType_0047_NuGet_ProjectModel_RestoreAuditProperties();
        ExerciseType_0048_NuGet_ProjectModel_RestoreLockProperties();
        ExerciseType_0049_NuGet_ProjectModel_TargetFrameworkInformation();
        ExerciseType_0050_NuGet_ProjectModel_ToolPathResolver();
        ExerciseType_0051_NuGet_ProjectModel_WarningProperties();
    }

    private static void ExerciseType_0000_NuGet_ProjectModel_AssetsLogMessage()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.AssetsLogMessage);
            _ = new NuGet.ProjectModel.AssetsLogMessage(default(NuGet.Common.LogLevel), default(NuGet.Common.NuGetLogCode), default(string));
            _ = new NuGet.ProjectModel.AssetsLogMessage(default(NuGet.Common.LogLevel), default(NuGet.Common.NuGetLogCode), default(string), default(string));
            _ = default(NuGet.ProjectModel.AssetsLogMessage).Code;
            _ = default(NuGet.ProjectModel.AssetsLogMessage).EndColumnNumber;
            default(NuGet.ProjectModel.AssetsLogMessage).EndColumnNumber = default(int);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).EndLineNumber;
            default(NuGet.ProjectModel.AssetsLogMessage).EndLineNumber = default(int);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).Equals(default(NuGet.ProjectModel.IAssetsLogMessage));
            _ = default(NuGet.ProjectModel.AssetsLogMessage).FilePath;
            default(NuGet.ProjectModel.AssetsLogMessage).FilePath = default(string);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).Level;
            _ = default(NuGet.ProjectModel.AssetsLogMessage).LibraryId;
            default(NuGet.ProjectModel.AssetsLogMessage).LibraryId = default(string);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).Message;
            _ = default(NuGet.ProjectModel.AssetsLogMessage).ProjectPath;
            default(NuGet.ProjectModel.AssetsLogMessage).ProjectPath = default(string);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).StartColumnNumber;
            default(NuGet.ProjectModel.AssetsLogMessage).StartColumnNumber = default(int);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).StartLineNumber;
            default(NuGet.ProjectModel.AssetsLogMessage).StartLineNumber = default(int);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).TargetGraphs;
            default(NuGet.ProjectModel.AssetsLogMessage).TargetGraphs = default(System.Collections.Generic.IReadOnlyList<string>);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).WarningLevel;
            default(NuGet.ProjectModel.AssetsLogMessage).WarningLevel = default(NuGet.Common.WarningLevel);
            _ = default(NuGet.ProjectModel.AssetsLogMessage).Equals(default(object));
            _ = default(NuGet.ProjectModel.AssetsLogMessage).GetHashCode();
            _ = NuGet.ProjectModel.AssetsLogMessage.Create(default(NuGet.Common.IRestoreLogMessage));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0001_NuGet_ProjectModel_BuildAction()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.BuildAction);
            _ = new NuGet.ProjectModel.BuildAction();
            _ = default(NuGet.ProjectModel.BuildAction).Equals(default(NuGet.ProjectModel.BuildAction));
            _ = default(NuGet.ProjectModel.BuildAction).IsKnown;
            _ = default(NuGet.ProjectModel.BuildAction).Value;
            _ = default(NuGet.ProjectModel.BuildAction).Equals(default(object));
            _ = default(NuGet.ProjectModel.BuildAction).GetHashCode();
            _ = default(NuGet.ProjectModel.BuildAction).ToString();
            _ = NuGet.ProjectModel.BuildAction.Parse(default(string));
            _ = default(NuGet.ProjectModel.BuildAction) != default(NuGet.ProjectModel.BuildAction);
            _ = default(NuGet.ProjectModel.BuildAction) == default(NuGet.ProjectModel.BuildAction);
            _ = NuGet.ProjectModel.BuildAction.AndroidAsset;
            _ = NuGet.ProjectModel.BuildAction.AndroidResource;
            _ = NuGet.ProjectModel.BuildAction.ApplicationDefinition;
            _ = NuGet.ProjectModel.BuildAction.BundleResource;
            _ = NuGet.ProjectModel.BuildAction.CodeAnalysisDictionary;
            _ = NuGet.ProjectModel.BuildAction.Compile;
            _ = NuGet.ProjectModel.BuildAction.Content;
            _ = NuGet.ProjectModel.BuildAction.DesignData;
            _ = NuGet.ProjectModel.BuildAction.DesignDataWithDesignTimeCreatableTypes;
            _ = NuGet.ProjectModel.BuildAction.EmbeddedResource;
            _ = NuGet.ProjectModel.BuildAction.None;
            _ = NuGet.ProjectModel.BuildAction.Page;
            _ = NuGet.ProjectModel.BuildAction.Resource;
            _ = NuGet.ProjectModel.BuildAction.SplashScreen;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0002_NuGet_ProjectModel_CacheFile()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.CacheFile);
            _ = new NuGet.ProjectModel.CacheFile(default(string));
            _ = default(NuGet.ProjectModel.CacheFile).DgSpecHash;
            _ = default(NuGet.ProjectModel.CacheFile).Equals(default(NuGet.ProjectModel.CacheFile));
            _ = default(NuGet.ProjectModel.CacheFile).ExpectedPackageFilePaths;
            default(NuGet.ProjectModel.CacheFile).ExpectedPackageFilePaths = default(System.Collections.Generic.IList<string>);
            _ = default(NuGet.ProjectModel.CacheFile).IsValid;
            _ = default(NuGet.ProjectModel.CacheFile).LogMessages;
            default(NuGet.ProjectModel.CacheFile).LogMessages = default(System.Collections.Generic.IList<NuGet.ProjectModel.IAssetsLogMessage>);
            _ = default(NuGet.ProjectModel.CacheFile).ProjectFilePath;
            default(NuGet.ProjectModel.CacheFile).ProjectFilePath = default(string);
            _ = default(NuGet.ProjectModel.CacheFile).Success;
            default(NuGet.ProjectModel.CacheFile).Success = default(bool);
            _ = default(NuGet.ProjectModel.CacheFile).Version;
            default(NuGet.ProjectModel.CacheFile).Version = default(int);
            _ = default(NuGet.ProjectModel.CacheFile).Equals(default(object));
            _ = default(NuGet.ProjectModel.CacheFile).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0003_NuGet_ProjectModel_CacheFileFormat()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.CacheFileFormat);
            _ = NuGet.ProjectModel.CacheFileFormat.Read(default(System.IO.Stream), default(NuGet.Common.ILogger), default(string));
            NuGet.ProjectModel.CacheFileFormat.Write(default(System.IO.Stream), default(NuGet.ProjectModel.CacheFile));
            NuGet.ProjectModel.CacheFileFormat.Write(default(string), default(NuGet.ProjectModel.CacheFile));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0004_NuGet_ProjectModel_CentralTransitiveDependencyGroup()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.CentralTransitiveDependencyGroup);
            _ = new NuGet.ProjectModel.CentralTransitiveDependencyGroup(default(NuGet.Frameworks.NuGetFramework), default(System.Collections.Generic.IEnumerable<NuGet.LibraryModel.LibraryDependency>));
            _ = default(NuGet.ProjectModel.CentralTransitiveDependencyGroup).Equals(default(NuGet.ProjectModel.CentralTransitiveDependencyGroup?));
            _ = default(NuGet.ProjectModel.CentralTransitiveDependencyGroup).FrameworkName;
            _ = default(NuGet.ProjectModel.CentralTransitiveDependencyGroup).TransitiveDependencies;
            _ = default(NuGet.ProjectModel.CentralTransitiveDependencyGroup).Equals(default(object?));
            _ = default(NuGet.ProjectModel.CentralTransitiveDependencyGroup).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0005_NuGet_ProjectModel_DependencyGraphSpec()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.DependencyGraphSpec);
            _ = new NuGet.ProjectModel.DependencyGraphSpec();
            _ = new NuGet.ProjectModel.DependencyGraphSpec(default(bool));
            default(NuGet.ProjectModel.DependencyGraphSpec).AddProject(default(NuGet.ProjectModel.PackageSpec));
            default(NuGet.ProjectModel.DependencyGraphSpec).AddRestore(default(string));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).CreateFromClosure(default(string), default(System.Collections.Generic.IReadOnlyList<NuGet.ProjectModel.PackageSpec>));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).GetClosure(default(string));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).GetHash();
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).GetParents(default(string));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).GetProjectSpec(default(string));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).Projects;
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).Restore;
            default(NuGet.ProjectModel.DependencyGraphSpec).Save(default(System.IO.Stream));
            default(NuGet.ProjectModel.DependencyGraphSpec).Save(default(string));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).WithPackageSpecs(default(System.Collections.Generic.IEnumerable<NuGet.ProjectModel.PackageSpec>));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).WithProjectClosure(default(string));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).WithReplacedSpec(default(NuGet.ProjectModel.PackageSpec));
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).WithoutRestores();
            _ = default(NuGet.ProjectModel.DependencyGraphSpec).WithoutTools();
            _ = NuGet.ProjectModel.DependencyGraphSpec.GetDGSpecFileName(default(string));
            _ = NuGet.ProjectModel.DependencyGraphSpec.Load(default(string));
            _ = NuGet.ProjectModel.DependencyGraphSpec.SortPackagesByDependencyOrder(default(System.Collections.Generic.IEnumerable<NuGet.ProjectModel.PackageSpec>));
            _ = NuGet.ProjectModel.DependencyGraphSpec.Union(default(System.Collections.Generic.IEnumerable<NuGet.ProjectModel.DependencyGraphSpec>));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0006_NuGet_ProjectModel_ExternalProjectReference()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ExternalProjectReference);
            _ = new NuGet.ProjectModel.ExternalProjectReference(default(string), default(NuGet.ProjectModel.PackageSpec), default(string), default(System.Collections.Generic.IEnumerable<string>));
            _ = new NuGet.ProjectModel.ExternalProjectReference(default(string), default(string), default(string), default(string), default(System.Collections.Generic.IEnumerable<string>));
            _ = default(NuGet.ProjectModel.ExternalProjectReference).CompareTo(default(NuGet.ProjectModel.ExternalProjectReference));
            _ = default(NuGet.ProjectModel.ExternalProjectReference).Equals(default(NuGet.ProjectModel.ExternalProjectReference));
            _ = default(NuGet.ProjectModel.ExternalProjectReference).ExternalProjectReferences;
            _ = default(NuGet.ProjectModel.ExternalProjectReference).MSBuildProjectPath;
            _ = default(NuGet.ProjectModel.ExternalProjectReference).PackageSpec;
            _ = default(NuGet.ProjectModel.ExternalProjectReference).PackageSpecProjectName;
            _ = default(NuGet.ProjectModel.ExternalProjectReference).ProjectJsonPath;
            _ = default(NuGet.ProjectModel.ExternalProjectReference).ProjectName;
            _ = default(NuGet.ProjectModel.ExternalProjectReference).UniqueName;
            _ = default(NuGet.ProjectModel.ExternalProjectReference).Equals(default(object));
            _ = default(NuGet.ProjectModel.ExternalProjectReference).GetHashCode();
            _ = default(NuGet.ProjectModel.ExternalProjectReference).ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0007_NuGet_ProjectModel_FileFormatException()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.FileFormatException);
            _ = new NuGet.ProjectModel.FileFormatException(default(string));
            _ = new NuGet.ProjectModel.FileFormatException(default(string), default(System.Exception));
            _ = default(NuGet.ProjectModel.FileFormatException).Column;
            _ = default(NuGet.ProjectModel.FileFormatException).Line;
            _ = default(NuGet.ProjectModel.FileFormatException).Path;
            _ = NuGet.ProjectModel.FileFormatException.Create(default(System.Exception), default(Newtonsoft.Json.Linq.JToken), default(string));
            _ = NuGet.ProjectModel.FileFormatException.Create(default(string), default(Newtonsoft.Json.Linq.JToken), default(string));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0008_NuGet_ProjectModel_HashObjectWriter()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.HashObjectWriter);
            _ = new NuGet.ProjectModel.HashObjectWriter(default(NuGet.Packaging.IHashFunction));
            default(NuGet.ProjectModel.HashObjectWriter).Dispose();
            _ = default(NuGet.ProjectModel.HashObjectWriter).GetHash();
            default(NuGet.ProjectModel.HashObjectWriter).WriteArrayEnd();
            default(NuGet.ProjectModel.HashObjectWriter).WriteArrayStart(default(string));
            default(NuGet.ProjectModel.HashObjectWriter).WriteNameArray(default(string), default(System.Collections.Generic.IEnumerable<string>));
            default(NuGet.ProjectModel.HashObjectWriter).WriteNameValue(default(string), default(bool));
            default(NuGet.ProjectModel.HashObjectWriter).WriteNameValue(default(string), default(int));
            default(NuGet.ProjectModel.HashObjectWriter).WriteNameValue(default(string), default(string?));
            default(NuGet.ProjectModel.HashObjectWriter).WriteNonEmptyNameArray(default(string), default(System.Collections.Generic.IEnumerable<string>));
            default(NuGet.ProjectModel.HashObjectWriter).WriteObjectEnd();
            default(NuGet.ProjectModel.HashObjectWriter).WriteObjectStart();
            default(NuGet.ProjectModel.HashObjectWriter).WriteObjectStart(default(string));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0009_NuGet_ProjectModel_IAssetsLogMessage()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.IAssetsLogMessage);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0010_NuGet_ProjectModel_IExternalProjectReferenceProvider()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.IExternalProjectReferenceProvider);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0011_NuGet_ProjectModel_JTokenExtensions()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.JTokenExtensions);
            _ = NuGet.ProjectModel.JTokenExtensions.GetValue<string>(default(Newtonsoft.Json.Linq.JToken), default(string));
            _ = NuGet.ProjectModel.JTokenExtensions.ValueAsArray<string>(default(Newtonsoft.Json.Linq.JToken));
            _ = NuGet.ProjectModel.JTokenExtensions.ValueAsArray<string>(default(Newtonsoft.Json.Linq.JToken), default(string));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0012_NuGet_ProjectModel_JsonPackageSpecReader()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.JsonPackageSpecReader);
            _ = NuGet.ProjectModel.JsonPackageSpecReader.GetPackageSpec(default(System.IO.Stream), default(string), default(string), default(string));
            _ = NuGet.ProjectModel.JsonPackageSpecReader.GetPackageSpec(default(string), default(string), default(string));
            _ = NuGet.ProjectModel.JsonPackageSpecReader.GetPackageSpec(default(string), default(string));
            _ = NuGet.ProjectModel.JsonPackageSpecReader.HideWarningsAndErrors;
            _ = NuGet.ProjectModel.JsonPackageSpecReader.RestoreOptions;
            _ = NuGet.ProjectModel.JsonPackageSpecReader.RestoreSettings;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0013_NuGet_ProjectModel_LockFile()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFile);
            _ = new NuGet.ProjectModel.LockFile();
            _ = default(NuGet.ProjectModel.LockFile).CentralTransitiveDependencyGroups;
            default(NuGet.ProjectModel.LockFile).CentralTransitiveDependencyGroups = default(System.Collections.Generic.IList<NuGet.ProjectModel.CentralTransitiveDependencyGroup>);
            _ = default(NuGet.ProjectModel.LockFile).Equals(default(NuGet.ProjectModel.LockFile));
            _ = default(NuGet.ProjectModel.LockFile).GetLibrary(default(string), default(NuGet.Versioning.NuGetVersion));
            _ = default(NuGet.ProjectModel.LockFile).GetTarget(default(NuGet.Frameworks.NuGetFramework), default(string));
            _ = default(NuGet.ProjectModel.LockFile).GetTarget(default(string), default(string));
            _ = default(NuGet.ProjectModel.LockFile).Libraries;
            default(NuGet.ProjectModel.LockFile).Libraries = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileLibrary>);
            _ = default(NuGet.ProjectModel.LockFile).LogMessages;
            default(NuGet.ProjectModel.LockFile).LogMessages = default(System.Collections.Generic.IList<NuGet.ProjectModel.IAssetsLogMessage>);
            _ = default(NuGet.ProjectModel.LockFile).PackageFolders;
            default(NuGet.ProjectModel.LockFile).PackageFolders = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFile).PackageSpec;
            default(NuGet.ProjectModel.LockFile).PackageSpec = default(NuGet.ProjectModel.PackageSpec);
            _ = default(NuGet.ProjectModel.LockFile).Path;
            default(NuGet.ProjectModel.LockFile).Path = default(string);
            _ = default(NuGet.ProjectModel.LockFile).ProjectFileDependencyGroups;
            default(NuGet.ProjectModel.LockFile).ProjectFileDependencyGroups = default(System.Collections.Generic.IList<NuGet.ProjectModel.ProjectFileDependencyGroup>);
            _ = default(NuGet.ProjectModel.LockFile).Targets;
            default(NuGet.ProjectModel.LockFile).Targets = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileTarget>);
            _ = default(NuGet.ProjectModel.LockFile).Version;
            default(NuGet.ProjectModel.LockFile).Version = default(int);
            _ = default(NuGet.ProjectModel.LockFile).Equals(default(object));
            _ = default(NuGet.ProjectModel.LockFile).GetHashCode();
            _ = NuGet.ProjectModel.LockFile.DirectorySeparatorChar;
            _ = NuGet.ProjectModel.LockFile.ToolFramework;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0014_NuGet_ProjectModel_LockFileContentFile()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileContentFile);
            _ = new NuGet.ProjectModel.LockFileContentFile(default(string));
            _ = default(NuGet.ProjectModel.LockFileContentFile).BuildAction;
            default(NuGet.ProjectModel.LockFileContentFile).BuildAction = default(NuGet.ProjectModel.BuildAction);
            _ = default(NuGet.ProjectModel.LockFileContentFile).CodeLanguage;
            default(NuGet.ProjectModel.LockFileContentFile).CodeLanguage = default(string);
            _ = default(NuGet.ProjectModel.LockFileContentFile).CopyToOutput;
            default(NuGet.ProjectModel.LockFileContentFile).CopyToOutput = default(bool);
            _ = default(NuGet.ProjectModel.LockFileContentFile).OutputPath;
            default(NuGet.ProjectModel.LockFileContentFile).OutputPath = default(string);
            _ = default(NuGet.ProjectModel.LockFileContentFile).PPOutputPath;
            default(NuGet.ProjectModel.LockFileContentFile).PPOutputPath = default(string);
            _ = NuGet.ProjectModel.LockFileContentFile.BuildActionProperty;
            _ = NuGet.ProjectModel.LockFileContentFile.CodeLanguageProperty;
            _ = NuGet.ProjectModel.LockFileContentFile.CopyToOutputProperty;
            _ = NuGet.ProjectModel.LockFileContentFile.OutputPathProperty;
            _ = NuGet.ProjectModel.LockFileContentFile.PPOutputPathProperty;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0015_NuGet_ProjectModel_LockFileDependency()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileDependency);
            _ = new NuGet.ProjectModel.LockFileDependency();
            _ = default(NuGet.ProjectModel.LockFileDependency).ContentHash;
            default(NuGet.ProjectModel.LockFileDependency).ContentHash = default(string);
            _ = default(NuGet.ProjectModel.LockFileDependency).Dependencies;
            default(NuGet.ProjectModel.LockFileDependency).Dependencies = default(System.Collections.Generic.IList<NuGet.Packaging.Core.PackageDependency>);
            _ = default(NuGet.ProjectModel.LockFileDependency).Equals(default(NuGet.ProjectModel.LockFileDependency));
            _ = default(NuGet.ProjectModel.LockFileDependency).Id;
            default(NuGet.ProjectModel.LockFileDependency).Id = default(string);
            _ = default(NuGet.ProjectModel.LockFileDependency).RequestedVersion;
            default(NuGet.ProjectModel.LockFileDependency).RequestedVersion = default(NuGet.Versioning.VersionRange);
            _ = default(NuGet.ProjectModel.LockFileDependency).ResolvedVersion;
            default(NuGet.ProjectModel.LockFileDependency).ResolvedVersion = default(NuGet.Versioning.NuGetVersion);
            _ = default(NuGet.ProjectModel.LockFileDependency).Type;
            default(NuGet.ProjectModel.LockFileDependency).Type = default(NuGet.ProjectModel.PackageDependencyType);
            _ = default(NuGet.ProjectModel.LockFileDependency).Equals(default(object));
            _ = default(NuGet.ProjectModel.LockFileDependency).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0016_NuGet_ProjectModel_LockFileDependencyIdVersionComparer()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileDependencyIdVersionComparer);
            _ = new NuGet.ProjectModel.LockFileDependencyIdVersionComparer();
            _ = default(NuGet.ProjectModel.LockFileDependencyIdVersionComparer).Equals(default(NuGet.ProjectModel.LockFileDependency), default(NuGet.ProjectModel.LockFileDependency));
            _ = default(NuGet.ProjectModel.LockFileDependencyIdVersionComparer).GetHashCode(default(NuGet.ProjectModel.LockFileDependency));
            _ = NuGet.ProjectModel.LockFileDependencyIdVersionComparer.Default;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0017_NuGet_ProjectModel_LockFileExtensions()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileExtensions);
            _ = NuGet.ProjectModel.LockFileExtensions.GetTargetGraphs(default(NuGet.ProjectModel.IAssetsLogMessage), default(NuGet.ProjectModel.LockFile));
            _ = NuGet.ProjectModel.LockFileExtensions.GetTargetLibraries(default(NuGet.ProjectModel.IAssetsLogMessage), default(NuGet.ProjectModel.LockFile));
            _ = NuGet.ProjectModel.LockFileExtensions.GetTargetLibrary(default(NuGet.ProjectModel.LockFileTarget), default(string));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0018_NuGet_ProjectModel_LockFileFormat()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileFormat);
            _ = new NuGet.ProjectModel.LockFileFormat();
            _ = default(NuGet.ProjectModel.LockFileFormat).Parse(default(string), default(NuGet.Common.ILogger), default(string));
            _ = default(NuGet.ProjectModel.LockFileFormat).Parse(default(string), default(string));
            _ = default(NuGet.ProjectModel.LockFileFormat).Read(default(System.IO.Stream), default(NuGet.Common.ILogger), default(string));
            _ = default(NuGet.ProjectModel.LockFileFormat).Read(default(System.IO.Stream), default(string));
            _ = default(NuGet.ProjectModel.LockFileFormat).Read(default(string));
            _ = default(NuGet.ProjectModel.LockFileFormat).Read(default(string), default(NuGet.Common.ILogger));
            _ = default(NuGet.ProjectModel.LockFileFormat).Render(default(NuGet.ProjectModel.LockFile));
            default(NuGet.ProjectModel.LockFileFormat).Write(default(System.IO.Stream), default(NuGet.ProjectModel.LockFile));
            default(NuGet.ProjectModel.LockFileFormat).Write(default(System.IO.TextWriter), default(NuGet.ProjectModel.LockFile));
            default(NuGet.ProjectModel.LockFileFormat).Write(default(string), default(NuGet.ProjectModel.LockFile));
            _ = NuGet.ProjectModel.LockFileFormat.AliasedVersion;
            _ = NuGet.ProjectModel.LockFileFormat.LegacyVersion;
            _ = NuGet.ProjectModel.LockFileFormat.AssetsFileName;
            _ = NuGet.ProjectModel.LockFileFormat.Version;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0019_NuGet_ProjectModel_LockFileItem()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileItem);
            _ = new NuGet.ProjectModel.LockFileItem(default(string));
            _ = default(NuGet.ProjectModel.LockFileItem).Equals(default(NuGet.ProjectModel.LockFileItem));
            _ = new LockFileItemAccessor(default(string)).CallGetProperty(default(string));
            _ = default(NuGet.ProjectModel.LockFileItem).Path;
            _ = default(NuGet.ProjectModel.LockFileItem).Properties;
            new LockFileItemAccessor(default(string)).CallSetProperty(default(string), default(string));
            _ = default(NuGet.ProjectModel.LockFileItem).Equals(default(object));
            _ = default(NuGet.ProjectModel.LockFileItem).GetHashCode();
            _ = default(NuGet.ProjectModel.LockFileItem).ToString();
            _ = NuGet.ProjectModel.LockFileItem.AliasesProperty;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0020_NuGet_ProjectModel_LockFileLibrary()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileLibrary);
            _ = new NuGet.ProjectModel.LockFileLibrary()
            {
                Files = default(System.Collections.Generic.IList<string>),
                HasTools = default(bool),
                IsServiceable = default(bool),
                MSBuildProject = default(string),
                Name = default(string),
                Path = default(string),
                Sha512 = default(string),
                Type = default(string),
                Version = default(NuGet.Versioning.NuGetVersion)
            };
            _ = default(NuGet.ProjectModel.LockFileLibrary).Equals(default(NuGet.ProjectModel.LockFileLibrary));
            _ = default(NuGet.ProjectModel.LockFileLibrary).Files;
            _ = default(NuGet.ProjectModel.LockFileLibrary).HasTools;
            _ = default(NuGet.ProjectModel.LockFileLibrary).IsServiceable;
            _ = default(NuGet.ProjectModel.LockFileLibrary).MSBuildProject;
            _ = default(NuGet.ProjectModel.LockFileLibrary).Name;
            _ = default(NuGet.ProjectModel.LockFileLibrary).Path;
            _ = default(NuGet.ProjectModel.LockFileLibrary).Sha512;
            _ = default(NuGet.ProjectModel.LockFileLibrary).Type;
            _ = default(NuGet.ProjectModel.LockFileLibrary).Version;
            _ = default(NuGet.ProjectModel.LockFileLibrary).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0021_NuGet_ProjectModel_LockFileReadFlags()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileReadFlags);
            _ = NuGet.ProjectModel.LockFileReadFlags.Libraries;
            _ = NuGet.ProjectModel.LockFileReadFlags.Targets;
            _ = NuGet.ProjectModel.LockFileReadFlags.ProjectFileDependencyGroups;
            _ = NuGet.ProjectModel.LockFileReadFlags.PackageFolders;
            _ = NuGet.ProjectModel.LockFileReadFlags.PackageSpec;
            _ = NuGet.ProjectModel.LockFileReadFlags.CentralTransitiveDependencyGroups;
            _ = NuGet.ProjectModel.LockFileReadFlags.LogMessages;
            _ = NuGet.ProjectModel.LockFileReadFlags.All;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0022_NuGet_ProjectModel_LockFileRuntimeTarget()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileRuntimeTarget);
            _ = new NuGet.ProjectModel.LockFileRuntimeTarget(default(string));
            _ = new NuGet.ProjectModel.LockFileRuntimeTarget(default(string), default(string), default(string));
            _ = default(NuGet.ProjectModel.LockFileRuntimeTarget).AssetType;
            default(NuGet.ProjectModel.LockFileRuntimeTarget).AssetType = default(string);
            _ = default(NuGet.ProjectModel.LockFileRuntimeTarget).Runtime;
            default(NuGet.ProjectModel.LockFileRuntimeTarget).Runtime = default(string);
            _ = NuGet.ProjectModel.LockFileRuntimeTarget.AssetTypeProperty;
            _ = NuGet.ProjectModel.LockFileRuntimeTarget.RidProperty;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0023_NuGet_ProjectModel_LockFileTarget()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileTarget);
            _ = new NuGet.ProjectModel.LockFileTarget();
            _ = new NuGet.ProjectModel.LockFileTarget()
            {
                Name = default(string)
            };
            _ = default(NuGet.ProjectModel.LockFileTarget).Equals(default(NuGet.ProjectModel.LockFileTarget));
            _ = default(NuGet.ProjectModel.LockFileTarget).Libraries;
            default(NuGet.ProjectModel.LockFileTarget).Libraries = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileTargetLibrary>);
            _ = default(NuGet.ProjectModel.LockFileTarget).Name;
            _ = default(NuGet.ProjectModel.LockFileTarget).RuntimeIdentifier;
            default(NuGet.ProjectModel.LockFileTarget).RuntimeIdentifier = default(string);
            _ = default(NuGet.ProjectModel.LockFileTarget).TargetAlias;
            default(NuGet.ProjectModel.LockFileTarget).TargetAlias = default(string);
            _ = default(NuGet.ProjectModel.LockFileTarget).TargetFramework;
            default(NuGet.ProjectModel.LockFileTarget).TargetFramework = default(NuGet.Frameworks.NuGetFramework);
            _ = default(NuGet.ProjectModel.LockFileTarget).Equals(default(object));
            _ = default(NuGet.ProjectModel.LockFileTarget).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0024_NuGet_ProjectModel_LockFileTargetLibrary()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileTargetLibrary);
            _ = new NuGet.ProjectModel.LockFileTargetLibrary();
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Build;
            default(NuGet.ProjectModel.LockFileTargetLibrary).Build = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).BuildMultiTargeting;
            default(NuGet.ProjectModel.LockFileTargetLibrary).BuildMultiTargeting = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).CompileTimeAssemblies;
            default(NuGet.ProjectModel.LockFileTargetLibrary).CompileTimeAssemblies = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).ContentFiles;
            default(NuGet.ProjectModel.LockFileTargetLibrary).ContentFiles = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileContentFile>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Dependencies;
            default(NuGet.ProjectModel.LockFileTargetLibrary).Dependencies = default(System.Collections.Generic.IList<NuGet.Packaging.Core.PackageDependency>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).EmbedAssemblies;
            default(NuGet.ProjectModel.LockFileTargetLibrary).EmbedAssemblies = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Equals(default(NuGet.ProjectModel.LockFileTargetLibrary?));
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Framework;
            default(NuGet.ProjectModel.LockFileTargetLibrary).Framework = default(string?);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).FrameworkAssemblies;
            default(NuGet.ProjectModel.LockFileTargetLibrary).FrameworkAssemblies = default(System.Collections.Generic.IList<string>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).FrameworkReferences;
            default(NuGet.ProjectModel.LockFileTargetLibrary).FrameworkReferences = default(System.Collections.Generic.IList<string>);
            default(NuGet.ProjectModel.LockFileTargetLibrary).Freeze();
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Name;
            default(NuGet.ProjectModel.LockFileTargetLibrary).Name = default(string?);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).NativeLibraries;
            default(NuGet.ProjectModel.LockFileTargetLibrary).NativeLibraries = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).PackageType;
            default(NuGet.ProjectModel.LockFileTargetLibrary).PackageType = default(System.Collections.Generic.IList<NuGet.Packaging.Core.PackageType>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).ResourceAssemblies;
            default(NuGet.ProjectModel.LockFileTargetLibrary).ResourceAssemblies = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).RuntimeAssemblies;
            default(NuGet.ProjectModel.LockFileTargetLibrary).RuntimeAssemblies = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).RuntimeTargets;
            default(NuGet.ProjectModel.LockFileTargetLibrary).RuntimeTargets = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileRuntimeTarget>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).ToolsAssemblies;
            default(NuGet.ProjectModel.LockFileTargetLibrary).ToolsAssemblies = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileItem>);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Type;
            default(NuGet.ProjectModel.LockFileTargetLibrary).Type = default(string?);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Version;
            default(NuGet.ProjectModel.LockFileTargetLibrary).Version = default(NuGet.Versioning.NuGetVersion?);
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).Equals(default(object?));
            _ = default(NuGet.ProjectModel.LockFileTargetLibrary).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0025_NuGet_ProjectModel_LockFileUtilities()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileUtilities);
            _ = NuGet.ProjectModel.LockFileUtilities.GetLockFile(default(string), default(NuGet.Common.ILogger));
            _ = NuGet.ProjectModel.LockFileUtilities.GetLockFile(default(string), default(NuGet.Common.ILogger), default(NuGet.ProjectModel.LockFileReadFlags));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0026_NuGet_ProjectModel_LockFileValidationResult()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.LockFileValidationResult);
            _ = new NuGet.ProjectModel.LockFileValidationResult(default(bool), default(System.Collections.Generic.IReadOnlyList<string>));
            _ = default(NuGet.ProjectModel.LockFileValidationResult).InvalidReasons;
            _ = default(NuGet.ProjectModel.LockFileValidationResult).IsValid;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0027_NuGet_ProjectModel_PackageDependencyType()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackageDependencyType);
            _ = NuGet.ProjectModel.PackageDependencyType.Direct;
            _ = NuGet.ProjectModel.PackageDependencyType.Transitive;
            _ = NuGet.ProjectModel.PackageDependencyType.Project;
            _ = NuGet.ProjectModel.PackageDependencyType.CentralTransitive;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0028_NuGet_ProjectModel_PackageSpec()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackageSpec);
            _ = new NuGet.ProjectModel.PackageSpec();
            _ = new NuGet.ProjectModel.PackageSpec(default(System.Collections.Generic.IList<NuGet.ProjectModel.TargetFrameworkInformation>));
            _ = default(NuGet.ProjectModel.PackageSpec).BaseDirectory;
            _ = default(NuGet.ProjectModel.PackageSpec).Clone();
            _ = default(NuGet.ProjectModel.PackageSpec).Equals(default(NuGet.ProjectModel.PackageSpec));
            _ = default(NuGet.ProjectModel.PackageSpec).FilePath;
            default(NuGet.ProjectModel.PackageSpec).FilePath = default(string);
            _ = default(NuGet.ProjectModel.PackageSpec).IsDefaultVersion;
            _ = default(NuGet.ProjectModel.PackageSpec).Name;
            default(NuGet.ProjectModel.PackageSpec).Name = default(string);
            _ = default(NuGet.ProjectModel.PackageSpec).RestoreMetadata;
            default(NuGet.ProjectModel.PackageSpec).RestoreMetadata = default(NuGet.ProjectModel.ProjectRestoreMetadata);
            _ = default(NuGet.ProjectModel.PackageSpec).RestoreSettings;
            default(NuGet.ProjectModel.PackageSpec).RestoreSettings = default(NuGet.ProjectModel.ProjectRestoreSettings);
            _ = default(NuGet.ProjectModel.PackageSpec).RuntimeGraph;
            default(NuGet.ProjectModel.PackageSpec).RuntimeGraph = default(NuGet.RuntimeModel.RuntimeGraph);
            _ = default(NuGet.ProjectModel.PackageSpec).TargetFrameworks;
            _ = default(NuGet.ProjectModel.PackageSpec).Version;
            default(NuGet.ProjectModel.PackageSpec).Version = default(NuGet.Versioning.NuGetVersion);
            _ = default(NuGet.ProjectModel.PackageSpec).Equals(default(object));
            _ = default(NuGet.ProjectModel.PackageSpec).GetHashCode();
            _ = NuGet.ProjectModel.PackageSpec.DefaultVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0029_NuGet_ProjectModel_PackageSpecExtensions()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackageSpecExtensions);
            _ = NuGet.ProjectModel.PackageSpecExtensions.GetNearestTargetFramework(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Frameworks.NuGetFramework), default(string?));
            _ = NuGet.ProjectModel.PackageSpecExtensions.GetRestoreMetadataFramework(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Frameworks.NuGetFramework));
            _ = NuGet.ProjectModel.PackageSpecExtensions.GetRestoreMetadataFramework(default(NuGet.ProjectModel.PackageSpec), default(string?));
            _ = NuGet.ProjectModel.PackageSpecExtensions.GetTargetFramework(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Frameworks.NuGetFramework));
            _ = NuGet.ProjectModel.PackageSpecExtensions.GetTargetFramework(default(NuGet.ProjectModel.PackageSpec), default(string?));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0030_NuGet_ProjectModel_PackageSpecOperations()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackageSpecOperations);
            NuGet.ProjectModel.PackageSpecOperations.AddOrUpdateDependency(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Packaging.Core.PackageDependency));
            NuGet.ProjectModel.PackageSpecOperations.AddOrUpdateDependency(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Packaging.Core.PackageDependency), default(System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>));
            NuGet.ProjectModel.PackageSpecOperations.AddOrUpdateDependency(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Packaging.Core.PackageDependency), default(System.Collections.Generic.IEnumerable<string>));
            NuGet.ProjectModel.PackageSpecOperations.AddOrUpdateDependency(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Packaging.Core.PackageIdentity));
            NuGet.ProjectModel.PackageSpecOperations.AddOrUpdateDependency(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Packaging.Core.PackageIdentity), default(System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>));
            NuGet.ProjectModel.PackageSpecOperations.AddOrUpdateDependency(default(NuGet.ProjectModel.PackageSpec), default(NuGet.Packaging.Core.PackageIdentity), default(System.Collections.Generic.IEnumerable<string>));
            _ = NuGet.ProjectModel.PackageSpecOperations.HasPackage(default(NuGet.ProjectModel.PackageSpec), default(string));
            NuGet.ProjectModel.PackageSpecOperations.RemoveDependency(default(NuGet.ProjectModel.PackageSpec), default(string));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0031_NuGet_ProjectModel_PackageSpecReferenceDependencyProvider()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackageSpecReferenceDependencyProvider);
            _ = new NuGet.ProjectModel.PackageSpecReferenceDependencyProvider(default(System.Collections.Generic.IEnumerable<NuGet.ProjectModel.ExternalProjectReference>), default(NuGet.Common.ILogger));
            _ = new NuGet.ProjectModel.PackageSpecReferenceDependencyProvider(default(System.Collections.Generic.IEnumerable<NuGet.ProjectModel.ExternalProjectReference>), default(NuGet.Common.ILogger), default(bool));
            _ = default(NuGet.ProjectModel.PackageSpecReferenceDependencyProvider).GetLibrary(default(NuGet.LibraryModel.LibraryRange), default(NuGet.Frameworks.NuGetFramework));
            _ = default(NuGet.ProjectModel.PackageSpecReferenceDependencyProvider).GetLibrary(default(NuGet.LibraryModel.LibraryRange), default(NuGet.Frameworks.NuGetFramework), default(string));
            _ = default(NuGet.ProjectModel.PackageSpecReferenceDependencyProvider).SupportsType(default(NuGet.LibraryModel.LibraryDependencyTarget));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0032_NuGet_ProjectModel_PackageSpecUtility()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackageSpecUtility);
            _ = NuGet.ProjectModel.PackageSpecUtility.IsSnapshotVersion(default(string?));
            _ = NuGet.ProjectModel.PackageSpecUtility.SpecifySnapshot(default(string), default(string?));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0033_NuGet_ProjectModel_PackageSpecWriter()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackageSpecWriter);
            _ = new NuGet.ProjectModel.PackageSpecWriter();
            NuGet.ProjectModel.PackageSpecWriter.Write(default(NuGet.ProjectModel.PackageSpec), default(NuGet.RuntimeModel.IObjectWriter));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0034_NuGet_ProjectModel_PackagesConfigProjectRestoreMetadata()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata);
            _ = new NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata();
            _ = default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).Equals(default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata?));
            _ = default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).PackagesConfigPath;
            default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).PackagesConfigPath = default(string?);
            _ = default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).RepositoryPath;
            default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).RepositoryPath = default(string?);
            _ = default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).Clone();
            _ = default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).Equals(default(object?));
            _ = default(NuGet.ProjectModel.PackagesConfigProjectRestoreMetadata).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0035_NuGet_ProjectModel_PackagesLockFile()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackagesLockFile);
            _ = new NuGet.ProjectModel.PackagesLockFile();
            _ = new NuGet.ProjectModel.PackagesLockFile(default(int));
            _ = default(NuGet.ProjectModel.PackagesLockFile).Equals(default(NuGet.ProjectModel.PackagesLockFile));
            _ = default(NuGet.ProjectModel.PackagesLockFile).Path;
            default(NuGet.ProjectModel.PackagesLockFile).Path = default(string);
            _ = default(NuGet.ProjectModel.PackagesLockFile).Targets;
            default(NuGet.ProjectModel.PackagesLockFile).Targets = default(System.Collections.Generic.IList<NuGet.ProjectModel.PackagesLockFileTarget>);
            _ = default(NuGet.ProjectModel.PackagesLockFile).Version;
            default(NuGet.ProjectModel.PackagesLockFile).Version = default(int);
            _ = default(NuGet.ProjectModel.PackagesLockFile).Equals(default(object));
            _ = default(NuGet.ProjectModel.PackagesLockFile).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0036_NuGet_ProjectModel_PackagesLockFileFormat()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackagesLockFileFormat);
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Parse(default(string), default(NuGet.Common.ILogger), default(string));
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Parse(default(string), default(string));
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Read(default(System.IO.Stream), default(NuGet.Common.ILogger), default(string));
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Read(default(System.IO.TextReader), default(NuGet.Common.ILogger), default(string));
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Read(default(string));
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Read(default(string), default(NuGet.Common.ILogger));
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Render(default(NuGet.ProjectModel.PackagesLockFile));
            NuGet.ProjectModel.PackagesLockFileFormat.Write(default(System.IO.Stream), default(NuGet.ProjectModel.PackagesLockFile));
            NuGet.ProjectModel.PackagesLockFileFormat.Write(default(System.IO.TextWriter), default(NuGet.ProjectModel.PackagesLockFile));
            NuGet.ProjectModel.PackagesLockFileFormat.Write(default(string), default(NuGet.ProjectModel.PackagesLockFile));
            _ = NuGet.ProjectModel.PackagesLockFileFormat.LockFileName;
            _ = NuGet.ProjectModel.PackagesLockFileFormat.PackagesLockFileVersion;
            _ = NuGet.ProjectModel.PackagesLockFileFormat.Version;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0037_NuGet_ProjectModel_PackagesLockFileTarget()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackagesLockFileTarget);
            _ = new NuGet.ProjectModel.PackagesLockFileTarget();
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).Dependencies;
            default(NuGet.ProjectModel.PackagesLockFileTarget).Dependencies = default(System.Collections.Generic.IList<NuGet.ProjectModel.LockFileDependency>);
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).Equals(default(NuGet.ProjectModel.PackagesLockFileTarget));
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).Name;
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).RuntimeIdentifier;
            default(NuGet.ProjectModel.PackagesLockFileTarget).RuntimeIdentifier = default(string);
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).TargetAlias;
            default(NuGet.ProjectModel.PackagesLockFileTarget).TargetAlias = default(string);
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).TargetFramework;
            default(NuGet.ProjectModel.PackagesLockFileTarget).TargetFramework = default(NuGet.Frameworks.NuGetFramework);
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).Equals(default(object));
            _ = default(NuGet.ProjectModel.PackagesLockFileTarget).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0038_NuGet_ProjectModel_PackagesLockFileUtilities()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackagesLockFileUtilities);
            _ = NuGet.ProjectModel.PackagesLockFileUtilities.GetNuGetLockFilePath(default(NuGet.ProjectModel.PackageSpec));
            _ = NuGet.ProjectModel.PackagesLockFileUtilities.GetNuGetLockFilePath(default(string), default(string));
            _ = NuGet.ProjectModel.PackagesLockFileUtilities.IsLockFileStillValid(default(NuGet.ProjectModel.PackagesLockFile), default(NuGet.ProjectModel.PackagesLockFile));
            _ = NuGet.ProjectModel.PackagesLockFileUtilities.IsLockFileValid(default(NuGet.ProjectModel.DependencyGraphSpec), default(NuGet.ProjectModel.PackagesLockFile));
            _ = NuGet.ProjectModel.PackagesLockFileUtilities.IsNuGetLockFileEnabled(default(NuGet.ProjectModel.PackageSpec));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0038a_NuGet_ProjectModel_PackagesLockFileUtilities_LockFileValidityWithMatchedResults()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.PackagesLockFileUtilities.LockFileValidityWithMatchedResults);
            _ = new NuGet.ProjectModel.PackagesLockFileUtilities.LockFileValidityWithMatchedResults(default(bool), default(System.Collections.Generic.IReadOnlyList<System.Collections.Generic.KeyValuePair<NuGet.ProjectModel.LockFileDependency, NuGet.ProjectModel.LockFileDependency>>));
            _ = default(NuGet.ProjectModel.PackagesLockFileUtilities.LockFileValidityWithMatchedResults).IsValid;
            _ = default(NuGet.ProjectModel.PackagesLockFileUtilities.LockFileValidityWithMatchedResults).MatchedDependencies;
            _ = NuGet.ProjectModel.PackagesLockFileUtilities.LockFileValidityWithMatchedResults.Invalid;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0039_NuGet_ProjectModel_ProjectFileDependencyGroup()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectFileDependencyGroup);
            _ = new NuGet.ProjectModel.ProjectFileDependencyGroup(default(string), default(System.Collections.Generic.IEnumerable<string>));
            _ = default(NuGet.ProjectModel.ProjectFileDependencyGroup).Dependencies;
            _ = default(NuGet.ProjectModel.ProjectFileDependencyGroup).Equals(default(NuGet.ProjectModel.ProjectFileDependencyGroup?));
            _ = default(NuGet.ProjectModel.ProjectFileDependencyGroup).FrameworkName;
            _ = default(NuGet.ProjectModel.ProjectFileDependencyGroup).Equals(default(object?));
            _ = default(NuGet.ProjectModel.ProjectFileDependencyGroup).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0040_NuGet_ProjectModel_ProjectLockFile_LockFileDependencyComparerWithoutContentHash()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectLockFile.LockFileDependencyComparerWithoutContentHash);
            _ = new NuGet.ProjectModel.ProjectLockFile.LockFileDependencyComparerWithoutContentHash();
            _ = default(NuGet.ProjectModel.ProjectLockFile.LockFileDependencyComparerWithoutContentHash).Equals(default(NuGet.ProjectModel.LockFileDependency), default(NuGet.ProjectModel.LockFileDependency));
            _ = default(NuGet.ProjectModel.ProjectLockFile.LockFileDependencyComparerWithoutContentHash).GetHashCode(default(NuGet.ProjectModel.LockFileDependency));
            _ = NuGet.ProjectModel.ProjectLockFile.LockFileDependencyComparerWithoutContentHash.Default;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0041_NuGet_ProjectModel_ProjectRestoreMetadata()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectRestoreMetadata);
            _ = new NuGet.ProjectModel.ProjectRestoreMetadata();
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).CacheFilePath;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).CacheFilePath = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageFloatingVersionsEnabled;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageFloatingVersionsEnabled = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageTransitivePinningEnabled;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageTransitivePinningEnabled = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageVersionOverrideDisabled;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageVersionOverrideDisabled = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageVersionsEnabled;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).CentralPackageVersionsEnabled = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ConfigFilePaths;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ConfigFilePaths = default(System.Collections.Generic.IList<string>);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).CrossTargeting;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).CrossTargeting = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).Equals(default(NuGet.ProjectModel.ProjectRestoreMetadata));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).FallbackFolders;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).FallbackFolders = default(System.Collections.Generic.IList<string>);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).Files;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).Files = default(System.Collections.Generic.IList<NuGet.ProjectModel.ProjectRestoreMetadataFile>);
            new ProjectRestoreMetadataAccessor().CallFillClone(default(NuGet.ProjectModel.ProjectRestoreMetadata));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).LegacyPackagesDirectory;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).LegacyPackagesDirectory = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).OriginalTargetFrameworks;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).OriginalTargetFrameworks = default(System.Collections.Generic.IList<string>);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).OutputPath;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).OutputPath = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).PackagesPath;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).PackagesPath = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectJsonPath;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectJsonPath = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectName;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectName = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectPath;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectPath = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectStyle;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectStyle = default(NuGet.ProjectModel.ProjectStyle);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectUniqueName;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectUniqueName = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectWideWarningProperties;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ProjectWideWarningProperties = default(NuGet.ProjectModel.WarningProperties);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).RestoreAuditProperties;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).RestoreAuditProperties = default(NuGet.ProjectModel.RestoreAuditProperties);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).RestoreLockProperties;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).RestoreLockProperties = default(NuGet.ProjectModel.RestoreLockProperties);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).SdkAnalysisLevel;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).SdkAnalysisLevel = default(NuGet.Versioning.NuGetVersion);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).SkipContentFileWrite;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).SkipContentFileWrite = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).Sources;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).Sources = default(System.Collections.Generic.IList<NuGet.Configuration.PackageSource>);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).TargetFrameworks;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).TargetFrameworks = default(System.Collections.Generic.IList<NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo>);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).UseLegacyDependencyResolver;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).UseLegacyDependencyResolver = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).UsingMicrosoftNETSdk;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).UsingMicrosoftNETSdk = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).ValidateRuntimeAssets;
            default(NuGet.ProjectModel.ProjectRestoreMetadata).ValidateRuntimeAssets = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).Equals(default(object));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).GetHashCode();
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadata).Clone();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0042_NuGet_ProjectModel_ProjectRestoreMetadataFile()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectRestoreMetadataFile);
            _ = new NuGet.ProjectModel.ProjectRestoreMetadataFile(default(string), default(string));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).AbsolutePath;
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).Clone();
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).CompareTo(default(NuGet.ProjectModel.ProjectRestoreMetadataFile?));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).Equals(default(NuGet.ProjectModel.ProjectRestoreMetadataFile?));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).PackagePath;
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).Equals(default(object?));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).GetHashCode();
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFile).ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0043_NuGet_ProjectModel_ProjectRestoreMetadataFrameworkInfo()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo);
            _ = new NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo();
            _ = new NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo(default(NuGet.Frameworks.NuGetFramework));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).Clone();
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).Equals(default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).FrameworkName;
            default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).FrameworkName = default(NuGet.Frameworks.NuGetFramework);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).ProjectReferences;
            default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).ProjectReferences = default(System.Collections.Generic.IList<NuGet.ProjectModel.ProjectRestoreReference>);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).TargetAlias;
            default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).TargetAlias = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).Equals(default(object));
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).GetHashCode();
            _ = default(NuGet.ProjectModel.ProjectRestoreMetadataFrameworkInfo).ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0044_NuGet_ProjectModel_ProjectRestoreReference()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectRestoreReference);
            _ = new NuGet.ProjectModel.ProjectRestoreReference();
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).Clone();
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).Equals(default(NuGet.ProjectModel.ProjectRestoreReference));
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).ExcludeAssets;
            default(NuGet.ProjectModel.ProjectRestoreReference).ExcludeAssets = default(NuGet.LibraryModel.LibraryIncludeFlags);
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).IncludeAssets;
            default(NuGet.ProjectModel.ProjectRestoreReference).IncludeAssets = default(NuGet.LibraryModel.LibraryIncludeFlags);
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).PrivateAssets;
            default(NuGet.ProjectModel.ProjectRestoreReference).PrivateAssets = default(NuGet.LibraryModel.LibraryIncludeFlags);
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).ProjectPath;
            default(NuGet.ProjectModel.ProjectRestoreReference).ProjectPath = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).ProjectUniqueName;
            default(NuGet.ProjectModel.ProjectRestoreReference).ProjectUniqueName = default(string);
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).Equals(default(object));
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).GetHashCode();
            _ = default(NuGet.ProjectModel.ProjectRestoreReference).ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0045_NuGet_ProjectModel_ProjectRestoreSettings()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectRestoreSettings);
            _ = new NuGet.ProjectModel.ProjectRestoreSettings();
            _ = default(NuGet.ProjectModel.ProjectRestoreSettings).Clone();
            _ = default(NuGet.ProjectModel.ProjectRestoreSettings).Equals(default(NuGet.ProjectModel.ProjectRestoreSettings?));
            _ = default(NuGet.ProjectModel.ProjectRestoreSettings).HideWarningsAndErrors;
            default(NuGet.ProjectModel.ProjectRestoreSettings).HideWarningsAndErrors = default(bool);
            _ = default(NuGet.ProjectModel.ProjectRestoreSettings).SdkVersion;
            default(NuGet.ProjectModel.ProjectRestoreSettings).SdkVersion = default(NuGet.Versioning.NuGetVersion?);
            _ = default(NuGet.ProjectModel.ProjectRestoreSettings).Equals(default(object?));
            _ = default(NuGet.ProjectModel.ProjectRestoreSettings).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0046_NuGet_ProjectModel_ProjectStyle()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ProjectStyle);
            _ = NuGet.ProjectModel.ProjectStyle.Unknown;
            _ = NuGet.ProjectModel.ProjectStyle.ProjectJson;
            _ = NuGet.ProjectModel.ProjectStyle.PackageReference;
            _ = NuGet.ProjectModel.ProjectStyle.DotnetCliTool;
            _ = NuGet.ProjectModel.ProjectStyle.Standalone;
            _ = NuGet.ProjectModel.ProjectStyle.PackagesConfig;
            _ = NuGet.ProjectModel.ProjectStyle.DotnetToolReference;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0047_NuGet_ProjectModel_RestoreAuditProperties()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.RestoreAuditProperties);
            _ = new NuGet.ProjectModel.RestoreAuditProperties();
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).AuditLevel;
            default(NuGet.ProjectModel.RestoreAuditProperties).AuditLevel = default(string?);
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).AuditMode;
            default(NuGet.ProjectModel.RestoreAuditProperties).AuditMode = default(string?);
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).EnableAudit;
            default(NuGet.ProjectModel.RestoreAuditProperties).EnableAudit = default(string?);
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).Equals(default(NuGet.ProjectModel.RestoreAuditProperties?));
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).SuppressedAdvisories;
            default(NuGet.ProjectModel.RestoreAuditProperties).SuppressedAdvisories = default(System.Collections.Generic.HashSet<string>?);
            NuGet.Protocol.PackageVulnerabilitySeverity outValue0 = default(NuGet.Protocol.PackageVulnerabilitySeverity);
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).TryParseAuditLevel(out outValue0);
            bool outValue1 = default(bool);
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).TryParseEnableAudit(out outValue1);
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).Equals(default(object?));
            _ = default(NuGet.ProjectModel.RestoreAuditProperties).GetHashCode();
            _ = default(NuGet.ProjectModel.RestoreAuditProperties) != default(NuGet.ProjectModel.RestoreAuditProperties);
            _ = default(NuGet.ProjectModel.RestoreAuditProperties) == default(NuGet.ProjectModel.RestoreAuditProperties);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0048_NuGet_ProjectModel_RestoreLockProperties()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.RestoreLockProperties);
            _ = new NuGet.ProjectModel.RestoreLockProperties();
            _ = new NuGet.ProjectModel.RestoreLockProperties(default(string?), default(string?), default(bool));
            _ = default(NuGet.ProjectModel.RestoreLockProperties).Clone();
            _ = default(NuGet.ProjectModel.RestoreLockProperties).Equals(default(NuGet.ProjectModel.RestoreLockProperties?));
            _ = default(NuGet.ProjectModel.RestoreLockProperties).NuGetLockFilePath;
            _ = default(NuGet.ProjectModel.RestoreLockProperties).RestoreLockedMode;
            _ = default(NuGet.ProjectModel.RestoreLockProperties).RestorePackagesWithLockFile;
            _ = default(NuGet.ProjectModel.RestoreLockProperties).Equals(default(object?));
            _ = default(NuGet.ProjectModel.RestoreLockProperties).GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0049_NuGet_ProjectModel_TargetFrameworkInformation()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.TargetFrameworkInformation);
            _ = new NuGet.ProjectModel.TargetFrameworkInformation();
            _ = new NuGet.ProjectModel.TargetFrameworkInformation(default(NuGet.ProjectModel.TargetFrameworkInformation));
            _ = new NuGet.ProjectModel.TargetFrameworkInformation()
            {
                AssetTargetFallback = default(bool),
                CentralPackageVersions = default(System.Collections.Generic.IReadOnlyDictionary<string, NuGet.LibraryModel.CentralPackageVersion>),
                Dependencies = default(System.Collections.Immutable.ImmutableArray<NuGet.LibraryModel.LibraryDependency>),
                DownloadDependencies = default(System.Collections.Immutable.ImmutableArray<NuGet.LibraryModel.DownloadDependency>),
                FrameworkName = default(NuGet.Frameworks.NuGetFramework),
                FrameworkReferences = default(System.Collections.Generic.IReadOnlyCollection<NuGet.LibraryModel.FrameworkDependency>),
                Imports = default(System.Collections.Immutable.ImmutableArray<NuGet.Frameworks.NuGetFramework>),
                PackagesToPrune = default(System.Collections.Generic.IReadOnlyDictionary<string, NuGet.LibraryModel.PrunePackageReference>),
                RuntimeIdentifierGraphPath = default(string),
                TargetAlias = default(string),
                Warn = default(bool)
            };
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).AssetTargetFallback;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).CentralPackageVersions;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).Dependencies;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).DownloadDependencies;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).Equals(default(NuGet.ProjectModel.TargetFrameworkInformation));
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).FrameworkName;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).FrameworkReferences;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).Imports;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).PackagesToPrune;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).RuntimeIdentifierGraphPath;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).TargetAlias;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).Warn;
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).Equals(default(object));
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).GetHashCode();
            _ = default(NuGet.ProjectModel.TargetFrameworkInformation).ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0050_NuGet_ProjectModel_ToolPathResolver()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.ToolPathResolver);
            _ = new NuGet.ProjectModel.ToolPathResolver(default(string));
            _ = new NuGet.ProjectModel.ToolPathResolver(default(string), default(bool));
            _ = default(NuGet.ProjectModel.ToolPathResolver).GetBestToolDirectoryPath(default(string), default(NuGet.Versioning.VersionRange), default(NuGet.Frameworks.NuGetFramework));
            _ = default(NuGet.ProjectModel.ToolPathResolver).GetLockFilePath(default(string), default(NuGet.Versioning.NuGetVersion), default(NuGet.Frameworks.NuGetFramework));
            _ = default(NuGet.ProjectModel.ToolPathResolver).GetLockFilePath(default(string));
            _ = default(NuGet.ProjectModel.ToolPathResolver).GetToolDirectoryPath(default(string), default(NuGet.Versioning.NuGetVersion), default(NuGet.Frameworks.NuGetFramework));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0051_NuGet_ProjectModel_WarningProperties()
    {
        try
        {
            _ = typeof(NuGet.ProjectModel.WarningProperties);
            _ = new NuGet.ProjectModel.WarningProperties();
            _ = new NuGet.ProjectModel.WarningProperties(default(System.Collections.Generic.ISet<NuGet.Common.NuGetLogCode>), default(System.Collections.Generic.ISet<NuGet.Common.NuGetLogCode>), default(bool), default(System.Collections.Generic.ISet<NuGet.Common.NuGetLogCode>));
            _ = default(NuGet.ProjectModel.WarningProperties).AllWarningsAsErrors;
            default(NuGet.ProjectModel.WarningProperties).AllWarningsAsErrors = default(bool);
            _ = default(NuGet.ProjectModel.WarningProperties).Clone();
            _ = default(NuGet.ProjectModel.WarningProperties).Equals(default(NuGet.ProjectModel.WarningProperties?));
            _ = default(NuGet.ProjectModel.WarningProperties).NoWarn;
            _ = default(NuGet.ProjectModel.WarningProperties).WarningsAsErrors;
            _ = default(NuGet.ProjectModel.WarningProperties).WarningsNotAsErrors;
            _ = default(NuGet.ProjectModel.WarningProperties).Equals(default(object?));
            _ = default(NuGet.ProjectModel.WarningProperties).GetHashCode();
            _ = NuGet.ProjectModel.WarningProperties.GetWarningProperties(default(string?), default(System.Collections.Immutable.ImmutableArray<NuGet.Common.NuGetLogCode>), default(System.Collections.Immutable.ImmutableArray<NuGet.Common.NuGetLogCode>), default(System.Collections.Immutable.ImmutableArray<NuGet.Common.NuGetLogCode>));
            _ = NuGet.ProjectModel.WarningProperties.GetWarningProperties(default(string?), default(string?), default(string?), default(string?));
        }
        catch
        {
        }
    }

    private sealed class LockFileItemAccessor : NuGet.ProjectModel.LockFileItem
    {
        public LockFileItemAccessor(string path) : base(path)
        {
        }

        public string CallGetProperty(string name) => GetProperty(name);

        public void CallSetProperty(string name, string value) => SetProperty(name, value);
    }

    private sealed class ProjectRestoreMetadataAccessor : NuGet.ProjectModel.ProjectRestoreMetadata
    {
        public void CallFillClone(NuGet.ProjectModel.ProjectRestoreMetadata clone) => FillClone(clone);
    }
}
