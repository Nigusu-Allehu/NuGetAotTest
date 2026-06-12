#pragma warning disable

using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using NuGet.Commands;
using NuGet.Commands.Restore;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Frameworks;
using NuGet.LibraryModel;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.Packaging.Signing;
using NuGet.ProjectModel;
using NuGet.Protocol;
using NuGet.Protocol.Core.Types;
using NuGet.Versioning;

NuGetCommandsApiExerciser.ExerciseAll();

internal static class NuGetCommandsApiExerciser
{
    public static void ExerciseAll()
    {
        ExerciseAddClientCertArgs();
        ExerciseAddClientCertRunner();
        ExerciseAddSourceArgs();
        ExerciseAddSourceRunner();
        ExerciseAssetTargetFallbackUtility();
        ExerciseBuildAssetsUtils();
        ExerciseClientCertArgsExtensions();
        ExerciseCommandException();
        ExerciseCompatibilityCheckResult();
        ExerciseCompatibilityIssue();
        ExerciseCompatibilityIssueType();
        ExerciseContentMetadata();
        ExerciseDeleteRunner();
        ExerciseDependencyGraphFileRequestProvider();
        ExerciseDependencyGraphSpecRequestProvider();
        ExerciseDiagnosticUtility();
        ExerciseDisableSourceArgs();
        ExerciseDisableSourceRunner();
        ExerciseDownloadDependencyResolutionResult();
        ExerciseEnableSourceArgs();
        ExerciseEnableSourceRunner();
        ExerciseIClientCertArgsWithConfigFile();
        ExerciseIClientCertArgsWithFileData();
        ExerciseIClientCertArgsWithForce();
        ExerciseIClientCertArgsWithPackageSource();
        ExerciseIClientCertArgsWithStoreData();
        ExerciseIListCommandRunner();
        ExerciseILocalsCommandRunner();
        ExerciseIMSBuildItem();
        ExerciseIPreLoadedRestoreRequestProvider();
        ExerciseIProjectFactory();
        ExerciseIRestoreProgressReporter();
        ExerciseIRestoreRequestProvider();
        ExerciseIRestoreResult();
        ExerciseIRestoreTargetGraph();
        ExerciseISignCommandRunner();
        ExerciseITrustedSignersCommandRunner();
        ExerciseIVerifyCommandRunner();
        ExerciseIndexedRestoreTargetGraph();
        ExerciseListArgs();
        ExerciseListArgs_Log();
        ExerciseListClientCertArgs();
        ExerciseListClientCertRunner();
        ExerciseListCommandRunner();
        ExerciseListSourceArgs();
        ExerciseListSourceRunner();
        ExerciseLocalsArgs();
        ExerciseLocalsArgs_Log();
        ExerciseLocalsCommandRunner();
        ExerciseLockFileBuilder();
        ExerciseLockFileBuilderCache();
        ExerciseLockFileUtils();
        ExerciseMSBuildItem();
        ExerciseMSBuildOutputFile();
        ExerciseMSBuildPackTargetArgs();
        ExerciseMSBuildProjectFactory();
        ExerciseMSBuildProjectFrameworkUtility();
        ExerciseMSBuildRestoreItemGroup();
        ExerciseMSBuildRestoreUtility();
        ExerciseNoOpRestoreResult();
        ExerciseNoOpRestoreUtilities();
        ExerciseOriginalCaseGlobalPackageFolder();
        ExerciseOutputLibFile();
        ExercisePackArgs();
        ExercisePackCollectorLogger();
        ExercisePackCommand_PackageSpecificWarningProperties();
        ExercisePackCommandRunner();
        ExercisePackCommandRunner_CreateProjectFactory();
        ExercisePackageSourceProviderExtensions();
        ExercisePackagesLockFileBuilder();
        ExercisePushRunner();
        ExerciseRemoveClientCertArgs();
        ExerciseRemoveClientCertRunner();
        ExerciseRemoveSourceArgs();
        ExerciseRemoveSourceRunner();
        ExerciseRequestRuntimeUtility();
        ExerciseResolvedDependencyKey();
        ExerciseResolverConflict();
        ExerciseResolverRequest();
        ExerciseRestore_IItem();
        ExerciseRestore_IProject();
        ExerciseRestore_ITargetFramework();
        ExerciseRestore_Utility_PackageSpecFactory();
        ExerciseRestoreArgs();
        ExerciseRestoreCollectorLogger();
        ExerciseRestoreCommand();
        ExerciseRestoreCommandException();
        ExerciseRestoreCommandProviders();
        ExerciseRestoreCommandProvidersCache();
        ExerciseRestoreRequest();
        ExerciseRestoreResult();
        ExerciseRestoreResultPair();
        ExerciseRestoreRunner();
        ExerciseRestoreSpecException();
        ExerciseRestoreSummary();
        ExerciseRestoreSummaryRequest();
        ExerciseRestoreTargetGraph();
        ExerciseSignArgs();
        ExerciseSignCommand_IPasswordProvider();
        ExerciseSignCommandException();
        ExerciseSignCommandRunner();
        ExerciseSourceRepositoryDependencyProvider();
        ExerciseSourcesAction();
        ExerciseSourcesListFormat();
        ExerciseSpecValidationUtility();
        ExerciseSymbolPackageFormat();
        ExerciseToolRestoreUtility();
        ExerciseTrustedSignerActionsProvider();
        ExerciseTrustedSignersArgs();
        ExerciseTrustedSignersArgs_TrustedSignersAction();
        ExerciseTrustedSignersCommandRunner();
        ExerciseUpdateClientCertArgs();
        ExerciseUpdateClientCertRunner();
        ExerciseUpdateSourceArgs();
        ExerciseUpdateSourceRunner();
        ExerciseVerifyArgs();
        ExerciseVerifyArgs_Verification();
        ExerciseVerifyCommandRunner();

        Console.WriteLine("NuGet.Commands AOT exerciser completed.");
    }

    private static T Any<T>() => default!;

    private static void Try(Action action)
    {
        try
        {
            action();
        }
        catch
        {
        }
    }

    private sealed class CommandExceptionAccessor : CommandException
    {
        public CommandExceptionAccessor(SerializationInfo info, StreamingContext context) : base(info, context)
        {
        }
    }

    private sealed class RestoreCollectorLoggerAccessor : RestoreCollectorLogger
    {
        public RestoreCollectorLoggerAccessor() : base(NullLogger.Instance)
        {
        }

        public bool CallDisplayMessage(IRestoreLogMessage message) => DisplayMessage(message);
    }

    private sealed class RestoreResultAccessor : RestoreResult
    {
        public RestoreResultAccessor() : base(false, Any<IEnumerable<RestoreTargetGraph>>(), Any<IEnumerable<CompatibilityCheckResult>>(), Any<IEnumerable<MSBuildOutputFile>>(), Any<LockFile>(), Any<LockFile>(), Any<string>(), Any<CacheFile>(), Any<string>(), Any<string>(), Any<PackagesLockFile>(), Any<string>(), Any<DependencyGraphSpec>(), Any<ProjectStyle>(), Any<TimeSpan>())
        {
        }

        public string? GetCacheFilePath() => CacheFilePath;
    }

    private static void ExerciseAddClientCertArgs()
    {
        _ = typeof(NuGet.Commands.AddClientCertArgs);
        Try(() => _ = new NuGet.Commands.AddClientCertArgs());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().Configfile);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().Configfile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().FindBy);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().FindBy = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().FindValue);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().FindValue = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().Force);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().Force = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().PackageSource);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().PackageSource = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().Password);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().Password = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().Path);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().Path = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().StoreLocation);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().StoreLocation = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().StoreName);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().StoreName = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddClientCertArgs>().StorePasswordInClearText);
        Try(() => Any<NuGet.Commands.AddClientCertArgs>().StorePasswordInClearText = Any<bool>());
    }

    private static void ExerciseAddClientCertRunner()
    {
        _ = typeof(NuGet.Commands.AddClientCertRunner);
        Try(() => NuGet.Commands.AddClientCertRunner.Run(Any<NuGet.Commands.AddClientCertArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseAddSourceArgs()
    {
        _ = typeof(NuGet.Commands.AddSourceArgs);
        Try(() => _ = new NuGet.Commands.AddSourceArgs());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().AllowInsecureConnections);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().AllowInsecureConnections = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().Configfile);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().Configfile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().Name);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().Name = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().Password);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().Password = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().ProtocolVersion);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().ProtocolVersion = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().Source);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().Source = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().StorePasswordInClearText);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().StorePasswordInClearText = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().Username);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().Username = Any<string>());
        Try(() => _ = Any<NuGet.Commands.AddSourceArgs>().ValidAuthenticationTypes);
        Try(() => Any<NuGet.Commands.AddSourceArgs>().ValidAuthenticationTypes = Any<string>());
    }

    private static void ExerciseAddSourceRunner()
    {
        _ = typeof(NuGet.Commands.AddSourceRunner);
        Try(() => NuGet.Commands.AddSourceRunner.Run(Any<NuGet.Commands.AddSourceArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseAssetTargetFallbackUtility()
    {
        _ = typeof(NuGet.Commands.AssetTargetFallbackUtility);
        Try(() => NuGet.Commands.AssetTargetFallbackUtility.EnsureValidFallback(Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>(), Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>(), Any<string>()));
        Try(() => _ = NuGet.Commands.AssetTargetFallbackUtility.GetFallbackFramework(Any<NuGet.Frameworks.NuGetFramework>(), Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>(), Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>()));
        Try(() => _ = NuGet.Commands.AssetTargetFallbackUtility.GetFallbackFrameworkInformation(Any<NuGet.Frameworks.NuGetFramework>(), Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>(), Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>()));
        Try(() => _ = NuGet.Commands.AssetTargetFallbackUtility.GetInvalidFallbackCombinationMessage(Any<string>()));
        Try(() => _ = NuGet.Commands.AssetTargetFallbackUtility.AssetTargetFallback);
    }

    private static void ExerciseBuildAssetsUtils()
    {
        _ = typeof(NuGet.Commands.BuildAssetsUtils);
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.PropsExtension);
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.TargetsExtension);
        Try(() => NuGet.Commands.BuildAssetsUtils.AddNuGetProperties(Any<System.Xml.Linq.XDocument>(), Any<System.Collections.Generic.IEnumerable<string>>(), Any<string>(), Any<NuGet.ProjectModel.ProjectStyle>(), Any<string>(), Any<bool>()));
        Try(() => NuGet.Commands.BuildAssetsUtils.AddNuGetPropertiesToFirstImport(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.MSBuildOutputFile>>(), Any<System.Collections.Generic.IEnumerable<string>>(), Any<string>(), Any<NuGet.ProjectModel.ProjectStyle>(), Any<string>(), Any<bool>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GenerateContentFilesItem(Any<string>(), Any<NuGet.ProjectModel.LockFileContentFile>(), Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GenerateEmptyImportsFile());
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GenerateImport(Any<string>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GenerateMSBuildFile(Any<System.Collections.Generic.List<NuGet.Commands.MSBuildRestoreItemGroup>>(), Any<NuGet.ProjectModel.ProjectStyle>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GenerateMultiTargetFailureFiles(Any<string>(), Any<string>(), Any<NuGet.ProjectModel.ProjectStyle>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GenerateMultiTargetFrameworkWarning());
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GenerateProperty(Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GetLanguage(Any<string>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GetMSBuildFilePath(Any<NuGet.ProjectModel.PackageSpec>(), Any<string>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GetMSBuildFilePathForPackageReferenceStyleProject(Any<NuGet.ProjectModel.PackageSpec>(), Any<string>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GetMSBuildOutputFiles(Any<NuGet.ProjectModel.PackageSpec>(), Any<NuGet.ProjectModel.LockFile>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreTargetGraph>>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Repositories.NuGetv3LocalRepository>>(), Any<NuGet.Commands.RestoreRequest>(), Any<string>(), Any<bool>(), Any<NuGet.Common.ILogger>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.GetPathWithMacros(Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.HasChanges(Any<System.Xml.Linq.XDocument>(), Any<string>(), Any<NuGet.Common.ILogger>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.ReadExisting(Any<string>(), Any<NuGet.Common.ILogger>()));
        Try(() => NuGet.Commands.BuildAssetsUtils.WriteFiles(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.MSBuildOutputFile>>(), Any<NuGet.Common.ILogger>()));
        Try(() => NuGet.Commands.BuildAssetsUtils.WriteXML(Any<string>(), Any<System.Xml.Linq.XDocument>()));
        Try(() => _ = NuGet.Commands.BuildAssetsUtils.MacroCandidates);
    }

    private static void ExerciseClientCertArgsExtensions()
    {
        _ = typeof(NuGet.Commands.ClientCertArgsExtensions);
        Try(() => _ = NuGet.Commands.ClientCertArgsExtensions.GetFindBy(Any<NuGet.Commands.IClientCertArgsWithStoreData>()));
        Try(() => _ = NuGet.Commands.ClientCertArgsExtensions.GetStoreLocation(Any<NuGet.Commands.IClientCertArgsWithStoreData>()));
        Try(() => _ = NuGet.Commands.ClientCertArgsExtensions.GetStoreName(Any<NuGet.Commands.IClientCertArgsWithStoreData>()));
        Try(() => _ = NuGet.Commands.ClientCertArgsExtensions.IsFileCertSettingsProvided(Any<NuGet.Commands.IClientCertArgsWithFileData>()));
        Try(() => _ = NuGet.Commands.ClientCertArgsExtensions.IsPackageSourceSettingProvided(Any<NuGet.Commands.IClientCertArgsWithPackageSource>()));
        Try(() => _ = NuGet.Commands.ClientCertArgsExtensions.IsStoreCertSettingsProvided(Any<NuGet.Commands.IClientCertArgsWithStoreData>()));
        Try(() => NuGet.Commands.ClientCertArgsExtensions.Validate(Any<NuGet.Commands.AddClientCertArgs>()));
        Try(() => NuGet.Commands.ClientCertArgsExtensions.Validate(Any<NuGet.Commands.RemoveClientCertArgs>()));
        Try(() => NuGet.Commands.ClientCertArgsExtensions.Validate(Any<NuGet.Commands.UpdateClientCertArgs>()));
    }

    private static void ExerciseCommandException()
    {
        _ = typeof(NuGet.Commands.CommandException);
        Try(() => _ = new NuGet.Commands.CommandException());
        Try(() => _ = new CommandExceptionAccessor(Any<SerializationInfo>(), Any<StreamingContext>()));
        Try(() => _ = new NuGet.Commands.CommandException(Any<string>(), Any<object[]>()));
        Try(() => _ = new NuGet.Commands.CommandException(Any<string>()));
        Try(() => _ = new NuGet.Commands.CommandException(Any<string>(), Any<System.Exception>()));
    }

    private static void ExerciseCompatibilityCheckResult()
    {
        _ = typeof(NuGet.Commands.CompatibilityCheckResult);
        Try(() => _ = new NuGet.Commands.CompatibilityCheckResult(Any<NuGet.Commands.RestoreTargetGraph>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.CompatibilityIssue>>()));
        Try(() => _ = Any<NuGet.Commands.CompatibilityCheckResult>().Graph);
        Try(() => _ = Any<NuGet.Commands.CompatibilityCheckResult>().Issues);
        Try(() => _ = Any<NuGet.Commands.CompatibilityCheckResult>().Success);
    }

    private static void ExerciseCompatibilityIssue()
    {
        _ = typeof(NuGet.Commands.CompatibilityIssue);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().AssemblyName);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().AvailableFrameworkRuntimePairs);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().AvailableFrameworks);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().Equals(Any<NuGet.Commands.CompatibilityIssue>()));
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().Format());
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().Framework);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().Package);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().RuntimeIdentifier);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().Type);
        Try(() => _ = Any<NuGet.Commands.CompatibilityIssue>().ToString());
        Try(() => _ = NuGet.Commands.CompatibilityIssue.IncompatiblePackage(Any<NuGet.Packaging.Core.PackageIdentity>(), Any<NuGet.Frameworks.NuGetFramework>(), Any<string>(), Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>()));
        Try(() => _ = NuGet.Commands.CompatibilityIssue.IncompatiblePackageWithDotnetTool(Any<NuGet.Packaging.Core.PackageIdentity>()));
        Try(() => _ = NuGet.Commands.CompatibilityIssue.IncompatibleProject(Any<NuGet.Packaging.Core.PackageIdentity>(), Any<NuGet.Frameworks.NuGetFramework>(), Any<string>(), Any<System.Collections.Generic.IEnumerable<NuGet.Frameworks.NuGetFramework>>()));
        Try(() => _ = NuGet.Commands.CompatibilityIssue.ReferenceAssemblyNotImplemented(Any<string>(), Any<NuGet.Packaging.Core.PackageIdentity>(), Any<NuGet.Frameworks.NuGetFramework>(), Any<string>()));
    }

    private static void ExerciseCompatibilityIssueType()
    {
        _ = typeof(NuGet.Commands.CompatibilityIssueType);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.IncompatiblePackageWithDotnetTool);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.PackageIncompatible);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.PackageToolsAssetsIncompatible);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.PackageTypeIncompatible);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.ProjectIncompatible);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.ProjectWithIncorrectDependencyCount);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.ReferenceAssemblyNotImplemented);
        Try(() => _ = NuGet.Commands.CompatibilityIssueType.ToolsPackageWithExtraPackageTypes);
    }

    private static void ExerciseContentMetadata()
    {
        _ = typeof(NuGet.Commands.ContentMetadata);
        NuGet.Commands.ContentMetadata value = Any<NuGet.Commands.ContentMetadata>();
        Try(() => _ = value.BuildAction);
        Try(() => value.BuildAction = Any<string>());
        Try(() => _ = new NuGet.Commands.ContentMetadata());
        Try(() => _ = value.CopyToOutput);
        Try(() => value.CopyToOutput = Any<string>());
        Try(() => _ = value.Flatten);
        Try(() => value.Flatten = Any<string>());
        Try(() => _ = value.Source);
        Try(() => value.Source = Any<string>());
        Try(() => _ = value.Target);
        Try(() => value.Target = Any<string>());
    }

    private static void ExerciseDeleteRunner()
    {
        _ = typeof(NuGet.Commands.DeleteRunner);
        Try(() => _ = NuGet.Commands.DeleteRunner.Run(Any<NuGet.Configuration.ISettings>(), Any<NuGet.Configuration.IPackageSourceProvider>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<bool>(), Any<bool>(), Any<System.Func<string, bool>>(), Any<NuGet.Common.ILogger>()));
    }

    private static void ExerciseDependencyGraphFileRequestProvider()
    {
        _ = typeof(NuGet.Commands.DependencyGraphFileRequestProvider);
        Try(() => _ = new NuGet.Commands.DependencyGraphFileRequestProvider(Any<NuGet.Commands.RestoreCommandProvidersCache>()));
        Try(() => _ = Any<NuGet.Commands.DependencyGraphFileRequestProvider>().CreateRequests(Any<string>(), Any<NuGet.Commands.RestoreArgs>()));
        Try(() => _ = Any<NuGet.Commands.DependencyGraphFileRequestProvider>().Supports(Any<string>()));
    }

    private static void ExerciseDependencyGraphSpecRequestProvider()
    {
        _ = typeof(NuGet.Commands.DependencyGraphSpecRequestProvider);
        Try(() => _ = Any<NuGet.Commands.DependencyGraphSpecRequestProvider>().CreateRequests(Any<NuGet.Commands.RestoreArgs>()));
        Try(() => _ = new NuGet.Commands.DependencyGraphSpecRequestProvider(Any<NuGet.Commands.RestoreCommandProvidersCache>(), Any<NuGet.ProjectModel.DependencyGraphSpec>()));
        Try(() => _ = new NuGet.Commands.DependencyGraphSpecRequestProvider(Any<NuGet.Commands.RestoreCommandProvidersCache>(), Any<NuGet.ProjectModel.DependencyGraphSpec>(), Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = NuGet.Commands.DependencyGraphSpecRequestProvider.GetExternalClosure(Any<NuGet.ProjectModel.DependencyGraphSpec>(), Any<string>()));
    }

    private static void ExerciseDiagnosticUtility()
    {
        _ = typeof(NuGet.Commands.DiagnosticUtility);
        Try(() => _ = NuGet.Commands.DiagnosticUtility.FormatDependency(Any<string>(), Any<NuGet.Versioning.VersionRange>()));
        Try(() => _ = NuGet.Commands.DiagnosticUtility.FormatExpectedIdentity(Any<string>(), Any<NuGet.Versioning.VersionRange>()));
        Try(() => _ = NuGet.Commands.DiagnosticUtility.FormatGraphName(Any<NuGet.Commands.RestoreTargetGraph>()));
        Try(() => _ = NuGet.Commands.DiagnosticUtility.FormatIdentity(Any<NuGet.LibraryModel.LibraryIdentity>()));
        Try(() => _ = NuGet.Commands.DiagnosticUtility.GetMultiLineMessage(Any<System.Collections.Generic.IEnumerable<string>>()));
        Try(() => _ = NuGet.Commands.DiagnosticUtility.MergeOnTargetGraph(Any<System.Collections.Generic.IEnumerable<NuGet.Common.RestoreLogMessage>>()));
    }

    private static void ExerciseDisableSourceArgs()
    {
        _ = typeof(NuGet.Commands.DisableSourceArgs);
        Try(() => _ = Any<NuGet.Commands.DisableSourceArgs>().Configfile);
        Try(() => Any<NuGet.Commands.DisableSourceArgs>().Configfile = Any<string>());
        Try(() => _ = new NuGet.Commands.DisableSourceArgs());
        Try(() => _ = Any<NuGet.Commands.DisableSourceArgs>().Name);
        Try(() => Any<NuGet.Commands.DisableSourceArgs>().Name = Any<string>());
    }

    private static void ExerciseDisableSourceRunner()
    {
        _ = typeof(NuGet.Commands.DisableSourceRunner);
        Try(() => NuGet.Commands.DisableSourceRunner.Run(Any<NuGet.Commands.DisableSourceArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseDownloadDependencyResolutionResult()
    {
        _ = typeof(NuGet.Commands.DownloadDependencyResolutionResult);
        Try(() => _ = Any<NuGet.Commands.DownloadDependencyResolutionResult>().Dependencies);
        Try(() => _ = Any<NuGet.Commands.DownloadDependencyResolutionResult>().Framework);
        Try(() => _ = Any<NuGet.Commands.DownloadDependencyResolutionResult>().Install);
        Try(() => _ = Any<NuGet.Commands.DownloadDependencyResolutionResult>().Unresolved);
        Try(() => _ = NuGet.Commands.DownloadDependencyResolutionResult.Create(Any<NuGet.Frameworks.NuGetFramework>(), Any<System.Collections.Generic.IList<System.Tuple<NuGet.LibraryModel.LibraryRange, NuGet.DependencyResolver.RemoteMatch>>>(), Any<System.Collections.Generic.IList<NuGet.DependencyResolver.IRemoteDependencyProvider>>()));
    }

    private static void ExerciseEnableSourceArgs()
    {
        _ = typeof(NuGet.Commands.EnableSourceArgs);
        Try(() => _ = Any<NuGet.Commands.EnableSourceArgs>().Configfile);
        Try(() => Any<NuGet.Commands.EnableSourceArgs>().Configfile = Any<string>());
        Try(() => _ = new NuGet.Commands.EnableSourceArgs());
        Try(() => _ = Any<NuGet.Commands.EnableSourceArgs>().Name);
        Try(() => Any<NuGet.Commands.EnableSourceArgs>().Name = Any<string>());
    }

    private static void ExerciseEnableSourceRunner()
    {
        _ = typeof(NuGet.Commands.EnableSourceRunner);
        Try(() => NuGet.Commands.EnableSourceRunner.Run(Any<NuGet.Commands.EnableSourceArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseIClientCertArgsWithConfigFile()
    {
        _ = typeof(NuGet.Commands.IClientCertArgsWithConfigFile);
    }

    private static void ExerciseIClientCertArgsWithFileData()
    {
        _ = typeof(NuGet.Commands.IClientCertArgsWithFileData);
    }

    private static void ExerciseIClientCertArgsWithForce()
    {
        _ = typeof(NuGet.Commands.IClientCertArgsWithForce);
    }

    private static void ExerciseIClientCertArgsWithPackageSource()
    {
        _ = typeof(NuGet.Commands.IClientCertArgsWithPackageSource);
    }

    private static void ExerciseIClientCertArgsWithStoreData()
    {
        _ = typeof(NuGet.Commands.IClientCertArgsWithStoreData);
    }

    private static void ExerciseIListCommandRunner()
    {
        _ = typeof(NuGet.Commands.IListCommandRunner);
    }

    private static void ExerciseILocalsCommandRunner()
    {
        _ = typeof(NuGet.Commands.ILocalsCommandRunner);
    }

    private static void ExerciseIMSBuildItem()
    {
        _ = typeof(NuGet.Commands.IMSBuildItem);
    }

    private static void ExerciseIPreLoadedRestoreRequestProvider()
    {
        _ = typeof(NuGet.Commands.IPreLoadedRestoreRequestProvider);
    }

    private static void ExerciseIProjectFactory()
    {
        _ = typeof(NuGet.Commands.IProjectFactory);
    }

    private static void ExerciseIRestoreProgressReporter()
    {
        _ = typeof(NuGet.Commands.IRestoreProgressReporter);
    }

    private static void ExerciseIRestoreRequestProvider()
    {
        _ = typeof(NuGet.Commands.IRestoreRequestProvider);
    }

    private static void ExerciseIRestoreResult()
    {
        _ = typeof(NuGet.Commands.IRestoreResult);
    }

    private static void ExerciseIRestoreTargetGraph()
    {
        _ = typeof(NuGet.Commands.IRestoreTargetGraph);
    }

    private static void ExerciseISignCommandRunner()
    {
        _ = typeof(NuGet.Commands.ISignCommandRunner);
    }

    private static void ExerciseITrustedSignersCommandRunner()
    {
        _ = typeof(NuGet.Commands.ITrustedSignersCommandRunner);
    }

    private static void ExerciseIVerifyCommandRunner()
    {
        _ = typeof(NuGet.Commands.IVerifyCommandRunner);
    }

    private static void ExerciseIndexedRestoreTargetGraph()
    {
        _ = typeof(NuGet.Commands.IndexedRestoreTargetGraph);
        Try(() => _ = Any<NuGet.Commands.IndexedRestoreTargetGraph>().GetItemById(Any<string>()));
        Try(() => _ = Any<NuGet.Commands.IndexedRestoreTargetGraph>().GetItemById(Any<string>(), Any<NuGet.LibraryModel.LibraryType>()));
        Try(() => _ = Any<NuGet.Commands.IndexedRestoreTargetGraph>().Graph);
        Try(() => _ = Any<NuGet.Commands.IndexedRestoreTargetGraph>().HasErrors(Any<string>()));
        Try(() => _ = NuGet.Commands.IndexedRestoreTargetGraph.Create(Any<NuGet.Commands.IRestoreTargetGraph>()));
    }

    private static void ExerciseListArgs()
    {
        _ = typeof(NuGet.Commands.ListArgs);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().AllVersions);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().Arguments);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().CancellationToken);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().IncludeDelisted);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().IsDetailed);
        Try(() => _ = new NuGet.Commands.ListArgs(Any<System.Collections.Generic.IList<string>>(), Any<System.Collections.Generic.IList<NuGet.Configuration.PackageSource>>(), Any<NuGet.Configuration.ISettings>(), Any<NuGet.Common.ILogger>(), Any<NuGet.Commands.ListArgs.Log>(), Any<bool>(), Any<string>(), Any<string>(), Any<string>(), Any<bool>(), Any<bool>(), Any<bool>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.ListArgs>().ListCommandLicenseUrl);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().ListCommandListNotSupported);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().ListCommandNoPackages);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().ListEndpoints);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().Logger);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().Prerelease);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().PrintJustified);
        Try(() => _ = Any<NuGet.Commands.ListArgs>().Settings);
    }

    private static void ExerciseListArgs_Log()
    {
        _ = typeof(NuGet.Commands.ListArgs.Log);
    }

    private static void ExerciseListClientCertArgs()
    {
        _ = typeof(NuGet.Commands.ListClientCertArgs);
        Try(() => _ = Any<NuGet.Commands.ListClientCertArgs>().Configfile);
        Try(() => Any<NuGet.Commands.ListClientCertArgs>().Configfile = Any<string>());
        Try(() => _ = new NuGet.Commands.ListClientCertArgs());
    }

    private static void ExerciseListClientCertRunner()
    {
        _ = typeof(NuGet.Commands.ListClientCertRunner);
        Try(() => NuGet.Commands.ListClientCertRunner.Run(Any<NuGet.Commands.ListClientCertArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseListCommandRunner()
    {
        _ = typeof(NuGet.Commands.ListCommandRunner);
        Try(() => _ = Any<NuGet.Commands.ListCommandRunner>().ExecuteCommand(Any<NuGet.Commands.ListArgs>()));
        Try(() => _ = new NuGet.Commands.ListCommandRunner());
    }

    private static void ExerciseListSourceArgs()
    {
        _ = typeof(NuGet.Commands.ListSourceArgs);
        Try(() => _ = Any<NuGet.Commands.ListSourceArgs>().Configfile);
        Try(() => Any<NuGet.Commands.ListSourceArgs>().Configfile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.ListSourceArgs>().Format);
        Try(() => Any<NuGet.Commands.ListSourceArgs>().Format = Any<string>());
        Try(() => _ = new NuGet.Commands.ListSourceArgs());
    }

    private static void ExerciseListSourceRunner()
    {
        _ = typeof(NuGet.Commands.ListSourceRunner);
        Try(() => NuGet.Commands.ListSourceRunner.Run(Any<NuGet.Commands.ListSourceArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseLocalsArgs()
    {
        _ = typeof(NuGet.Commands.LocalsArgs);
        Try(() => _ = Any<NuGet.Commands.LocalsArgs>().Arguments);
        Try(() => _ = Any<NuGet.Commands.LocalsArgs>().Clear);
        Try(() => _ = Any<NuGet.Commands.LocalsArgs>().List);
        Try(() => _ = new NuGet.Commands.LocalsArgs(Any<System.Collections.Generic.IList<string>>(), Any<NuGet.Configuration.ISettings>(), Any<NuGet.Commands.LocalsArgs.Log>(), Any<NuGet.Commands.LocalsArgs.Log>(), Any<bool>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Commands.LocalsArgs>().LogError);
        Try(() => _ = Any<NuGet.Commands.LocalsArgs>().LogInformation);
        Try(() => _ = Any<NuGet.Commands.LocalsArgs>().Settings);
    }

    private static void ExerciseLocalsArgs_Log()
    {
        _ = typeof(NuGet.Commands.LocalsArgs.Log);
    }

    private static void ExerciseLocalsCommandRunner()
    {
        _ = typeof(NuGet.Commands.LocalsCommandRunner);
        Try(() => Any<NuGet.Commands.LocalsCommandRunner>().ExecuteCommand(Any<NuGet.Commands.LocalsArgs>()));
        Try(() => _ = new NuGet.Commands.LocalsCommandRunner());
    }

    private static void ExerciseLockFileBuilder()
    {
        _ = typeof(NuGet.Commands.LockFileBuilder);
        Try(() => _ = Any<NuGet.Commands.LockFileBuilder>().CreateLockFile(Any<NuGet.ProjectModel.LockFile>(), Any<NuGet.ProjectModel.PackageSpec>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreTargetGraph>>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Repositories.NuGetv3LocalRepository>>(), Any<NuGet.DependencyResolver.RemoteWalkContext>(), Any<NuGet.Commands.LockFileBuilderCache>()));
        Try(() => _ = new NuGet.Commands.LockFileBuilder(Any<int>(), Any<NuGet.Common.ILogger>(), Any<System.Collections.Generic.Dictionary<NuGet.Commands.RestoreTargetGraph, System.Collections.Generic.Dictionary<string, NuGet.LibraryModel.LibraryIncludeFlags>>>()));
    }

    private static void ExerciseLockFileBuilderCache()
    {
        _ = typeof(NuGet.Commands.LockFileBuilderCache);
        Try(() => _ = Any<NuGet.Commands.LockFileBuilderCache>().GetContentItems(Any<NuGet.ProjectModel.LockFileLibrary>(), Any<NuGet.Repositories.LocalPackageInfo>()));
        Try(() => _ = Any<NuGet.Commands.LockFileBuilderCache>().GetSelectionCriteria(Any<NuGet.Commands.RestoreTargetGraph>(), Any<NuGet.Frameworks.NuGetFramework>()));
        Try(() => _ = new NuGet.Commands.LockFileBuilderCache());
    }

    private static void ExerciseLockFileUtils()
    {
        _ = typeof(NuGet.Commands.LockFileUtils);
        Try(() => _ = NuGet.Commands.LockFileUtils.CreateLockFileTargetLibrary(Any<NuGet.ProjectModel.LockFileLibrary>(), Any<NuGet.Repositories.LocalPackageInfo>(), Any<NuGet.Commands.RestoreTargetGraph>(), Any<NuGet.LibraryModel.LibraryIncludeFlags>()));
        Try(() => _ = NuGet.Commands.LockFileUtils.CreateLockFileTargetProject(Any<NuGet.DependencyResolver.GraphItem<NuGet.DependencyResolver.RemoteResolveResult>>(), Any<NuGet.LibraryModel.LibraryIdentity>(), Any<NuGet.LibraryModel.LibraryIncludeFlags>(), Any<NuGet.Commands.RestoreTargetGraph>(), Any<NuGet.ProjectModel.ProjectStyle>()));
        Try(() => NuGet.Commands.LockFileUtils.ExcludeItems(Any<NuGet.ProjectModel.LockFileTargetLibrary>(), Any<NuGet.LibraryModel.LibraryIncludeFlags>()));
        Try(() => _ = NuGet.Commands.LockFileUtils.ToDirectorySeparator(Any<string>()));
        Try(() => _ = NuGet.Commands.LockFileUtils.LIBANY);
    }

    private static void ExerciseMSBuildItem()
    {
        _ = typeof(NuGet.Commands.MSBuildItem);
        Try(() => _ = Any<NuGet.Commands.MSBuildItem>().GetProperty(Any<string>()));
        Try(() => _ = Any<NuGet.Commands.MSBuildItem>().GetProperty(Any<string>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Commands.MSBuildItem>().Identity);
        Try(() => _ = new NuGet.Commands.MSBuildItem(Any<string>(), Any<System.Collections.Generic.IDictionary<string, string>>()));
        Try(() => _ = Any<NuGet.Commands.MSBuildItem>().Properties);
        Try(() => _ = Any<NuGet.Commands.MSBuildItem>().ToString());
    }

    private static void ExerciseMSBuildOutputFile()
    {
        _ = typeof(NuGet.Commands.MSBuildOutputFile);
        Try(() => _ = Any<NuGet.Commands.MSBuildOutputFile>().Content);
        Try(() => _ = new NuGet.Commands.MSBuildOutputFile(Any<string>(), Any<System.Xml.Linq.XDocument>()));
        Try(() => _ = Any<NuGet.Commands.MSBuildOutputFile>().Path);
    }

    private static void ExerciseMSBuildPackTargetArgs()
    {
        _ = typeof(NuGet.Commands.MSBuildPackTargetArgs);
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().AllowedOutputExtensionsInPackageBuildOutputFolder);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().AllowedOutputExtensionsInPackageBuildOutputFolder = Any<System.Collections.Generic.HashSet<string>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().AllowedOutputExtensionsInSymbolsPackageBuildOutputFolder);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().AllowedOutputExtensionsInSymbolsPackageBuildOutputFolder = Any<System.Collections.Generic.HashSet<string>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().AssemblyName);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().AssemblyName = Any<string>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().BuildOutputFolder);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().BuildOutputFolder = Any<string[]>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().ContentFiles);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().ContentFiles = Any<System.Collections.Generic.Dictionary<string, System.Collections.Generic.IEnumerable<NuGet.Commands.ContentMetadata>>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().IncludeBuildOutput);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().IncludeBuildOutput = Any<bool>());
        Try(() => _ = new NuGet.Commands.MSBuildPackTargetArgs());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().NuspecOutputPath);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().NuspecOutputPath = Any<string>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().SourceFiles);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().SourceFiles = Any<System.Collections.Generic.IDictionary<string, string>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().TargetFrameworks);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().TargetFrameworks = Any<System.Collections.Generic.ISet<NuGet.Frameworks.NuGetFramework>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().TargetPathsToAssemblies);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().TargetPathsToAssemblies = Any<System.Collections.Generic.IEnumerable<NuGet.Commands.OutputLibFile>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildPackTargetArgs>().TargetPathsToSymbols);
        Try(() => Any<NuGet.Commands.MSBuildPackTargetArgs>().TargetPathsToSymbols = Any<System.Collections.Generic.IEnumerable<NuGet.Commands.OutputLibFile>>());
    }

    private static void ExerciseMSBuildProjectFactory()
    {
        _ = typeof(NuGet.Commands.MSBuildProjectFactory);
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().Build);
        Try(() => Any<NuGet.Commands.MSBuildProjectFactory>().Build = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().CreateBuilder(Any<string>(), Any<NuGet.Versioning.NuGetVersion>(), Any<string>(), Any<bool>(), Any<NuGet.Packaging.PackageBuilder>()));
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().Files);
        Try(() => Any<NuGet.Commands.MSBuildProjectFactory>().Files = Any<System.Collections.Generic.ICollection<NuGet.Packaging.ManifestFile>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().GetProjectProperties());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().GetWarningPropertiesForProject());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().IncludeSymbols);
        Try(() => Any<NuGet.Commands.MSBuildProjectFactory>().IncludeSymbols = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().IsTool);
        Try(() => Any<NuGet.Commands.MSBuildProjectFactory>().IsTool = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().Logger);
        Try(() => Any<NuGet.Commands.MSBuildProjectFactory>().Logger = Any<NuGet.Common.ILogger>());
        Try(() => _ = new NuGet.Commands.MSBuildProjectFactory());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().MachineWideSettings);
        Try(() => Any<NuGet.Commands.MSBuildProjectFactory>().MachineWideSettings = Any<NuGet.Configuration.IMachineWideSettings>());
        Try(() => _ = Any<NuGet.Commands.MSBuildProjectFactory>().ProjectProperties);
        Try(() => Any<NuGet.Commands.MSBuildProjectFactory>().SetIncludeSymbols(Any<bool>()));
        Try(() => _ = NuGet.Commands.MSBuildProjectFactory.GetTargetPathForSourceFile(Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildProjectFactory.ProjectCreator(Any<NuGet.Commands.PackArgs>(), Any<string>()));
    }

    private static void ExerciseMSBuildProjectFrameworkUtility()
    {
        _ = typeof(NuGet.Commands.MSBuildProjectFrameworkUtility);
        Try(() => _ = NuGet.Commands.MSBuildProjectFrameworkUtility.GetProjectFramework(Any<string>(), Any<string>(), Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildProjectFrameworkUtility.GetProjectFramework(Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildProjectFrameworkUtility.GetProjectFrameworkReplacement(Any<NuGet.Frameworks.NuGetFramework>()));
        Try(() => _ = NuGet.Commands.MSBuildProjectFrameworkUtility.GetProjectFrameworkStrings(Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildProjectFrameworkUtility.GetProjectFrameworkStrings(Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<bool>(), Any<bool>()));
        Try(() => _ = NuGet.Commands.MSBuildProjectFrameworkUtility.GetProjectFrameworks(Any<System.Collections.Generic.IEnumerable<string>>()));
    }

    private static void ExerciseMSBuildRestoreItemGroup()
    {
        _ = typeof(NuGet.Commands.MSBuildRestoreItemGroup);
        Try(() => _ = Any<NuGet.Commands.MSBuildRestoreItemGroup>().Condition);
        Try(() => _ = Any<NuGet.Commands.MSBuildRestoreItemGroup>().Conditions);
        Try(() => Any<NuGet.Commands.MSBuildRestoreItemGroup>().Conditions = Any<System.Collections.Generic.List<string>>());
        Try(() => _ = Any<NuGet.Commands.MSBuildRestoreItemGroup>().Items);
        Try(() => Any<NuGet.Commands.MSBuildRestoreItemGroup>().Items = Any<System.Collections.Generic.List<System.Xml.Linq.XElement>>());
        Try(() => _ = new NuGet.Commands.MSBuildRestoreItemGroup());
        Try(() => _ = Any<NuGet.Commands.MSBuildRestoreItemGroup>().Position);
        Try(() => Any<NuGet.Commands.MSBuildRestoreItemGroup>().Position = Any<int>());
        Try(() => _ = Any<NuGet.Commands.MSBuildRestoreItemGroup>().RootName);
        Try(() => Any<NuGet.Commands.MSBuildRestoreItemGroup>().RootName = Any<string>());
        Try(() => _ = NuGet.Commands.MSBuildRestoreItemGroup.Create(Any<string>(), Any<System.Collections.Generic.IEnumerable<System.Xml.Linq.XElement>>(), Any<int>(), Any<System.Collections.Generic.IEnumerable<string>>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreItemGroup.ImportGroup);
        Try(() => _ = NuGet.Commands.MSBuildRestoreItemGroup.ItemGroup);
    }

    private static void ExerciseMSBuildRestoreUtility()
    {
        _ = typeof(NuGet.Commands.MSBuildRestoreUtility);
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.AggregateSources(Any<System.Collections.Generic.IEnumerable<string>>(), Any<System.Collections.Generic.IEnumerable<string>>()));
        Try(() => NuGet.Commands.MSBuildRestoreUtility.ApplyIncludeFlags(Any<NuGet.ProjectModel.ProjectRestoreReference>(), Any<string>(), Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.ContainsClearKeyword(Any<System.Collections.Generic.IEnumerable<string>>()));
        Try(() => NuGet.Commands.MSBuildRestoreUtility.Dump(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.IMSBuildItem>>(), Any<NuGet.Common.ILogger>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.FixSourcePath(Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetCentralPackageManagementSettings(Any<NuGet.Commands.IMSBuildItem>(), Any<NuGet.ProjectModel.ProjectStyle>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetDependencySpec(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.IMSBuildItem>>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetDependencySpec(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.IMSBuildItem>>(), Any<bool>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetLibraryDependencyIncludeFlags(Any<string>(), Any<string>(), Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetMessageForUnsupportedProject(Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetPackageSpec(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.IMSBuildItem>>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetRestoreAuditProperties(Any<NuGet.Commands.IMSBuildItem>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.IMSBuildItem>>(), Any<System.Collections.Generic.HashSet<string>>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetSdkAnalysisLevel(Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetUsingMicrosoftNETSdk(Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.GetWarningForUnsupportedProject(Any<string>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.HasInvalidClear(Any<System.Collections.Generic.IEnumerable<string>>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.LogErrorForClearIfInvalid(Any<System.Collections.Generic.IEnumerable<string>>(), Any<string>(), Any<NuGet.Common.ILogger>()));
        Try(() => NuGet.Commands.MSBuildRestoreUtility.NormalizePathCasings(Any<System.Collections.Generic.Dictionary<string, string>>(), Any<NuGet.ProjectModel.DependencyGraphSpec>()));
        Try(() => NuGet.Commands.MSBuildRestoreUtility.NormalizePathCasings(Any<System.Collections.Generic.IDictionary<string, string>>(), Any<NuGet.ProjectModel.DependencyGraphSpec>()));
        Try(() => NuGet.Commands.MSBuildRestoreUtility.RemoveMissingProjects(Any<NuGet.ProjectModel.DependencyGraphSpec>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.ReplayWarningsAndErrorsAsync(Any<System.Collections.Generic.IEnumerable<NuGet.ProjectModel.IAssetsLogMessage>>(), Any<NuGet.Common.ILogger>()));
        Try(() => _ = NuGet.Commands.MSBuildRestoreUtility.Clear);
    }

    private static void ExerciseNoOpRestoreResult()
    {
        _ = typeof(NuGet.Commands.NoOpRestoreResult);
        Try(() => _ = new NuGet.Commands.NoOpRestoreResult(Any<bool>(), Any<string>(), Any<System.Lazy<NuGet.ProjectModel.LockFile>>(), Any<NuGet.ProjectModel.CacheFile>(), Any<string>(), Any<NuGet.ProjectModel.ProjectStyle>(), Any<System.TimeSpan>()));
        Try(() => _ = Any<NuGet.Commands.NoOpRestoreResult>().CommitAsync(Any<NuGet.Common.ILogger>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.NoOpRestoreResult>().GetAllInstalled());
        Try(() => _ = Any<NuGet.Commands.NoOpRestoreResult>().LockFile);
        Try(() => _ = Any<NuGet.Commands.NoOpRestoreResult>().PreviousLockFile);
    }

    private static void ExerciseNoOpRestoreUtilities()
    {
        _ = typeof(NuGet.Commands.NoOpRestoreUtilities);
        Try(() => _ = NuGet.Commands.NoOpRestoreUtilities.GetProjectCacheFilePath(Any<string>()));
        Try(() => _ = NuGet.Commands.NoOpRestoreUtilities.GetProjectCacheFilePath(Any<string>(), Any<string>()));
    }

    private static void ExerciseOriginalCaseGlobalPackageFolder()
    {
        _ = typeof(NuGet.Commands.OriginalCaseGlobalPackageFolder);
        Try(() => Any<NuGet.Commands.OriginalCaseGlobalPackageFolder>().ConvertLockFileToOriginalCase(Any<NuGet.ProjectModel.LockFile>()));
        Try(() => _ = Any<NuGet.Commands.OriginalCaseGlobalPackageFolder>().CopyPackagesToOriginalCaseAsync(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreTargetGraph>>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = new NuGet.Commands.OriginalCaseGlobalPackageFolder(Any<NuGet.Commands.RestoreRequest>()));
        Try(() => _ = new NuGet.Commands.OriginalCaseGlobalPackageFolder(Any<NuGet.Commands.RestoreRequest>(), Any<System.Guid>()));
        Try(() => _ = Any<NuGet.Commands.OriginalCaseGlobalPackageFolder>().ParentId);
    }

    private static void ExerciseOutputLibFile()
    {
        _ = typeof(NuGet.Commands.OutputLibFile);
        NuGet.Commands.OutputLibFile value = Any<NuGet.Commands.OutputLibFile>();
        Try(() => _ = value.FinalOutputPath);
        Try(() => value.FinalOutputPath = Any<string>());
        Try(() => _ = new NuGet.Commands.OutputLibFile());
        Try(() => _ = value.TargetFramework);
        Try(() => value.TargetFramework = Any<string>());
        Try(() => _ = value.TargetPath);
        Try(() => value.TargetPath = Any<string>());
    }

    private static void ExercisePackArgs()
    {
        _ = typeof(NuGet.Commands.PackArgs);
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Arguments);
        Try(() => Any<NuGet.Commands.PackArgs>().Arguments = Any<System.Collections.Generic.IEnumerable<string>>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().BasePath);
        Try(() => Any<NuGet.Commands.PackArgs>().BasePath = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Build);
        Try(() => Any<NuGet.Commands.PackArgs>().Build = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().CurrentDirectory);
        Try(() => Any<NuGet.Commands.PackArgs>().CurrentDirectory = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Deterministic);
        Try(() => Any<NuGet.Commands.PackArgs>().Deterministic = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Exclude);
        Try(() => Any<NuGet.Commands.PackArgs>().Exclude = Any<System.Collections.Generic.IEnumerable<string>>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().ExcludeEmptyDirectories);
        Try(() => Any<NuGet.Commands.PackArgs>().ExcludeEmptyDirectories = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().GetPropertyValue(Any<string>()));
        Try(() => _ = Any<NuGet.Commands.PackArgs>().IncludeReferencedProjects);
        Try(() => Any<NuGet.Commands.PackArgs>().IncludeReferencedProjects = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().InstallPackageToOutputPath);
        Try(() => Any<NuGet.Commands.PackArgs>().InstallPackageToOutputPath = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().LogLevel);
        Try(() => Any<NuGet.Commands.PackArgs>().LogLevel = Any<NuGet.Common.LogLevel>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Logger);
        Try(() => Any<NuGet.Commands.PackArgs>().Logger = Any<NuGet.Common.ILogger>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().MachineWideSettings);
        Try(() => Any<NuGet.Commands.PackArgs>().MachineWideSettings = Any<NuGet.Configuration.IMachineWideSettings>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().MinClientVersion);
        Try(() => Any<NuGet.Commands.PackArgs>().MinClientVersion = Any<System.Version>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().MsBuildDirectory);
        Try(() => Any<NuGet.Commands.PackArgs>().MsBuildDirectory = Any<System.Lazy<string>>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().NoDefaultExcludes);
        Try(() => Any<NuGet.Commands.PackArgs>().NoDefaultExcludes = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().NoPackageAnalysis);
        Try(() => Any<NuGet.Commands.PackArgs>().NoPackageAnalysis = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().OutputDirectory);
        Try(() => Any<NuGet.Commands.PackArgs>().OutputDirectory = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().OutputFileNamesWithoutVersion);
        Try(() => Any<NuGet.Commands.PackArgs>().OutputFileNamesWithoutVersion = Any<bool>());
        Try(() => _ = new NuGet.Commands.PackArgs());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().PackTargetArgs);
        Try(() => Any<NuGet.Commands.PackArgs>().PackTargetArgs = Any<NuGet.Commands.MSBuildPackTargetArgs>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().PackagesDirectory);
        Try(() => Any<NuGet.Commands.PackArgs>().PackagesDirectory = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Path);
        Try(() => Any<NuGet.Commands.PackArgs>().Path = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Properties);
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Serviceable);
        Try(() => Any<NuGet.Commands.PackArgs>().Serviceable = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().SolutionDirectory);
        Try(() => Any<NuGet.Commands.PackArgs>().SolutionDirectory = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Suffix);
        Try(() => Any<NuGet.Commands.PackArgs>().Suffix = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().SymbolPackageFormat);
        Try(() => Any<NuGet.Commands.PackArgs>().SymbolPackageFormat = Any<NuGet.Commands.SymbolPackageFormat>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Symbols);
        Try(() => Any<NuGet.Commands.PackArgs>().Symbols = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Tool);
        Try(() => Any<NuGet.Commands.PackArgs>().Tool = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().Version);
        Try(() => Any<NuGet.Commands.PackArgs>().Version = Any<string>());
        Try(() => _ = Any<NuGet.Commands.PackArgs>().WarningProperties);
        Try(() => Any<NuGet.Commands.PackArgs>().WarningProperties = Any<NuGet.ProjectModel.WarningProperties>());
        Try(() => _ = NuGet.Commands.PackArgs.GetSymbolPackageFormat(Any<string>()));
    }

    private static void ExercisePackCollectorLogger()
    {
        _ = typeof(NuGet.Commands.PackCollectorLogger);
        Try(() => _ = Any<NuGet.Commands.PackCollectorLogger>().Errors);
        Try(() => _ = new NuGet.Commands.PackCollectorLogger(Any<NuGet.Common.ILogger>(), Any<NuGet.ProjectModel.WarningProperties>()));
        Try(() => _ = new NuGet.Commands.PackCollectorLogger(Any<NuGet.Common.ILogger>(), Any<NuGet.ProjectModel.WarningProperties>(), Any<NuGet.Commands.PackCommand.PackageSpecificWarningProperties>()));
        Try(() => _ = Any<NuGet.Commands.PackCollectorLogger>().WarningProperties);
        Try(() => Any<NuGet.Commands.PackCollectorLogger>().WarningProperties = Any<NuGet.ProjectModel.WarningProperties>());
        Try(() => Any<NuGet.Commands.PackCollectorLogger>().Log(Any<NuGet.Common.ILogMessage>()));
        Try(() => _ = Any<NuGet.Commands.PackCollectorLogger>().LogAsync(Any<NuGet.Common.ILogMessage>()));
    }

    private static void ExercisePackCommand_PackageSpecificWarningProperties()
    {
        _ = typeof(NuGet.Commands.PackCommand.PackageSpecificWarningProperties);
        Try(() => _ = new NuGet.Commands.PackCommand.PackageSpecificWarningProperties());
        Try(() => _ = NuGet.Commands.PackCommand.PackageSpecificWarningProperties.CreatePackageSpecificWarningProperties(Any<System.Collections.Generic.IDictionary<string, System.Collections.Generic.HashSet<(NuGet.Common.NuGetLogCode, NuGet.Frameworks.NuGetFramework)>>>()));
    }

    private static void ExercisePackCommandRunner()
    {
        _ = typeof(NuGet.Commands.PackCommandRunner);
        Try(() => _ = Any<NuGet.Commands.PackCommandRunner>().GenerateNugetPackage);
        Try(() => Any<NuGet.Commands.PackCommandRunner>().GenerateNugetPackage = Any<bool>());
        Try(() => _ = new NuGet.Commands.PackCommandRunner(Any<NuGet.Commands.PackArgs>(), Any<NuGet.Commands.PackCommandRunner.CreateProjectFactory>()));
        Try(() => _ = new NuGet.Commands.PackCommandRunner(Any<NuGet.Commands.PackArgs>(), Any<NuGet.Commands.PackCommandRunner.CreateProjectFactory>(), Any<NuGet.Packaging.PackageBuilder>()));
        Try(() => _ = Any<NuGet.Commands.PackCommandRunner>().Rules);
        Try(() => Any<NuGet.Commands.PackCommandRunner>().Rules = Any<System.Collections.Generic.IEnumerable<NuGet.Packaging.Rules.IPackageRule>>());
        Try(() => _ = Any<NuGet.Commands.PackCommandRunner>().RunPackageBuild());
        Try(() => NuGet.Commands.PackCommandRunner.AddDependencyGroups(Any<System.Collections.Generic.IEnumerable<NuGet.LibraryModel.LibraryDependency>>(), Any<NuGet.Frameworks.NuGetFramework>(), Any<NuGet.Packaging.PackageBuilder>()));
        Try(() => NuGet.Commands.PackCommandRunner.AddLibraryDependency(Any<NuGet.LibraryModel.LibraryDependency>(), Any<System.Collections.Generic.ISet<NuGet.LibraryModel.LibraryDependency>>()));
        Try(() => NuGet.Commands.PackCommandRunner.AddPackageDependency(Any<NuGet.Packaging.Core.PackageDependency>(), Any<System.Collections.Generic.ISet<NuGet.Packaging.Core.PackageDependency>>()));
        Try(() => _ = NuGet.Commands.PackCommandRunner.GetInputFile(Any<NuGet.Commands.PackArgs>()));
        Try(() => _ = NuGet.Commands.PackCommandRunner.GetOutputFileName(Any<string>(), Any<NuGet.Versioning.NuGetVersion>(), Any<bool>(), Any<bool>(), Any<NuGet.Commands.SymbolPackageFormat>(), Any<bool>()));
        Try(() => _ = NuGet.Commands.PackCommandRunner.GetOutputPath(Any<NuGet.Packaging.PackageBuilder>(), Any<NuGet.Commands.PackArgs>(), Any<bool>(), Any<NuGet.Versioning.NuGetVersion>(), Any<string>(), Any<bool>()));
        Try(() => NuGet.Commands.PackCommandRunner.SetupCurrentDirectory(Any<NuGet.Commands.PackArgs>()));
    }

    private static void ExercisePackCommandRunner_CreateProjectFactory()
    {
        _ = typeof(NuGet.Commands.PackCommandRunner.CreateProjectFactory);
    }

    private static void ExercisePackageSourceProviderExtensions()
    {
        _ = typeof(NuGet.Commands.PackageSourceProviderExtensions);
        Try(() => _ = NuGet.Commands.PackageSourceProviderExtensions.ResolveAndValidateSource(Any<NuGet.Configuration.IPackageSourceProvider>(), Any<string>()));
        Try(() => _ = NuGet.Commands.PackageSourceProviderExtensions.ResolveSource(Any<System.Collections.Generic.IEnumerable<NuGet.Configuration.PackageSource>>(), Any<string>()));
    }

    private static void ExercisePackagesLockFileBuilder()
    {
        _ = typeof(NuGet.Commands.PackagesLockFileBuilder);
        Try(() => _ = Any<NuGet.Commands.PackagesLockFileBuilder>().CreateNuGetLockFile(Any<NuGet.ProjectModel.LockFile>()));
        Try(() => _ = new NuGet.Commands.PackagesLockFileBuilder());
    }

    private static void ExercisePushRunner()
    {
        _ = typeof(NuGet.Commands.PushRunner);
        Try(() => _ = NuGet.Commands.PushRunner.Run(Any<NuGet.Configuration.ISettings>(), Any<NuGet.Configuration.IPackageSourceProvider>(), Any<System.Collections.Generic.IList<string>>(), Any<string>(), Any<string>(), Any<string>(), Any<string>(), Any<int>(), Any<bool>(), Any<bool>(), Any<bool>(), Any<bool>(), Any<bool>(), Any<NuGet.Common.ILogger>()));
    }

    private static void ExerciseRemoveClientCertArgs()
    {
        _ = typeof(NuGet.Commands.RemoveClientCertArgs);
        Try(() => _ = Any<NuGet.Commands.RemoveClientCertArgs>().Configfile);
        Try(() => Any<NuGet.Commands.RemoveClientCertArgs>().Configfile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.RemoveClientCertArgs>().PackageSource);
        Try(() => Any<NuGet.Commands.RemoveClientCertArgs>().PackageSource = Any<string>());
        Try(() => _ = new NuGet.Commands.RemoveClientCertArgs());
    }

    private static void ExerciseRemoveClientCertRunner()
    {
        _ = typeof(NuGet.Commands.RemoveClientCertRunner);
        Try(() => NuGet.Commands.RemoveClientCertRunner.Run(Any<NuGet.Commands.RemoveClientCertArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseRemoveSourceArgs()
    {
        _ = typeof(NuGet.Commands.RemoveSourceArgs);
        Try(() => _ = Any<NuGet.Commands.RemoveSourceArgs>().Configfile);
        Try(() => Any<NuGet.Commands.RemoveSourceArgs>().Configfile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.RemoveSourceArgs>().Name);
        Try(() => Any<NuGet.Commands.RemoveSourceArgs>().Name = Any<string>());
        Try(() => _ = new NuGet.Commands.RemoveSourceArgs());
    }

    private static void ExerciseRemoveSourceRunner()
    {
        _ = typeof(NuGet.Commands.RemoveSourceRunner);
        Try(() => NuGet.Commands.RemoveSourceRunner.Run(Any<NuGet.Commands.RemoveSourceArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseRequestRuntimeUtility()
    {
        _ = typeof(NuGet.Commands.RequestRuntimeUtility);
        Try(() => _ = NuGet.Commands.RequestRuntimeUtility.GetDefaultRestoreRuntimes(Any<string>(), Any<string>()));
    }

    private static void ExerciseResolvedDependencyKey()
    {
        _ = typeof(NuGet.Commands.ResolvedDependencyKey);
        NuGet.Commands.ResolvedDependencyKey value = Any<NuGet.Commands.ResolvedDependencyKey>();
        Try(() => _ = value.Child);
        Try(() => _ = value.Equals(Any<NuGet.Commands.ResolvedDependencyKey>()));
        Try(() => _ = value.Parent);
        Try(() => _ = value.Range);
        Try(() => _ = new NuGet.Commands.ResolvedDependencyKey());
        Try(() => _ = new NuGet.Commands.ResolvedDependencyKey(Any<NuGet.LibraryModel.LibraryIdentity>(), Any<NuGet.Versioning.VersionRange>(), Any<NuGet.LibraryModel.LibraryIdentity>()));
        Try(() => _ = value.Equals(Any<object>()));
        Try(() => _ = value.GetHashCode());
        Try(() => _ = Any<NuGet.Commands.ResolvedDependencyKey>() != Any<NuGet.Commands.ResolvedDependencyKey>());
        Try(() => _ = Any<NuGet.Commands.ResolvedDependencyKey>() == Any<NuGet.Commands.ResolvedDependencyKey>());
    }

    private static void ExerciseResolverConflict()
    {
        _ = typeof(NuGet.Commands.ResolverConflict);
        Try(() => _ = Any<NuGet.Commands.ResolverConflict>().Name);
        Try(() => _ = Any<NuGet.Commands.ResolverConflict>().Requests);
        Try(() => _ = new NuGet.Commands.ResolverConflict(Any<string>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.ResolverRequest>>()));
    }

    private static void ExerciseResolverRequest()
    {
        _ = typeof(NuGet.Commands.ResolverRequest);
        Try(() => _ = Any<NuGet.Commands.ResolverRequest>().Request);
        Try(() => _ = Any<NuGet.Commands.ResolverRequest>().Requestor);
        Try(() => _ = new NuGet.Commands.ResolverRequest(Any<NuGet.LibraryModel.LibraryIdentity>(), Any<NuGet.LibraryModel.LibraryRange>()));
        Try(() => _ = Any<NuGet.Commands.ResolverRequest>().ToString());
    }

    private static void ExerciseRestore_IItem()
    {
        _ = typeof(NuGet.Commands.Restore.IItem);
    }

    private static void ExerciseRestore_IProject()
    {
        _ = typeof(NuGet.Commands.Restore.IProject);
    }

    private static void ExerciseRestore_ITargetFramework()
    {
        _ = typeof(NuGet.Commands.Restore.ITargetFramework);
    }

    private static void ExerciseRestore_Utility_PackageSpecFactory()
    {
        _ = typeof(NuGet.Commands.Restore.Utility.PackageSpecFactory);
        Try(() => _ = NuGet.Commands.Restore.Utility.PackageSpecFactory.GetPackageSpec(Any<NuGet.Commands.Restore.IProject>(), Any<NuGet.Configuration.ISettings>()));
    }

    private static void ExerciseRestoreArgs()
    {
        _ = typeof(NuGet.Commands.RestoreArgs);
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().AdditionalMessages);
        Try(() => Any<NuGet.Commands.RestoreArgs>().AdditionalMessages = Any<System.Collections.Generic.IReadOnlyList<NuGet.ProjectModel.IAssetsLogMessage>>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().AllowNoOp);
        Try(() => Any<NuGet.Commands.RestoreArgs>().AllowNoOp = Any<bool>());
        Try(() => Any<NuGet.Commands.RestoreArgs>().ApplyStandardProperties(Any<NuGet.Commands.RestoreRequest>()));
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().CacheContext);
        Try(() => Any<NuGet.Commands.RestoreArgs>().CacheContext = Any<NuGet.Protocol.Core.Types.SourceCacheContext>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().CachingSourceProvider);
        Try(() => Any<NuGet.Commands.RestoreArgs>().CachingSourceProvider = Any<NuGet.Protocol.CachingSourceProvider>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().ConfigFile);
        Try(() => Any<NuGet.Commands.RestoreArgs>().ConfigFile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().DisableParallel);
        Try(() => Any<NuGet.Commands.RestoreArgs>().DisableParallel = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().FallbackRuntimes);
        Try(() => Any<NuGet.Commands.RestoreArgs>().FallbackRuntimes = Any<System.Collections.Generic.HashSet<string>>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().GetEffectiveFallbackPackageFolders(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().GetEffectiveGlobalPackagesFolder(Any<string>(), Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().GetSettings(Any<string>()));
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().GlobalPackagesFolder);
        Try(() => Any<NuGet.Commands.RestoreArgs>().GlobalPackagesFolder = Any<string>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().HideWarningsAndErrors);
        Try(() => Any<NuGet.Commands.RestoreArgs>().HideWarningsAndErrors = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().Inputs);
        Try(() => Any<NuGet.Commands.RestoreArgs>().Inputs = Any<System.Collections.Generic.List<string>>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().IsRestoreOriginalAction);
        Try(() => Any<NuGet.Commands.RestoreArgs>().IsRestoreOriginalAction = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().Log);
        Try(() => Any<NuGet.Commands.RestoreArgs>().Log = Any<NuGet.Common.ILogger>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().MachineWideSettings);
        Try(() => Any<NuGet.Commands.RestoreArgs>().MachineWideSettings = Any<NuGet.Configuration.IMachineWideSettings>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().PackageSaveMode);
        Try(() => Any<NuGet.Commands.RestoreArgs>().PackageSaveMode = Any<NuGet.Packaging.PackageSaveMode>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().ParentId);
        Try(() => Any<NuGet.Commands.RestoreArgs>().ParentId = Any<System.Guid>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().PreLoadedRequestProviders);
        Try(() => Any<NuGet.Commands.RestoreArgs>().PreLoadedRequestProviders = Any<System.Collections.Generic.List<NuGet.Commands.IPreLoadedRestoreRequestProvider>>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().ProgressReporter);
        Try(() => Any<NuGet.Commands.RestoreArgs>().ProgressReporter = Any<NuGet.Commands.IRestoreProgressReporter>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().RequestProviders);
        Try(() => Any<NuGet.Commands.RestoreArgs>().RequestProviders = Any<System.Collections.Generic.List<NuGet.Commands.IRestoreRequestProvider>>());
        Try(() => _ = new NuGet.Commands.RestoreArgs());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().RestoreForceEvaluate);
        Try(() => Any<NuGet.Commands.RestoreArgs>().RestoreForceEvaluate = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().Runtimes);
        Try(() => Any<NuGet.Commands.RestoreArgs>().Runtimes = Any<System.Collections.Generic.HashSet<string>>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().Sources);
        Try(() => Any<NuGet.Commands.RestoreArgs>().Sources = Any<System.Collections.Generic.List<string>>());
        Try(() => _ = Any<NuGet.Commands.RestoreArgs>().ValidateRuntimeAssets);
        Try(() => Any<NuGet.Commands.RestoreArgs>().ValidateRuntimeAssets = Any<bool?>());
    }

    private static void ExerciseRestoreCollectorLogger()
    {
        _ = typeof(NuGet.Commands.RestoreCollectorLogger);
        Try(() => Any<NuGet.Commands.RestoreCollectorLogger>().ApplyRestoreInputs(Any<NuGet.ProjectModel.PackageSpec>()));
        Try(() => Any<NuGet.Commands.RestoreCollectorLogger>().ApplyRestoreOutput(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreTargetGraph>>()));
        Try(() => _ = new RestoreCollectorLoggerAccessor().CallDisplayMessage(Any<IRestoreLogMessage>()));
        Try(() => _ = Any<NuGet.Commands.RestoreCollectorLogger>().Errors);
        Try(() => Any<NuGet.Commands.RestoreCollectorLogger>().Log(Any<NuGet.Common.IRestoreLogMessage>()));
        Try(() => _ = Any<NuGet.Commands.RestoreCollectorLogger>().LogAsync(Any<NuGet.Common.IRestoreLogMessage>()));
        Try(() => _ = Any<NuGet.Commands.RestoreCollectorLogger>().ProjectPath);
        Try(() => _ = new NuGet.Commands.RestoreCollectorLogger(Any<NuGet.Common.ILogger>()));
        Try(() => _ = new NuGet.Commands.RestoreCollectorLogger(Any<NuGet.Common.ILogger>(), Any<NuGet.Common.LogLevel>()));
        Try(() => _ = new NuGet.Commands.RestoreCollectorLogger(Any<NuGet.Common.ILogger>(), Any<NuGet.Common.LogLevel>(), Any<bool>()));
        Try(() => _ = new NuGet.Commands.RestoreCollectorLogger(Any<NuGet.Common.ILogger>(), Any<bool>()));
        Try(() => Any<NuGet.Commands.RestoreCollectorLogger>().Log(Any<NuGet.Common.ILogMessage>()));
        Try(() => _ = Any<NuGet.Commands.RestoreCollectorLogger>().LogAsync(Any<NuGet.Common.ILogMessage>()));
    }

    private static void ExerciseRestoreCommand()
    {
        _ = typeof(NuGet.Commands.RestoreCommand);
        Try(() => _ = Any<NuGet.Commands.RestoreCommand>().ExecuteAsync());
        Try(() => _ = Any<NuGet.Commands.RestoreCommand>().ExecuteAsync(Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.RestoreCommand>().ParentId);
        Try(() => _ = new NuGet.Commands.RestoreCommand(Any<NuGet.Commands.RestoreRequest>()));
    }

    private static void ExerciseRestoreCommandException()
    {
        _ = typeof(NuGet.Commands.RestoreCommandException);
        Try(() => _ = Any<NuGet.Commands.RestoreCommandException>().AsLogMessage());
        Try(() => _ = new NuGet.Commands.RestoreCommandException(Any<NuGet.Common.IRestoreLogMessage>()));
    }

    private static void ExerciseRestoreCommandProviders()
    {
        _ = typeof(NuGet.Commands.RestoreCommandProviders);
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProviders>().FallbackPackageFolders);
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProviders>().GlobalPackages);
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProviders>().LocalProviders);
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProviders>().PackageFileCache);
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProviders>().RemoteProviders);
    }

    private static void ExerciseRestoreCommandProvidersCache()
    {
        _ = typeof(NuGet.Commands.RestoreCommandProvidersCache);
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProvidersCache>().GetOrCreate(Any<string>(), Any<System.Collections.Generic.IReadOnlyList<string>>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourceRepository>>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourceRepository>>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Common.ILogger>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProvidersCache>().GetOrCreate(Any<string>(), Any<System.Collections.Generic.IReadOnlyList<string>>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourceRepository>>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Common.ILogger>()));
        Try(() => _ = Any<NuGet.Commands.RestoreCommandProvidersCache>().GetOrCreate(Any<string>(), Any<System.Collections.Generic.IReadOnlyList<string>>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourceRepository>>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Common.ILogger>(), Any<bool>()));
        Try(() => _ = new NuGet.Commands.RestoreCommandProvidersCache());
    }

    private static void ExerciseRestoreRequest()
    {
        _ = typeof(NuGet.Commands.RestoreRequest);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().AdditionalMessages);
        Try(() => Any<NuGet.Commands.RestoreRequest>().AdditionalMessages = Any<System.Collections.Generic.IReadOnlyList<NuGet.ProjectModel.IAssetsLogMessage>>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().AllowNoOp);
        Try(() => Any<NuGet.Commands.RestoreRequest>().AllowNoOp = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().CacheContext);
        Try(() => Any<NuGet.Commands.RestoreRequest>().CacheContext = Any<NuGet.Protocol.Core.Types.SourceCacheContext>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().ClientPolicyContext);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().CompatibilityProfiles);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().DependencyGraphSpec);
        Try(() => Any<NuGet.Commands.RestoreRequest>().DependencyGraphSpec = Any<NuGet.ProjectModel.DependencyGraphSpec>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().DependencyProviders);
        Try(() => Any<NuGet.Commands.RestoreRequest>().DependencyProviders = Any<NuGet.Commands.RestoreCommandProviders>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().ExistingLockFile);
        Try(() => Any<NuGet.Commands.RestoreRequest>().ExistingLockFile = Any<NuGet.ProjectModel.LockFile>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().ExternalProjects);
        Try(() => Any<NuGet.Commands.RestoreRequest>().ExternalProjects = Any<System.Collections.Generic.IList<NuGet.ProjectModel.ExternalProjectReference>>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().FallbackRuntimes);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().HideWarningsAndErrors);
        Try(() => Any<NuGet.Commands.RestoreRequest>().HideWarningsAndErrors = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().IsLowercasePackagesDirectory);
        Try(() => Any<NuGet.Commands.RestoreRequest>().IsLowercasePackagesDirectory = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().IsRestoreOriginalAction);
        Try(() => Any<NuGet.Commands.RestoreRequest>().IsRestoreOriginalAction = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().LockFilePath);
        Try(() => Any<NuGet.Commands.RestoreRequest>().LockFilePath = Any<string>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().LockFileVersion);
        Try(() => Any<NuGet.Commands.RestoreRequest>().LockFileVersion = Any<int>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().Log);
        Try(() => Any<NuGet.Commands.RestoreRequest>().Log = Any<NuGet.Common.ILogger>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().MSBuildProjectExtensionsPath);
        Try(() => Any<NuGet.Commands.RestoreRequest>().MSBuildProjectExtensionsPath = Any<string>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().MaxDegreeOfConcurrency);
        Try(() => Any<NuGet.Commands.RestoreRequest>().MaxDegreeOfConcurrency = Any<int>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().PackageSaveMode);
        Try(() => Any<NuGet.Commands.RestoreRequest>().PackageSaveMode = Any<NuGet.Packaging.PackageSaveMode>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().PackageSourceMapping);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().PackagesDirectory);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().ParentId);
        Try(() => Any<NuGet.Commands.RestoreRequest>().ParentId = Any<System.Guid>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().Project);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().ProjectStyle);
        Try(() => Any<NuGet.Commands.RestoreRequest>().ProjectStyle = Any<NuGet.ProjectModel.ProjectStyle>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().RequestedRuntimes);
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().RestoreForceEvaluate);
        Try(() => Any<NuGet.Commands.RestoreRequest>().RestoreForceEvaluate = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().RestoreOutputPath);
        Try(() => Any<NuGet.Commands.RestoreRequest>().RestoreOutputPath = Any<string>());
        Try(() => _ = new NuGet.Commands.RestoreRequest(Any<NuGet.ProjectModel.PackageSpec>(), Any<NuGet.Commands.RestoreCommandProviders>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Packaging.Signing.ClientPolicyContext>(), Any<NuGet.Configuration.PackageSourceMapping>(), Any<NuGet.Common.ILogger>(), Any<NuGet.Commands.LockFileBuilderCache>()));
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().UpdatePackageLastAccessTime);
        Try(() => Any<NuGet.Commands.RestoreRequest>().UpdatePackageLastAccessTime = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().ValidateRuntimeAssets);
        Try(() => Any<NuGet.Commands.RestoreRequest>().ValidateRuntimeAssets = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.RestoreRequest>().XmlDocFileSaveMode);
        Try(() => Any<NuGet.Commands.RestoreRequest>().XmlDocFileSaveMode = Any<NuGet.Packaging.XmlDocFileSaveMode>());
        Try(() => _ = NuGet.Commands.RestoreRequest.DefaultDegreeOfConcurrency);
    }

    private static void ExerciseRestoreResult()
    {
        _ = typeof(NuGet.Commands.RestoreResult);
        Try(() => _ = new RestoreResultAccessor().GetCacheFilePath());
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().CompatibilityCheckResults);
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().ElapsedTime);
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().GetAllUnresolved());
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().LockFilePath);
        Try(() => Any<NuGet.Commands.RestoreResult>().LockFilePath = Any<string>());
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().MSBuildOutputFiles);
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().ProjectStyle);
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().RestoreGraphs);
        Try(() => _ = new NuGet.Commands.RestoreResult(Any<bool>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreTargetGraph>>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.CompatibilityCheckResult>>(), Any<System.Collections.Generic.IEnumerable<NuGet.Commands.MSBuildOutputFile>>(), Any<NuGet.ProjectModel.LockFile>(), Any<NuGet.ProjectModel.LockFile>(), Any<string>(), Any<NuGet.ProjectModel.CacheFile>(), Any<string>(), Any<string>(), Any<NuGet.ProjectModel.PackagesLockFile>(), Any<string>(), Any<NuGet.ProjectModel.DependencyGraphSpec>(), Any<NuGet.ProjectModel.ProjectStyle>(), Any<System.TimeSpan>()));
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().Success);
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().CommitAsync(Any<NuGet.Common.ILogger>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().GetAllInstalled());
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().LockFile);
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().LogMessages);
        Try(() => _ = Any<NuGet.Commands.RestoreResult>().PreviousLockFile);
    }

    private static void ExerciseRestoreResultPair()
    {
        _ = typeof(NuGet.Commands.RestoreResultPair);
        Try(() => _ = new NuGet.Commands.RestoreResultPair(Any<NuGet.Commands.RestoreSummaryRequest>(), Any<NuGet.Commands.RestoreResult>()));
        Try(() => _ = Any<NuGet.Commands.RestoreResultPair>().Result);
        Try(() => _ = Any<NuGet.Commands.RestoreResultPair>().SummaryRequest);
    }

    private static void ExerciseRestoreRunner()
    {
        _ = typeof(NuGet.Commands.RestoreRunner);
        Try(() => _ = NuGet.Commands.RestoreRunner.CommitAsync(Any<NuGet.Commands.RestoreResultPair>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = NuGet.Commands.RestoreRunner.GetInvalidInputErrorMessage(Any<string>()));
        Try(() => _ = NuGet.Commands.RestoreRunner.GetRequests(Any<NuGet.Commands.RestoreArgs>()));
        Try(() => _ = NuGet.Commands.RestoreRunner.RunAsync(Any<NuGet.Commands.RestoreArgs>()));
        Try(() => _ = NuGet.Commands.RestoreRunner.RunAsync(Any<NuGet.Commands.RestoreArgs>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = NuGet.Commands.RestoreRunner.RunWithoutCommit(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreSummaryRequest>>(), Any<NuGet.Commands.RestoreArgs>()));
        Try(() => _ = NuGet.Commands.RestoreRunner.RunWithoutCommitAsync(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreSummaryRequest>>(), Any<NuGet.Commands.RestoreArgs>(), Any<System.Threading.CancellationToken>()));
    }

    private static void ExerciseRestoreSpecException()
    {
        _ = typeof(NuGet.Commands.RestoreSpecException);
        Try(() => _ = Any<NuGet.Commands.RestoreSpecException>().Files);
        Try(() => _ = NuGet.Commands.RestoreSpecException.Create(Any<string>(), Any<System.Collections.Generic.IEnumerable<string>>()));
        Try(() => _ = NuGet.Commands.RestoreSpecException.Create(Any<string>(), Any<System.Collections.Generic.IEnumerable<string>>(), Any<System.Exception>()));
    }

    private static void ExerciseRestoreSummary()
    {
        _ = typeof(NuGet.Commands.RestoreSummary);
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().AuditRan);
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().ConfigFiles);
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().Errors);
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().FeedsUsed);
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().InputPath);
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().InstallCount);
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().NoOpRestore);
        Try(() => _ = new NuGet.Commands.RestoreSummary(Any<NuGet.Commands.RestoreResult>(), Any<string>(), Any<System.Collections.Generic.IEnumerable<string>>(), Any<System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository>>(), Any<System.Collections.Generic.IEnumerable<NuGet.Common.RestoreLogMessage>>()));
        Try(() => _ = new NuGet.Commands.RestoreSummary(Any<bool>()));
        Try(() => _ = new NuGet.Commands.RestoreSummary(Any<bool>(), Any<string>(), Any<System.Collections.Generic.IReadOnlyList<string>>(), Any<System.Collections.Generic.IReadOnlyList<string>>(), Any<int>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Common.IRestoreLogMessage>>()));
        Try(() => _ = Any<NuGet.Commands.RestoreSummary>().Success);
        Try(() => NuGet.Commands.RestoreSummary.Log(Any<NuGet.Common.ILogger>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Commands.RestoreSummary>>(), Any<bool>()));
    }

    private static void ExerciseRestoreSummaryRequest()
    {
        _ = typeof(NuGet.Commands.RestoreSummaryRequest);
        Try(() => _ = Any<NuGet.Commands.RestoreSummaryRequest>().ConfigFiles);
        Try(() => _ = Any<NuGet.Commands.RestoreSummaryRequest>().InputPath);
        Try(() => _ = Any<NuGet.Commands.RestoreSummaryRequest>().Request);
        Try(() => _ = new NuGet.Commands.RestoreSummaryRequest(Any<NuGet.Commands.RestoreRequest>(), Any<string>(), Any<System.Collections.Generic.IEnumerable<string>>(), Any<System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourceRepository>>()));
        Try(() => _ = Any<NuGet.Commands.RestoreSummaryRequest>().Sources);
    }

    private static void ExerciseRestoreTargetGraph()
    {
        _ = typeof(NuGet.Commands.RestoreTargetGraph);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().AnalyzeResult);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().Conflicts);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().Conventions);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().Flattened);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().Framework);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().Graphs);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().InConflict);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().Install);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().ResolvedDependencies);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().RuntimeGraph);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().RuntimeIdentifier);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().TargetAlias);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().TargetGraphName);
        Try(() => _ = Any<NuGet.Commands.RestoreTargetGraph>().Unresolved);
    }

    private static void ExerciseSignArgs()
    {
        _ = typeof(NuGet.Commands.SignArgs);
        Try(() => _ = Any<NuGet.Commands.SignArgs>().AllowUntrustedRoot);
        Try(() => Any<NuGet.Commands.SignArgs>().AllowUntrustedRoot = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().CertificateFingerprint);
        Try(() => Any<NuGet.Commands.SignArgs>().CertificateFingerprint = Any<string>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().CertificatePassword);
        Try(() => Any<NuGet.Commands.SignArgs>().CertificatePassword = Any<string>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().CertificatePath);
        Try(() => Any<NuGet.Commands.SignArgs>().CertificatePath = Any<string>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().CertificateStoreLocation);
        Try(() => Any<NuGet.Commands.SignArgs>().CertificateStoreLocation = Any<System.Security.Cryptography.X509Certificates.StoreLocation>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().CertificateStoreName);
        Try(() => Any<NuGet.Commands.SignArgs>().CertificateStoreName = Any<System.Security.Cryptography.X509Certificates.StoreName>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().CertificateSubjectName);
        Try(() => Any<NuGet.Commands.SignArgs>().CertificateSubjectName = Any<string>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().Logger);
        Try(() => Any<NuGet.Commands.SignArgs>().Logger = Any<NuGet.Common.ILogger>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().NonInteractive);
        Try(() => Any<NuGet.Commands.SignArgs>().NonInteractive = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().OutputDirectory);
        Try(() => Any<NuGet.Commands.SignArgs>().OutputDirectory = Any<string>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().Overwrite);
        Try(() => Any<NuGet.Commands.SignArgs>().Overwrite = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().PackagePaths);
        Try(() => Any<NuGet.Commands.SignArgs>().PackagePaths = Any<System.Collections.Generic.IReadOnlyList<string>>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().PasswordProvider);
        Try(() => Any<NuGet.Commands.SignArgs>().PasswordProvider = Any<NuGet.Commands.SignCommand.IPasswordProvider>());
        Try(() => _ = new NuGet.Commands.SignArgs());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().SignatureHashAlgorithm);
        Try(() => Any<NuGet.Commands.SignArgs>().SignatureHashAlgorithm = Any<NuGet.Common.HashAlgorithmName>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().TimestampHashAlgorithm);
        Try(() => Any<NuGet.Commands.SignArgs>().TimestampHashAlgorithm = Any<NuGet.Common.HashAlgorithmName>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().Timestamper);
        Try(() => Any<NuGet.Commands.SignArgs>().Timestamper = Any<string>());
        Try(() => _ = Any<NuGet.Commands.SignArgs>().Token);
        Try(() => Any<NuGet.Commands.SignArgs>().Token = Any<System.Threading.CancellationToken>());
    }

    private static void ExerciseSignCommand_IPasswordProvider()
    {
        _ = typeof(NuGet.Commands.SignCommand.IPasswordProvider);
    }

    private static void ExerciseSignCommandException()
    {
        _ = typeof(NuGet.Commands.SignCommandException);
        Try(() => _ = Any<NuGet.Commands.SignCommandException>().AsLogMessage());
        Try(() => _ = new NuGet.Commands.SignCommandException(Any<NuGet.Common.ILogMessage>()));
    }

    private static void ExerciseSignCommandRunner()
    {
        _ = typeof(NuGet.Commands.SignCommandRunner);
        Try(() => _ = Any<NuGet.Commands.SignCommandRunner>().ExecuteCommandAsync(Any<NuGet.Commands.SignArgs>()));
        Try(() => _ = Any<NuGet.Commands.SignCommandRunner>().ExecuteCommandAsync(Any<System.Collections.Generic.IEnumerable<string>>(), Any<NuGet.Packaging.Signing.SignPackageRequest>(), Any<string>(), Any<NuGet.Common.ILogger>(), Any<string>(), Any<bool>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = new NuGet.Commands.SignCommandRunner());
    }

    private static void ExerciseSourceRepositoryDependencyProvider()
    {
        _ = typeof(NuGet.Commands.SourceRepositoryDependencyProvider);
        Try(() => _ = Any<NuGet.Commands.SourceRepositoryDependencyProvider>().FindLibraryAsync(Any<NuGet.LibraryModel.LibraryRange>(), Any<NuGet.Frameworks.NuGetFramework>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Common.ILogger>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.SourceRepositoryDependencyProvider>().GetAllVersionsAsync(Any<string>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Common.ILogger>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.SourceRepositoryDependencyProvider>().GetDependenciesAsync(Any<NuGet.LibraryModel.LibraryIdentity>(), Any<NuGet.Frameworks.NuGetFramework>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Common.ILogger>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.SourceRepositoryDependencyProvider>().GetPackageDownloaderAsync(Any<NuGet.Packaging.Core.PackageIdentity>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<NuGet.Common.ILogger>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.SourceRepositoryDependencyProvider>().IsHttp);
        Try(() => _ = Any<NuGet.Commands.SourceRepositoryDependencyProvider>().Source);
        Try(() => _ = Any<NuGet.Commands.SourceRepositoryDependencyProvider>().SourceRepository);
        Try(() => _ = new NuGet.Commands.SourceRepositoryDependencyProvider(Any<NuGet.Protocol.Core.Types.SourceRepository>(), Any<NuGet.Common.ILogger>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<bool>(), Any<bool>()));
        Try(() => _ = new NuGet.Commands.SourceRepositoryDependencyProvider(Any<NuGet.Protocol.Core.Types.SourceRepository>(), Any<NuGet.Common.ILogger>(), Any<NuGet.Protocol.Core.Types.SourceCacheContext>(), Any<bool>(), Any<bool>(), Any<NuGet.Protocol.LocalPackageFileCache>(), Any<bool>()));
    }

    private static void ExerciseSourcesAction()
    {
        _ = typeof(NuGet.Commands.SourcesAction);
        Try(() => _ = NuGet.Commands.SourcesAction.Add);
        Try(() => _ = NuGet.Commands.SourcesAction.Disable);
        Try(() => _ = NuGet.Commands.SourcesAction.Enable);
        Try(() => _ = NuGet.Commands.SourcesAction.List);
        Try(() => _ = NuGet.Commands.SourcesAction.None);
        Try(() => _ = NuGet.Commands.SourcesAction.Remove);
        Try(() => _ = NuGet.Commands.SourcesAction.Update);
    }

    private static void ExerciseSourcesListFormat()
    {
        _ = typeof(NuGet.Commands.SourcesListFormat);
        Try(() => _ = NuGet.Commands.SourcesListFormat.Detailed);
        Try(() => _ = NuGet.Commands.SourcesListFormat.None);
        Try(() => _ = NuGet.Commands.SourcesListFormat.Short);
    }

    private static void ExerciseSpecValidationUtility()
    {
        _ = typeof(NuGet.Commands.SpecValidationUtility);
        Try(() => NuGet.Commands.SpecValidationUtility.ValidateDependencySpec(Any<NuGet.ProjectModel.DependencyGraphSpec>()));
        Try(() => NuGet.Commands.SpecValidationUtility.ValidateDependencySpec(Any<NuGet.ProjectModel.DependencyGraphSpec>(), Any<System.Collections.Generic.HashSet<string>>(), Any<NuGet.Common.ILogger>()));
        Try(() => NuGet.Commands.SpecValidationUtility.ValidateProjectSpec(Any<NuGet.ProjectModel.PackageSpec>()));
    }

    private static void ExerciseSymbolPackageFormat()
    {
        _ = typeof(NuGet.Commands.SymbolPackageFormat);
        Try(() => _ = NuGet.Commands.SymbolPackageFormat.Snupkg);
        Try(() => _ = NuGet.Commands.SymbolPackageFormat.SymbolsNupkg);
    }

    private static void ExerciseToolRestoreUtility()
    {
        _ = typeof(NuGet.Commands.ToolRestoreUtility);
        Try(() => _ = NuGet.Commands.ToolRestoreUtility.GetSpec(Any<string>(), Any<string>(), Any<NuGet.Versioning.VersionRange>(), Any<NuGet.Frameworks.NuGetFramework>(), Any<string>(), Any<System.Collections.Generic.IList<string>>(), Any<System.Collections.Generic.IList<NuGet.Configuration.PackageSource>>(), Any<NuGet.ProjectModel.WarningProperties>()));
        Try(() => _ = NuGet.Commands.ToolRestoreUtility.GetSubSetRequests(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreSummaryRequest>>()));
        Try(() => _ = NuGet.Commands.ToolRestoreUtility.GetSubSetRequestsForSingleId(Any<System.Collections.Generic.IEnumerable<NuGet.Commands.RestoreSummaryRequest>>()));
        Try(() => _ = NuGet.Commands.ToolRestoreUtility.GetToolDependencyOrNullFromSpec(Any<NuGet.ProjectModel.PackageSpec>()));
        Try(() => _ = NuGet.Commands.ToolRestoreUtility.GetToolIdOrNullFromSpec(Any<NuGet.ProjectModel.PackageSpec>()));
        Try(() => _ = NuGet.Commands.ToolRestoreUtility.GetToolTargetLibrary(Any<NuGet.ProjectModel.LockFile>(), Any<string>()));
        Try(() => _ = NuGet.Commands.ToolRestoreUtility.GetUniqueName(Any<string>(), Any<string>(), Any<NuGet.Versioning.VersionRange>()));
    }

    private static void ExerciseTrustedSignerActionsProvider()
    {
        _ = typeof(NuGet.Commands.TrustedSignerActionsProvider);
        Try(() => Any<NuGet.Commands.TrustedSignerActionsProvider>().AddOrUpdateTrustedSigner(Any<string>(), Any<string>(), Any<NuGet.Common.HashAlgorithmName>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Commands.TrustedSignerActionsProvider>().AddTrustedRepositoryAsync(Any<string>(), Any<System.Uri>(), Any<System.Collections.Generic.IEnumerable<string>>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.TrustedSignerActionsProvider>().AddTrustedSignerAsync(Any<string>(), Any<NuGet.Packaging.Signing.ISignedPackageReader>(), Any<NuGet.Packaging.Signing.VerificationTarget>(), Any<bool>(), Any<System.Collections.Generic.IEnumerable<string>>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = Any<NuGet.Commands.TrustedSignerActionsProvider>().SyncTrustedRepositoryAsync(Any<string>(), Any<System.Threading.CancellationToken>()));
        Try(() => _ = new NuGet.Commands.TrustedSignerActionsProvider(Any<NuGet.Packaging.Signing.ITrustedSignersProvider>(), Any<NuGet.Common.ILogger>()));
    }

    private static void ExerciseTrustedSignersArgs()
    {
        _ = typeof(NuGet.Commands.TrustedSignersArgs);
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().Action);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().Action = Any<NuGet.Commands.TrustedSignersArgs.TrustedSignersAction>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().AllowUntrustedRoot);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().AllowUntrustedRoot = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().Author);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().Author = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().CertificateFingerprint);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().CertificateFingerprint = Any<string>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().FingerprintAlgorithm);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().FingerprintAlgorithm = Any<string>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().Logger);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().Logger = Any<NuGet.Common.ILogger>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().Name);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().Name = Any<string>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().Owners);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().Owners = Any<System.Collections.Generic.IEnumerable<string>>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().PackagePath);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().PackagePath = Any<string>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().Repository);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().Repository = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.TrustedSignersArgs>().ServiceIndex);
        Try(() => Any<NuGet.Commands.TrustedSignersArgs>().ServiceIndex = Any<string>());
        Try(() => _ = new NuGet.Commands.TrustedSignersArgs());
    }

    private static void ExerciseTrustedSignersArgs_TrustedSignersAction()
    {
        _ = typeof(NuGet.Commands.TrustedSignersArgs.TrustedSignersAction);
        Try(() => _ = NuGet.Commands.TrustedSignersArgs.TrustedSignersAction.Add);
        Try(() => _ = NuGet.Commands.TrustedSignersArgs.TrustedSignersAction.List);
        Try(() => _ = NuGet.Commands.TrustedSignersArgs.TrustedSignersAction.Remove);
        Try(() => _ = NuGet.Commands.TrustedSignersArgs.TrustedSignersAction.Sync);
    }

    private static void ExerciseTrustedSignersCommandRunner()
    {
        _ = typeof(NuGet.Commands.TrustedSignersCommandRunner);
        Try(() => _ = Any<NuGet.Commands.TrustedSignersCommandRunner>().ExecuteCommandAsync(Any<NuGet.Commands.TrustedSignersArgs>()));
        Try(() => _ = new NuGet.Commands.TrustedSignersCommandRunner(Any<NuGet.Packaging.Signing.ITrustedSignersProvider>(), Any<NuGet.Configuration.IPackageSourceProvider>()));
    }

    private static void ExerciseUpdateClientCertArgs()
    {
        _ = typeof(NuGet.Commands.UpdateClientCertArgs);
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().Configfile);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().Configfile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().FindBy);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().FindBy = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().FindValue);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().FindValue = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().Force);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().Force = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().PackageSource);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().PackageSource = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().Password);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().Password = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().Path);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().Path = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().StoreLocation);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().StoreLocation = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().StoreName);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().StoreName = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateClientCertArgs>().StorePasswordInClearText);
        Try(() => Any<NuGet.Commands.UpdateClientCertArgs>().StorePasswordInClearText = Any<bool>());
        Try(() => _ = new NuGet.Commands.UpdateClientCertArgs());
    }

    private static void ExerciseUpdateClientCertRunner()
    {
        _ = typeof(NuGet.Commands.UpdateClientCertRunner);
        Try(() => NuGet.Commands.UpdateClientCertRunner.Run(Any<NuGet.Commands.UpdateClientCertArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseUpdateSourceArgs()
    {
        _ = typeof(NuGet.Commands.UpdateSourceArgs);
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().AllowInsecureConnections);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().AllowInsecureConnections = Any<bool>());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().Configfile);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().Configfile = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().Name);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().Name = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().Password);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().Password = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().ProtocolVersion);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().ProtocolVersion = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().Source);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().Source = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().StorePasswordInClearText);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().StorePasswordInClearText = Any<bool>());
        Try(() => _ = new NuGet.Commands.UpdateSourceArgs());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().Username);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().Username = Any<string>());
        Try(() => _ = Any<NuGet.Commands.UpdateSourceArgs>().ValidAuthenticationTypes);
        Try(() => Any<NuGet.Commands.UpdateSourceArgs>().ValidAuthenticationTypes = Any<string>());
    }

    private static void ExerciseUpdateSourceRunner()
    {
        _ = typeof(NuGet.Commands.UpdateSourceRunner);
        Try(() => NuGet.Commands.UpdateSourceRunner.Run(Any<NuGet.Commands.UpdateSourceArgs>(), Any<System.Func<NuGet.Common.ILogger>>()));
    }

    private static void ExerciseVerifyArgs()
    {
        _ = typeof(NuGet.Commands.VerifyArgs);
        Try(() => _ = Any<NuGet.Commands.VerifyArgs>().CertificateFingerprint);
        Try(() => Any<NuGet.Commands.VerifyArgs>().CertificateFingerprint = Any<System.Collections.Generic.IEnumerable<string>>());
        Try(() => _ = Any<NuGet.Commands.VerifyArgs>().LogLevel);
        Try(() => Any<NuGet.Commands.VerifyArgs>().LogLevel = Any<NuGet.Common.LogLevel>());
        Try(() => _ = Any<NuGet.Commands.VerifyArgs>().Logger);
        Try(() => Any<NuGet.Commands.VerifyArgs>().Logger = Any<NuGet.Common.ILogger>());
        Try(() => _ = Any<NuGet.Commands.VerifyArgs>().PackagePaths);
        Try(() => Any<NuGet.Commands.VerifyArgs>().PackagePaths = Any<System.Collections.Generic.IReadOnlyList<string>>());
        Try(() => _ = Any<NuGet.Commands.VerifyArgs>().Settings);
        Try(() => Any<NuGet.Commands.VerifyArgs>().Settings = Any<NuGet.Configuration.ISettings>());
        Try(() => _ = Any<NuGet.Commands.VerifyArgs>().Verifications);
        Try(() => Any<NuGet.Commands.VerifyArgs>().Verifications = Any<System.Collections.Generic.IList<NuGet.Commands.VerifyArgs.Verification>>());
        Try(() => _ = new NuGet.Commands.VerifyArgs());
    }

    private static void ExerciseVerifyArgs_Verification()
    {
        _ = typeof(NuGet.Commands.VerifyArgs.Verification);
        Try(() => _ = NuGet.Commands.VerifyArgs.Verification.All);
        Try(() => _ = NuGet.Commands.VerifyArgs.Verification.Signatures);
        Try(() => _ = NuGet.Commands.VerifyArgs.Verification.Unknown);
    }

    private static void ExerciseVerifyCommandRunner()
    {
        _ = typeof(NuGet.Commands.VerifyCommandRunner);
        Try(() => _ = Any<NuGet.Commands.VerifyCommandRunner>().ExecuteCommandAsync(Any<NuGet.Commands.VerifyArgs>()));
        Try(() => _ = new NuGet.Commands.VerifyCommandRunner());
    }

}

