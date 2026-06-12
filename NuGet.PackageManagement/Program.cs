#pragma warning disable

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Newtonsoft.Json.Linq;
using NuGet.Commands;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Frameworks;
using NuGet.LibraryModel;
using NuGet.PackageManagement;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.ProjectManagement;
using NuGet.ProjectManagement.Projects;
using NuGet.ProjectModel;
using NuGet.Protocol.Core.Types;
using NuGet.Resolver;
using NuGet.Versioning;

AotExerciser.Run();

internal static class AotExerciser
{
    public static void Run()
    {
        Exercise_NuGet_PackageManagement_ActionEventBase();
        Exercise_NuGet_PackageManagement_ActionsExecutedEventArgs();
        Exercise_NuGet_PackageManagement_ActionsTelemetryEvent();
        Exercise_NuGet_PackageManagement_ActionTelemetryStepEvent();
        Exercise_NuGet_PackageManagement_AssetsFileMissingStatusChanged();
        Exercise_NuGet_PackageManagement_AuditChecker();
        Exercise_NuGet_PackageManagement_AuditCheckResult();
        Exercise_NuGet_PackageManagement_BuildIntegratedProjectAction();
        Exercise_NuGet_PackageManagement_BuildIntegratedRestoreUtility();
        Exercise_NuGet_PackageManagement_DependencyGraphRestoreUtility();
        Exercise_NuGet_PackageManagement_ExceptionUtility();
        Exercise_NuGet_PackageManagement_GatherCache();
        Exercise_NuGet_PackageManagement_GatherCacheResult();
        Exercise_NuGet_PackageManagement_GatherContext();
        Exercise_NuGet_PackageManagement_GatherExceptionHelpers();
        Exercise_NuGet_PackageManagement_ICommonOperations();
        Exercise_NuGet_PackageManagement_IDEExecutionContext();
        Exercise_NuGet_PackageManagement_IDeleteOnRestartManager();
        Exercise_NuGet_PackageManagement_IInstallationCompatibility();
        Exercise_NuGet_PackageManagement_InstallationCompatibility();
        Exercise_NuGet_PackageManagement_IPackageProjectEventsProvider();
        Exercise_NuGet_PackageManagement_IPackageRestoreManager();
        Exercise_NuGet_PackageManagement_IProductUpdateService();
        Exercise_NuGet_PackageManagement_ISolutionManager();
        Exercise_NuGet_PackageManagement_LogUtility();
        Exercise_NuGet_PackageManagement_NuGetEventArgs_T();
        Exercise_NuGet_PackageManagement_NuGetPackageManager();
        Exercise_NuGet_PackageManagement_NuGetProjectAction();
        Exercise_NuGet_PackageManagement_NuGetProjectActionType();
        Exercise_NuGet_PackageManagement_NuGetProjectEventArgs();
        Exercise_NuGet_PackageManagement_PackageAlreadyInstalledException();
        Exercise_NuGet_PackageManagement_PackageDownloader();
        Exercise_NuGet_PackageManagement_PackageGraphAnalysisUtilities();
        Exercise_NuGet_PackageManagement_PackageManagementConstants();
        Exercise_NuGet_PackageManagement_PackageManagementContext();
        Exercise_NuGet_PackageManagement_PackagePreFetcher();
        Exercise_NuGet_PackageManagement_PackagePreFetcherResult();
        Exercise_NuGet_PackageManagement_PackageProjectEventArgs();
        Exercise_NuGet_PackageManagement_PackageProjectEvents();
        Exercise_NuGet_PackageManagement_PackageProjectEventsProvider();
        Exercise_NuGet_PackageManagement_PackageReferenceComparer();
        Exercise_NuGet_PackageManagement_PackageReferenceRollbackException();
        Exercise_NuGet_PackageManagement_PackageRestoreConsent();
        Exercise_NuGet_PackageManagement_PackageRestoreContext();
        Exercise_NuGet_PackageManagement_PackageRestoreData();
        Exercise_NuGet_PackageManagement_PackageRestoredEventArgs();
        Exercise_NuGet_PackageManagement_PackageRestoreFailedEventArgs();
        Exercise_NuGet_PackageManagement_PackageRestoreManager();
        Exercise_NuGet_PackageManagement_PackageRestoreResult();
        Exercise_NuGet_PackageManagement_PackagesFolderPathUtility();
        Exercise_NuGet_PackageManagement_PackagesMarkedForDeletionEventArgs();
        Exercise_NuGet_PackageManagement_PackagesMissingStatusEventArgs();
        Exercise_NuGet_PackageManagement_PackageWithDependants();
        Exercise_NuGet_PackageManagement_ProductUpdateAvailableEventArgs();
        Exercise_NuGet_PackageManagement_ProjectContextLogger();
        Exercise_NuGet_PackageManagement_PrunePackageTree();
        Exercise_NuGet_PackageManagement_ResolutionContext();
        Exercise_NuGet_PackageManagement_ResolvedAction();
        Exercise_NuGet_PackageManagement_ResolvedPackage();
        Exercise_NuGet_PackageManagement_ResolverGather();
        Exercise_NuGet_PackageManagement_SourceRepositoryComparer();
        Exercise_NuGet_PackageManagement_TelemetryConstants();
        Exercise_NuGet_PackageManagement_UninstallationContext();
        Exercise_NuGet_PackageManagement_UninstallResolver();
        Exercise_NuGet_PackageManagement_UriHelper();
        Exercise_NuGet_PackageManagement_Utility_PackagesConfigLockFileUtility();
        Exercise_NuGet_PackageManagement_VersionConstraints();
        Exercise_NuGet_ProjectManagement();
        Exercise_NuGet_ProjectManagement_BuildIntegratedInstallationContext();
        Exercise_NuGet_ProjectManagement_BuildIntegratedPackageReference();
        Exercise_NuGet_ProjectManagement_BuildIntegratedProjectUtility();
        Exercise_NuGet_ProjectManagement_CollectionsUtility();
        Exercise_NuGet_ProjectManagement_ConsoleProjectContext();
        Exercise_NuGet_ProjectManagement_Constants();
        Exercise_NuGet_ProjectManagement_DependencyGraphCacheContext();
        Exercise_NuGet_ProjectManagement_EmptyNuGetProjectContext();
        Exercise_NuGet_ProjectManagement_ExecutionContext();
        Exercise_NuGet_ProjectManagement_FileConflictAction();
        Exercise_NuGet_ProjectManagement_FileSystemUtility();
        Exercise_NuGet_ProjectManagement_FileTransformExtensions();
        Exercise_NuGet_ProjectManagement_FolderNuGetProject();
        Exercise_NuGet_ProjectManagement_IDependencyGraphProject();
        Exercise_NuGet_ProjectManagement_ImportLocation();
        Exercise_NuGet_ProjectManagement_IMSBuildNuGetProjectContext();
        Exercise_NuGet_ProjectManagement_IMSBuildProjectSystem();
        Exercise_NuGet_ProjectManagement_InternalZipFileInfo();
        Exercise_NuGet_ProjectManagement_INuGetProjectContext();
        Exercise_NuGet_ProjectManagement_INuGetProjectServices();
        Exercise_NuGet_ProjectManagement_IPackageEventsProvider();
        Exercise_NuGet_ProjectManagement_IPackageFileTransformer();
        Exercise_NuGet_ProjectManagement_IProjectScriptHostService();
        Exercise_NuGet_ProjectManagement_IProjectSystemCapabilities();
        Exercise_NuGet_ProjectManagement_IProjectSystemReferencesReader();
        Exercise_NuGet_ProjectManagement_IProjectSystemReferencesService();
        Exercise_NuGet_ProjectManagement_IProjectSystemService();
        Exercise_NuGet_ProjectManagement_ISourceControlManagerProvider();
        Exercise_NuGet_ProjectManagement_JsonConfigUtility();
        Exercise_NuGet_ProjectManagement_LoggerAdapter();
        Exercise_NuGet_ProjectManagement_MessageLevel();
        Exercise_NuGet_ProjectManagement_MessageLevelExtensions();
        Exercise_NuGet_ProjectManagement_MSBuildNuGetProject();
        Exercise_NuGet_ProjectManagement_MSBuildNuGetProjectSystemUtility();
        Exercise_NuGet_ProjectManagement_NuGetActionType();
        Exercise_NuGet_ProjectManagement_NuGetProject();
        Exercise_NuGet_ProjectManagement_NuGetProjectMetadataKeys();
        Exercise_NuGet_ProjectManagement_PackageEventArgs();
        Exercise_NuGet_ProjectManagement_PackageEvents();
        Exercise_NuGet_ProjectManagement_PackageEventsProvider();
        Exercise_NuGet_ProjectManagement_PackagesConfigNuGetProject();
        Exercise_NuGet_ProjectManagement_PowerShellScripts();
        Exercise_NuGet_ProjectManagement_Preprocessor();
        Exercise_NuGet_ProjectManagement_ProjectBuildProperties();
        Exercise_NuGet_ProjectManagement_ProjectItemProperties();
        Exercise_NuGet_ProjectManagement_ProjectItems();
        Exercise_NuGet_ProjectManagement_Projects_BuildIntegratedNuGetProject();
        Exercise_NuGet_ProjectManagement_Projects_INuGetIntegratedProject();
        Exercise_NuGet_ProjectManagement_Projects_ProjectJsonNuGetProject();
        Exercise_NuGet_ProjectManagement_SourceControlManager();
        Exercise_NuGet_ProjectManagement_SourceControlUtility();
        Exercise_NuGet_ProjectManagement_StreamUtility();
        Exercise_NuGet_ProjectManagement_XdtTransformer();
        Exercise_NuGet_ProjectManagement_XElementExtensions();
        Exercise_NuGet_ProjectManagement_XmlTransformer();
        Exercise_NuGet_ProjectManagement_XmlUtility();
    }

    private static void Exercise_NuGet_PackageManagement_ActionEventBase()
    {
        _ = typeof(global::NuGet.PackageManagement.ActionEventBase);
        global::NuGet.PackageManagement.ActionEventBase value = default;
        string arg1 = default;
        string arg2 = default;
        string[] arg3 = default;
        System.DateTimeOffset arg4 = default;
        NuGet.Common.NuGetOperationStatus arg5 = default;
        int arg6 = default;
        System.DateTimeOffset arg7 = default;
        double arg8 = default;
        _ = new global::NuGet.PackageManagement.ActionEventBase(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        _ = value.Duration;
        _ = value.EndTime;
        _ = value.OperationId;
        _ = value.PackagesCount;
        _ = value.ProjectIds;
        _ = value.ProjectsCount;
        _ = value.StartTime;
        _ = value.Status;
    }

    private static void Exercise_NuGet_PackageManagement_ActionsExecutedEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.ActionsExecutedEventArgs);
        global::NuGet.PackageManagement.ActionsExecutedEventArgs value = default;
        _ = value.Actions;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.ResolvedAction> arg1 = default;
        _ = new global::NuGet.PackageManagement.ActionsExecutedEventArgs(arg1);
    }

    private static void Exercise_NuGet_PackageManagement_ActionsTelemetryEvent()
    {
        _ = typeof(global::NuGet.PackageManagement.ActionsTelemetryEvent);
        global::NuGet.PackageManagement.ActionsTelemetryEvent value = default;
        string arg1 = default;
        string[] arg2 = default;
        NuGet.PackageManagement.NuGetProjectActionType arg3 = default;
        System.DateTimeOffset arg4 = default;
        NuGet.Common.NuGetOperationStatus arg5 = default;
        int arg6 = default;
        System.DateTimeOffset arg7 = default;
        double arg8 = default;
        _ = new global::NuGet.PackageManagement.ActionsTelemetryEvent(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8);
        _ = value.OperationType;
        _ = global::NuGet.PackageManagement.ActionsTelemetryEvent.NugetActionEventName;
    }

    private static void Exercise_NuGet_PackageManagement_ActionTelemetryStepEvent()
    {
        _ = typeof(global::NuGet.PackageManagement.ActionTelemetryStepEvent);
        global::NuGet.PackageManagement.ActionTelemetryStepEvent value = default;
        string arg1 = default;
        string arg2 = default;
        double arg3 = default;
        _ = new global::NuGet.PackageManagement.ActionTelemetryStepEvent(arg1, arg2, arg3);
        _ = value.Duration;
        _ = value.ParentId;
        _ = value.SubStepName;
        _ = global::NuGet.PackageManagement.ActionTelemetryStepEvent.NugetActionStepsEventName;
    }

    private static void Exercise_NuGet_PackageManagement_AssetsFileMissingStatusChanged()
    {
        _ = typeof(global::NuGet.PackageManagement.AssetsFileMissingStatusChanged);
        global::NuGet.PackageManagement.AssetsFileMissingStatusChanged handler = static (_, _) => { };
        _ = handler;
    }

    private static void Exercise_NuGet_PackageManagement_AuditChecker()
    {
        _ = typeof(global::NuGet.PackageManagement.AuditChecker);
        global::NuGet.PackageManagement.AuditChecker value = default;
        System.Collections.Generic.List<NuGet.Protocol.Core.Types.SourceRepository> arg1 = default;
        System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourceRepository>? arg2 = default;
        NuGet.Protocol.Core.Types.SourceCacheContext arg3 = default;
        NuGet.Common.ILogger arg4 = default;
        _ = new global::NuGet.PackageManagement.AuditChecker(arg1, arg2, arg3, arg4);
        System.Collections.Generic.List<NuGet.Protocol.Core.Types.SourceRepository> arg5 = default;
        NuGet.Protocol.Core.Types.SourceCacheContext arg6 = default;
        NuGet.Common.ILogger arg7 = default;
        _ = new global::NuGet.PackageManagement.AuditChecker(arg5, arg6, arg7);
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.PackageRestoreData> arg8 = default;
        System.Collections.Generic.Dictionary<string, NuGet.ProjectModel.RestoreAuditProperties> arg9 = default;
        System.Threading.CancellationToken arg10 = default;
        _ = value.CheckPackageVulnerabilitiesAsync(arg8, arg9, arg10);
    }

    private static void Exercise_NuGet_PackageManagement_AuditCheckResult()
    {
        _ = typeof(global::NuGet.PackageManagement.AuditCheckResult);
        global::NuGet.PackageManagement.AuditCheckResult value = default;
        NuGet.Common.TelemetryEvent arg1 = default;
        value.AddMetricsToTelemetry(arg1);
        _ = value.Warnings;
    }

    private static void Exercise_NuGet_PackageManagement_BuildIntegratedProjectAction()
    {
        _ = typeof(global::NuGet.PackageManagement.BuildIntegratedProjectAction);
        global::NuGet.PackageManagement.BuildIntegratedProjectAction value = default;
        _ = value.GetProjectActions();
        _ = value.OriginalLockFile;
        _ = value.RestoreResult;
        _ = value.RestoreResultPair;
        _ = value.Sources;
    }

    private static void Exercise_NuGet_PackageManagement_BuildIntegratedRestoreUtility()
    {
        _ = typeof(global::NuGet.PackageManagement.BuildIntegratedRestoreUtility);
        NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject arg1 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg2 = default;
        NuGet.Packaging.FallbackPackagePathResolver arg3 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg4 = default;
        System.Threading.CancellationToken arg5 = default;
        _ = global::NuGet.PackageManagement.BuildIntegratedRestoreUtility.ExecuteInitPs1ScriptsAsync(arg1, arg2, arg3, arg4, arg5);
        NuGet.ProjectModel.LockFile arg6 = default;
        NuGet.ProjectModel.LockFile arg7 = default;
        _ = global::NuGet.PackageManagement.BuildIntegratedRestoreUtility.GetAddedPackages(arg6, arg7);
        System.Collections.Generic.IReadOnlyList<NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject> arg8 = default;
        NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject arg9 = default;
        NuGet.ProjectModel.DependencyGraphSpec arg10 = default;
        _ = global::NuGet.PackageManagement.BuildIntegratedRestoreUtility.GetParentProjectsInClosure(arg8, arg9, arg10);
        NuGet.ProjectModel.LockFile arg11 = default;
        NuGet.Packaging.FallbackPackagePathResolver arg12 = default;
        NuGet.Packaging.Core.PackageIdentity arg13 = default;
        global::NuGet.PackageManagement.BuildIntegratedRestoreUtility.UpdatePackageReferenceMetadata(arg11, arg12, arg13);
    }

    private static void Exercise_NuGet_PackageManagement_DependencyGraphRestoreUtility()
    {
        _ = typeof(global::NuGet.PackageManagement.DependencyGraphRestoreUtility);
        NuGet.ProjectManagement.IDependencyGraphProject arg1 = default;
        NuGet.ProjectManagement.DependencyGraphCacheContext arg2 = default;
        _ = global::NuGet.PackageManagement.DependencyGraphRestoreUtility.GetProjectSpec(arg1, arg2);
        NuGet.PackageManagement.ISolutionManager arg3 = default;
        NuGet.ProjectManagement.DependencyGraphCacheContext arg4 = default;
        _ = global::NuGet.PackageManagement.DependencyGraphRestoreUtility.GetSolutionRestoreSpec(arg3, arg4);
        NuGet.PackageManagement.ISolutionManager arg5 = default;
        NuGet.ProjectManagement.DependencyGraphCacheContext arg6 = default;
        _ = global::NuGet.PackageManagement.DependencyGraphRestoreUtility.GetSolutionRestoreSpecAndAdditionalMessages(arg5, arg6);
        NuGet.ProjectModel.DependencyGraphSpec arg7 = default;
        _ = global::NuGet.PackageManagement.DependencyGraphRestoreUtility.IsRestoreRequired(arg7);
        NuGet.PackageManagement.ISolutionManager arg8 = default;
        NuGet.ProjectModel.DependencyGraphSpec arg9 = default;
        NuGet.ProjectManagement.DependencyGraphCacheContext arg10 = default;
        NuGet.Commands.RestoreCommandProvidersCache arg11 = default;
        System.Action<NuGet.Protocol.Core.Types.SourceCacheContext> arg12 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg13 = default;
        System.Guid arg14 = default;
        bool arg15 = default;
        bool arg16 = default;
        NuGet.Common.ILogger arg17 = default;
        System.Threading.CancellationToken arg18 = default;
        _ = global::NuGet.PackageManagement.DependencyGraphRestoreUtility.RestoreAsync(arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16, arg17, arg18);
        NuGet.ProjectModel.DependencyGraphSpec arg19 = default;
        NuGet.ProjectManagement.DependencyGraphCacheContext arg20 = default;
        NuGet.Commands.RestoreCommandProvidersCache arg21 = default;
        System.Action<NuGet.Protocol.Core.Types.SourceCacheContext> arg22 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg23 = default;
        System.Guid arg24 = default;
        bool arg25 = default;
        bool arg26 = default;
        System.Collections.Generic.IReadOnlyList<NuGet.ProjectModel.IAssetsLogMessage> arg27 = default;
        NuGet.Commands.IRestoreProgressReporter arg28 = default;
        NuGet.Common.ILogger arg29 = default;
        System.Threading.CancellationToken arg30 = default;
        _ = global::NuGet.PackageManagement.DependencyGraphRestoreUtility.RestoreAsync(arg19, arg20, arg21, arg22, arg23, arg24, arg25, arg26, arg27, arg28, arg29, arg30);
    }

    private static void Exercise_NuGet_PackageManagement_ExceptionUtility()
    {
        _ = typeof(global::NuGet.PackageManagement.ExceptionUtility);
        System.Exception arg1 = default;
        _ = global::NuGet.PackageManagement.ExceptionUtility.GetRootException(arg1);
        System.Exception arg2 = default;
        _ = global::NuGet.PackageManagement.ExceptionUtility.Unwrap(arg2);
    }

    private static void Exercise_NuGet_PackageManagement_GatherCache()
    {
        _ = typeof(global::NuGet.PackageManagement.GatherCache);
        global::NuGet.PackageManagement.GatherCache value = default;
        NuGet.Configuration.PackageSource arg1 = default;
        string arg2 = default;
        NuGet.Frameworks.NuGetFramework arg3 = default;
        System.Collections.Generic.List<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg4 = default;
        value.AddAllPackagesForId(arg1, arg2, arg3, arg4);
        NuGet.Configuration.PackageSource arg5 = default;
        NuGet.Packaging.Core.PackageIdentity arg6 = default;
        NuGet.Frameworks.NuGetFramework arg7 = default;
        NuGet.Protocol.Core.Types.SourcePackageDependencyInfo arg8 = default;
        value.AddPackageFromSingleVersionLookup(arg5, arg6, arg7, arg8);
        _ = new global::NuGet.PackageManagement.GatherCache();
        NuGet.Configuration.PackageSource arg9 = default;
        NuGet.Packaging.Core.PackageIdentity arg10 = default;
        NuGet.Frameworks.NuGetFramework arg11 = default;
        _ = value.GetPackage(arg9, arg10, arg11);
        NuGet.Configuration.PackageSource arg12 = default;
        string arg13 = default;
        NuGet.Frameworks.NuGetFramework arg14 = default;
        _ = value.GetPackages(arg12, arg13, arg14);
    }

    private static void Exercise_NuGet_PackageManagement_GatherCacheResult()
    {
        _ = typeof(global::NuGet.PackageManagement.GatherCacheResult);
        global::NuGet.PackageManagement.GatherCacheResult value = default;
        bool arg1 = default;
        System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg2 = default;
        _ = new global::NuGet.PackageManagement.GatherCacheResult(arg1, arg2);
        _ = value.HasEntry;
        _ = value.Packages;
    }

    private static void Exercise_NuGet_PackageManagement_GatherContext()
    {
        _ = typeof(global::NuGet.PackageManagement.GatherContext);
        global::NuGet.PackageManagement.GatherContext value = default;
        _ = value.AllSources;
        value.AllSources = default;
        _ = value.AllowDowngrades;
        value.AllowDowngrades = default;
        _ = new global::NuGet.PackageManagement.GatherContext();
        NuGet.Configuration.PackageSourceMapping arg1 = default;
        _ = new global::NuGet.PackageManagement.GatherContext(arg1);
        _ = value.InstalledPackages;
        value.InstalledPackages = default;
        _ = value.IsUpdateAll;
        value.IsUpdateAll = default;
        _ = value.Log;
        _ = value.PackageSourceMapping;
        _ = value.PackagesFolderSource;
        value.PackagesFolderSource = default;
        _ = value.PrimarySources;
        value.PrimarySources = default;
        _ = value.PrimaryTargetIds;
        value.PrimaryTargetIds = default;
        _ = value.PrimaryTargets;
        value.PrimaryTargets = default;
        _ = value.ProjectContext;
        value.ProjectContext = default;
        _ = value.ResolutionContext;
        value.ResolutionContext = default;
        _ = value.TargetFramework;
        value.TargetFramework = default;
    }

    private static void Exercise_NuGet_PackageManagement_GatherExceptionHelpers()
    {
        _ = typeof(global::NuGet.PackageManagement.GatherExceptionHelpers);
        string arg1 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.PackageReference> arg2 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageDependencyInfo> arg3 = default;
        global::NuGet.PackageManagement.GatherExceptionHelpers.ThrowIfNewerVersionAlreadyReferenced(arg1, arg2, arg3);
        System.Collections.Generic.IEnumerable<string> arg4 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.PackageReference> arg5 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageDependencyInfo> arg6 = default;
        NuGet.Common.ILogger arg7 = default;
        global::NuGet.PackageManagement.GatherExceptionHelpers.ThrowIfVersionIsDisallowedByPackagesConfig(arg4, arg5, arg6, arg7);
        string arg8 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.PackageReference> arg9 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageDependencyInfo> arg10 = default;
        NuGet.Common.ILogger arg11 = default;
        global::NuGet.PackageManagement.GatherExceptionHelpers.ThrowIfVersionIsDisallowedByPackagesConfig(arg8, arg9, arg10, arg11);
    }

    private static void Exercise_NuGet_PackageManagement_ICommonOperations()
    {
        _ = typeof(global::NuGet.PackageManagement.ICommonOperations);
        global::NuGet.PackageManagement.ICommonOperations value = default;
        NuGet.PackageManagement.ISolutionManager arg1 = default;
        _ = value.CollapseAllNodes(arg1);
        string arg2 = default;
        _ = value.OpenFile(arg2);
        NuGet.PackageManagement.ISolutionManager arg3 = default;
        _ = value.SaveSolutionExplorerNodeStates(arg3);
    }

    private static void Exercise_NuGet_PackageManagement_IDEExecutionContext()
    {
        _ = typeof(global::NuGet.PackageManagement.IDEExecutionContext);
        global::NuGet.PackageManagement.IDEExecutionContext value = default;
        NuGet.PackageManagement.ISolutionManager arg1 = default;
        _ = value.CollapseAllNodes(arg1);
        _ = value.CommonOperations;
        _ = value.IDEDirectInstall;
        value.IDEDirectInstall = default;
        NuGet.PackageManagement.ICommonOperations arg2 = default;
        _ = new global::NuGet.PackageManagement.IDEExecutionContext(arg2);
        NuGet.PackageManagement.ISolutionManager arg3 = default;
        _ = value.SaveExpandedNodeStates(arg3);
        string arg4 = default;
        _ = value.OpenFile(arg4);
    }

    private static void Exercise_NuGet_PackageManagement_IDeleteOnRestartManager()
    {
        _ = typeof(global::NuGet.PackageManagement.IDeleteOnRestartManager);
        global::NuGet.PackageManagement.IDeleteOnRestartManager value = default;
        value.CheckAndRaisePackageDirectoriesMarkedForDeletion();
        NuGet.ProjectManagement.INuGetProjectContext arg1 = default;
        _ = value.DeleteMarkedPackageDirectoriesAsync(arg1);
        _ = value.GetPackageDirectoriesMarkedForDeletion();
        NuGet.Packaging.Core.PackageIdentity arg2 = default;
        string arg3 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg4 = default;
        value.MarkPackageDirectoryForDeletion(arg2, arg3, arg4);
        value.PackagesMarkedForDeletionFound += default;
        value.PackagesMarkedForDeletionFound -= default;
    }

    private static void Exercise_NuGet_PackageManagement_IInstallationCompatibility()
    {
        _ = typeof(global::NuGet.PackageManagement.IInstallationCompatibility);
        global::NuGet.PackageManagement.IInstallationCompatibility value = default;
        NuGet.ProjectManagement.NuGetProject arg1 = default;
        NuGet.Common.INuGetPathContext arg2 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg3 = default;
        NuGet.Commands.RestoreResult arg4 = default;
        value.EnsurePackageCompatibility(arg1, arg2, arg3, arg4);
        NuGet.ProjectManagement.NuGetProject arg5 = default;
        NuGet.Packaging.Core.PackageIdentity arg6 = default;
        NuGet.Protocol.Core.Types.DownloadResourceResult arg7 = default;
        System.Threading.CancellationToken arg8 = default;
        _ = value.EnsurePackageCompatibilityAsync(arg5, arg6, arg7, arg8);
    }

    private static void Exercise_NuGet_PackageManagement_InstallationCompatibility()
    {
        _ = typeof(global::NuGet.PackageManagement.InstallationCompatibility);
        global::NuGet.PackageManagement.InstallationCompatibility value = default;
        NuGet.ProjectManagement.NuGetProject arg1 = default;
        NuGet.Common.INuGetPathContext arg2 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg3 = default;
        NuGet.Commands.RestoreResult arg4 = default;
        value.EnsurePackageCompatibility(arg1, arg2, arg3, arg4);
        NuGet.ProjectManagement.NuGetProject arg5 = default;
        NuGet.Packaging.Core.PackageIdentity arg6 = default;
        NuGet.Protocol.Core.Types.DownloadResourceResult arg7 = default;
        System.Threading.CancellationToken arg8 = default;
        _ = value.EnsurePackageCompatibilityAsync(arg5, arg6, arg7, arg8);
        _ = new global::NuGet.PackageManagement.InstallationCompatibility();
        _ = global::NuGet.PackageManagement.InstallationCompatibility.Instance;
    }

    private static void Exercise_NuGet_PackageManagement_IPackageProjectEventsProvider()
    {
        _ = typeof(global::NuGet.PackageManagement.IPackageProjectEventsProvider);
        global::NuGet.PackageManagement.IPackageProjectEventsProvider value = default;
        _ = value.GetPackageProjectEvents();
    }

    private static void Exercise_NuGet_PackageManagement_IPackageRestoreManager()
    {
        _ = typeof(global::NuGet.PackageManagement.IPackageRestoreManager);
        global::NuGet.PackageManagement.IPackageRestoreManager value = default;
        value.AssetsFileMissingStatusChanged += default;
        value.AssetsFileMissingStatusChanged -= default;
        string arg1 = default;
        System.Threading.CancellationToken arg2 = default;
        _ = value.GetPackagesInSolutionAsync(arg1, arg2);
        string arg3 = default;
        System.Collections.Generic.Dictionary<NuGet.Packaging.PackageReference, System.Collections.Generic.List<string>> arg4 = default;
        _ = value.GetPackagesRestoreData(arg3, arg4);
        value.PackageRestoreFailedEvent += default;
        value.PackageRestoreFailedEvent -= default;
        value.PackageRestoredEvent += default;
        value.PackageRestoredEvent -= default;
        value.PackagesMissingStatusChanged += default;
        value.PackagesMissingStatusChanged -= default;
        bool arg5 = default;
        value.RaiseAssetsFileMissingEventForProjectAsync(arg5);
        string arg6 = default;
        System.Threading.CancellationToken arg7 = default;
        _ = value.RaisePackagesMissingEventForSolutionAsync(arg6, arg7);
        string arg8 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.PackageRestoreData> arg9 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg10 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg11 = default;
        NuGet.Common.ILogger arg12 = default;
        System.Threading.CancellationToken arg13 = default;
        _ = value.RestoreMissingPackagesAsync(arg8, arg9, arg10, arg11, arg12, arg13);
        string arg14 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg15 = default;
        NuGet.Common.ILogger arg16 = default;
        System.Threading.CancellationToken arg17 = default;
        _ = value.RestoreMissingPackagesInSolutionAsync(arg14, arg15, arg16, arg17);
    }

    private static void Exercise_NuGet_PackageManagement_IProductUpdateService()
    {
        _ = typeof(global::NuGet.PackageManagement.IProductUpdateService);
        global::NuGet.PackageManagement.IProductUpdateService value = default;
        value.CheckForAvailableUpdateAsync();
        bool arg1 = default;
        value.DeclineUpdate(arg1);
        value.Update();
        value.UpdateAvailable += default;
        value.UpdateAvailable -= default;
    }

    private static void Exercise_NuGet_PackageManagement_ISolutionManager()
    {
        _ = typeof(global::NuGet.PackageManagement.ISolutionManager);
        global::NuGet.PackageManagement.ISolutionManager value = default;
        value.ActionsExecuted += default;
        value.ActionsExecuted -= default;
        value.AfterNuGetCacheUpdated += default;
        value.AfterNuGetCacheUpdated -= default;
        value.AfterNuGetProjectRenamed += default;
        value.AfterNuGetProjectRenamed -= default;
        _ = value.DoesNuGetSupportsAnyProjectAsync();
        value.EnsureSolutionIsLoaded();
        string arg1 = default;
        _ = value.GetNuGetProjectAsync(arg1);
        NuGet.ProjectManagement.NuGetProject arg2 = default;
        _ = value.GetNuGetProjectSafeNameAsync(arg2);
        _ = value.GetNuGetProjectsAsync();
        _ = value.IsSolutionAvailableAsync();
        _ = value.IsSolutionOpen;
        value.NuGetProjectAdded += default;
        value.NuGetProjectAdded -= default;
        _ = value.NuGetProjectContext;
        value.NuGetProjectContext = default;
        value.NuGetProjectRemoved += default;
        value.NuGetProjectRemoved -= default;
        value.NuGetProjectRenamed += default;
        value.NuGetProjectRenamed -= default;
        value.NuGetProjectUpdated += default;
        value.NuGetProjectUpdated -= default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.ResolvedAction> arg3 = default;
        value.OnActionsExecuted(arg3);
        value.SolutionClosed += default;
        value.SolutionClosed -= default;
        value.SolutionClosing += default;
        value.SolutionClosing -= default;
        _ = value.SolutionDirectory;
        value.SolutionOpened += default;
        value.SolutionOpened -= default;
        value.SolutionOpening += default;
        value.SolutionOpening -= default;
    }

    private static void Exercise_NuGet_PackageManagement_LogUtility()
    {
        _ = typeof(global::NuGet.PackageManagement.LogUtility);
        NuGet.Common.LogLevel arg1 = default;
        _ = global::NuGet.PackageManagement.LogUtility.LogLevelToMessageLevel(arg1);
    }

    private static void Exercise_NuGet_PackageManagement_NuGetEventArgs_T()
    {
        _ = typeof(global::NuGet.PackageManagement.NuGetEventArgs<object>);
        global::NuGet.PackageManagement.NuGetEventArgs<object> value = default;
        _ = value.Arg;
        object arg1 = default;
        _ = new global::NuGet.PackageManagement.NuGetEventArgs<object>(arg1);
    }

    private static void Exercise_NuGet_PackageManagement_NuGetPackageManager()
    {
        _ = typeof(global::NuGet.PackageManagement.NuGetPackageManager);
        global::NuGet.PackageManagement.NuGetPackageManager value = default;
        value.BatchEnd += default;
        value.BatchEnd -= default;
        value.BatchStart += default;
        value.BatchStart -= default;
        NuGet.Packaging.Core.PackageIdentity arg1 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg2 = default;
        System.Threading.CancellationToken arg3 = default;
        _ = value.CopySatelliteFilesAsync(arg1, arg2, arg3);
        _ = value.DeleteOnRestartManager;
        NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject arg4 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg5 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg6 = default;
        System.Threading.CancellationToken arg7 = default;
        _ = value.ExecuteBuildIntegratedProjectActionsAsync(arg4, arg5, arg6, arg7);
        NuGet.ProjectManagement.NuGetProject arg8 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg9 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg10 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg11 = default;
        System.Threading.CancellationToken arg12 = default;
        _ = value.ExecuteNuGetProjectActionsAsync(arg8, arg9, arg10, arg11, arg12);
        NuGet.ProjectManagement.NuGetProject arg13 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg14 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg15 = default;
        NuGet.Protocol.Core.Types.SourceCacheContext arg16 = default;
        System.Threading.CancellationToken arg17 = default;
        _ = value.ExecuteNuGetProjectActionsAsync(arg13, arg14, arg15, arg16, arg17);
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.NuGetProject> arg18 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg19 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg20 = default;
        NuGet.Protocol.Core.Types.SourceCacheContext arg21 = default;
        System.Threading.CancellationToken arg22 = default;
        _ = value.ExecuteNuGetProjectActionsAsync(arg18, arg19, arg20, arg21, arg22);
        NuGet.ProjectManagement.NuGetProject arg23 = default;
        System.Threading.CancellationToken arg24 = default;
        bool arg25 = default;
        _ = value.GetInstalledPackagesDependencyInfo(arg23, arg24, arg25);
        NuGet.ProjectManagement.NuGetProject arg26 = default;
        System.Threading.CancellationToken arg27 = default;
        _ = value.GetInstalledPackagesInDependencyOrder(arg26, arg27);
        _ = value.GlobalPackageFolderRepositories;
        NuGet.ProjectManagement.NuGetProject arg28 = default;
        NuGet.Packaging.Core.PackageIdentity arg29 = default;
        NuGet.PackageManagement.ResolutionContext arg30 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg31 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg32 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg33 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg34 = default;
        System.Threading.CancellationToken arg35 = default;
        _ = value.InstallPackageAsync(arg28, arg29, arg30, arg31, arg32, arg33, arg34, arg35);
        NuGet.ProjectManagement.NuGetProject arg36 = default;
        NuGet.Packaging.Core.PackageIdentity arg37 = default;
        NuGet.PackageManagement.ResolutionContext arg38 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg39 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg40 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg41 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg42 = default;
        System.Threading.CancellationToken arg43 = default;
        _ = value.InstallPackageAsync(arg36, arg37, arg38, arg39, arg40, arg41, arg42, arg43);
        NuGet.ProjectManagement.NuGetProject arg44 = default;
        NuGet.Packaging.Core.PackageIdentity arg45 = default;
        NuGet.PackageManagement.ResolutionContext arg46 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg47 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg48 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg49 = default;
        System.Threading.CancellationToken arg50 = default;
        _ = value.InstallPackageAsync(arg44, arg45, arg46, arg47, arg48, arg49, arg50);
        NuGet.ProjectManagement.NuGetProject arg51 = default;
        NuGet.Packaging.Core.PackageIdentity arg52 = default;
        NuGet.PackageManagement.ResolutionContext arg53 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg54 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg55 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg56 = default;
        System.Threading.CancellationToken arg57 = default;
        _ = value.InstallPackageAsync(arg51, arg52, arg53, arg54, arg55, arg56, arg57);
        NuGet.ProjectManagement.NuGetProject arg58 = default;
        string arg59 = default;
        NuGet.PackageManagement.ResolutionContext arg60 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg61 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg62 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg63 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg64 = default;
        System.Threading.CancellationToken arg65 = default;
        _ = value.InstallPackageAsync(arg58, arg59, arg60, arg61, arg62, arg63, arg64, arg65);
        NuGet.ProjectManagement.NuGetProject arg66 = default;
        string arg67 = default;
        NuGet.PackageManagement.ResolutionContext arg68 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg69 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg70 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg71 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg72 = default;
        System.Threading.CancellationToken arg73 = default;
        _ = value.InstallPackageAsync(arg66, arg67, arg68, arg69, arg70, arg71, arg72, arg73);
        NuGet.ProjectManagement.NuGetProject arg74 = default;
        string arg75 = default;
        NuGet.PackageManagement.ResolutionContext arg76 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg77 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg78 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg79 = default;
        System.Threading.CancellationToken arg80 = default;
        _ = value.InstallPackageAsync(arg74, arg75, arg76, arg77, arg78, arg79, arg80);
        NuGet.ProjectManagement.NuGetProject arg81 = default;
        string arg82 = default;
        NuGet.PackageManagement.ResolutionContext arg83 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg84 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg85 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg86 = default;
        System.Threading.CancellationToken arg87 = default;
        _ = value.InstallPackageAsync(arg81, arg82, arg83, arg84, arg85, arg86, arg87);
        _ = value.InstallationCompatibility;
        value.InstallationCompatibility = default;
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg88 = default;
        NuGet.Configuration.ISettings arg89 = default;
        NuGet.PackageManagement.ISolutionManager arg90 = default;
        NuGet.PackageManagement.IDeleteOnRestartManager arg91 = default;
        _ = new global::NuGet.PackageManagement.NuGetPackageManager(arg88, arg89, arg90, arg91);
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg92 = default;
        NuGet.Configuration.ISettings arg93 = default;
        NuGet.PackageManagement.ISolutionManager arg94 = default;
        NuGet.PackageManagement.IDeleteOnRestartManager arg95 = default;
        NuGet.Commands.IRestoreProgressReporter arg96 = default;
        _ = new global::NuGet.PackageManagement.NuGetPackageManager(arg92, arg93, arg94, arg95, arg96);
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg97 = default;
        NuGet.Configuration.ISettings arg98 = default;
        NuGet.PackageManagement.ISolutionManager arg99 = default;
        NuGet.PackageManagement.IDeleteOnRestartManager arg100 = default;
        NuGet.Commands.IRestoreProgressReporter arg101 = default;
        bool arg102 = default;
        _ = new global::NuGet.PackageManagement.NuGetPackageManager(arg97, arg98, arg99, arg100, arg101, arg102);
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg103 = default;
        NuGet.Configuration.ISettings arg104 = default;
        NuGet.PackageManagement.ISolutionManager arg105 = default;
        NuGet.PackageManagement.IDeleteOnRestartManager arg106 = default;
        bool arg107 = default;
        _ = new global::NuGet.PackageManagement.NuGetPackageManager(arg103, arg104, arg105, arg106, arg107);
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg108 = default;
        NuGet.Configuration.ISettings arg109 = default;
        string arg110 = default;
        _ = new global::NuGet.PackageManagement.NuGetPackageManager(arg108, arg109, arg110);
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg111 = default;
        NuGet.Configuration.ISettings arg112 = default;
        string arg113 = default;
        bool arg114 = default;
        _ = new global::NuGet.PackageManagement.NuGetPackageManager(arg111, arg112, arg113, arg114);
        NuGet.Packaging.Core.PackageIdentity arg115 = default;
        _ = value.PackageExistsInPackagesFolder(arg115);
        NuGet.Packaging.Core.PackageIdentity arg116 = default;
        NuGet.Packaging.PackageSaveMode arg117 = default;
        _ = value.PackageExistsInPackagesFolder(arg116, arg117);
        _ = value.PackagesFolderNuGetProject;
        value.PackagesFolderNuGetProject = default;
        _ = value.PackagesFolderSourceRepository;
        value.PackagesFolderSourceRepository = default;
        NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject arg118 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg119 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg120 = default;
        System.Threading.CancellationToken arg121 = default;
        _ = value.PreviewBuildIntegratedProjectActionsAsync(arg118, arg119, arg120, arg121);
        NuGet.ProjectManagement.NuGetProject arg122 = default;
        NuGet.Packaging.Core.PackageIdentity arg123 = default;
        NuGet.PackageManagement.ResolutionContext arg124 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg125 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg126 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg127 = default;
        System.Threading.CancellationToken arg128 = default;
        _ = value.PreviewInstallPackageAsync(arg122, arg123, arg124, arg125, arg126, arg127, arg128);
        NuGet.ProjectManagement.NuGetProject arg129 = default;
        NuGet.Packaging.Core.PackageIdentity arg130 = default;
        NuGet.PackageManagement.ResolutionContext arg131 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg132 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg133 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg134 = default;
        NuGet.Versioning.VersionRange arg135 = default;
        System.Threading.CancellationToken arg136 = default;
        _ = value.PreviewInstallPackageAsync(arg129, arg130, arg131, arg132, arg133, arg134, arg135, arg136);
        NuGet.ProjectManagement.NuGetProject arg137 = default;
        NuGet.Packaging.Core.PackageIdentity arg138 = default;
        NuGet.PackageManagement.ResolutionContext arg139 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg140 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg141 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg142 = default;
        System.Threading.CancellationToken arg143 = default;
        _ = value.PreviewInstallPackageAsync(arg137, arg138, arg139, arg140, arg141, arg142, arg143);
        NuGet.ProjectManagement.NuGetProject arg144 = default;
        string arg145 = default;
        NuGet.PackageManagement.ResolutionContext arg146 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg147 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg148 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg149 = default;
        System.Threading.CancellationToken arg150 = default;
        _ = value.PreviewInstallPackageAsync(arg144, arg145, arg146, arg147, arg148, arg149, arg150);
        NuGet.ProjectManagement.NuGetProject arg151 = default;
        string arg152 = default;
        NuGet.PackageManagement.ResolutionContext arg153 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg154 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg155 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg156 = default;
        System.Threading.CancellationToken arg157 = default;
        _ = value.PreviewInstallPackageAsync(arg151, arg152, arg153, arg154, arg155, arg156, arg157);
        System.Collections.Generic.IReadOnlyCollection<NuGet.ProjectManagement.NuGetProject> arg158 = default;
        NuGet.Packaging.Core.PackageIdentity arg159 = default;
        NuGet.PackageManagement.ResolutionContext arg160 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg161 = default;
        System.Collections.Generic.IReadOnlyCollection<NuGet.Protocol.Core.Types.SourceRepository> arg162 = default;
        NuGet.Versioning.VersionRange arg163 = default;
        System.Threading.CancellationToken arg164 = default;
        _ = value.PreviewProjectsInstallPackageAsync(arg158, arg159, arg160, arg161, arg162, arg163, arg164);
        System.Collections.Generic.IReadOnlyCollection<NuGet.ProjectManagement.NuGetProject> arg165 = default;
        NuGet.Packaging.Core.PackageIdentity arg166 = default;
        NuGet.PackageManagement.ResolutionContext arg167 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg168 = default;
        System.Collections.Generic.IReadOnlyCollection<NuGet.Protocol.Core.Types.SourceRepository> arg169 = default;
        NuGet.Versioning.VersionRange arg170 = default;
        string arg171 = default;
        string arg172 = default;
        System.Threading.CancellationToken arg173 = default;
        _ = value.PreviewProjectsInstallPackageAsync(arg165, arg166, arg167, arg168, arg169, arg170, arg171, arg172, arg173);
        System.Collections.Generic.IReadOnlyCollection<NuGet.ProjectManagement.NuGetProject> arg174 = default;
        NuGet.Packaging.Core.PackageIdentity arg175 = default;
        NuGet.PackageManagement.ResolutionContext arg176 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg177 = default;
        System.Collections.Generic.IReadOnlyCollection<NuGet.Protocol.Core.Types.SourceRepository> arg178 = default;
        System.Threading.CancellationToken arg179 = default;
        _ = value.PreviewProjectsInstallPackageAsync(arg174, arg175, arg176, arg177, arg178, arg179);
        System.Collections.Generic.IReadOnlyCollection<NuGet.ProjectManagement.NuGetProject> arg180 = default;
        string arg181 = default;
        NuGet.PackageManagement.UninstallationContext arg182 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg183 = default;
        System.Threading.CancellationToken arg184 = default;
        _ = value.PreviewProjectsUninstallPackageAsync(arg180, arg181, arg182, arg183, arg184);
        NuGet.ProjectManagement.NuGetProject arg185 = default;
        NuGet.Packaging.Core.PackageIdentity arg186 = default;
        NuGet.PackageManagement.UninstallationContext arg187 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg188 = default;
        System.Threading.CancellationToken arg189 = default;
        _ = value.PreviewUninstallPackageAsync(arg185, arg186, arg187, arg188, arg189);
        NuGet.ProjectManagement.NuGetProject arg190 = default;
        string arg191 = default;
        NuGet.PackageManagement.UninstallationContext arg192 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg193 = default;
        System.Threading.CancellationToken arg194 = default;
        _ = value.PreviewUninstallPackageAsync(arg190, arg191, arg192, arg193, arg194);
        NuGet.Packaging.Core.PackageIdentity arg195 = default;
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.NuGetProject> arg196 = default;
        NuGet.PackageManagement.ResolutionContext arg197 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg198 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg199 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg200 = default;
        System.Threading.CancellationToken arg201 = default;
        _ = value.PreviewUpdatePackagesAsync(arg195, arg196, arg197, arg198, arg199, arg200, arg201);
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.NuGetProject> arg202 = default;
        NuGet.PackageManagement.ResolutionContext arg203 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg204 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg205 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg206 = default;
        System.Threading.CancellationToken arg207 = default;
        _ = value.PreviewUpdatePackagesAsync(arg202, arg203, arg204, arg205, arg206, arg207);
        System.Collections.Generic.List<NuGet.Packaging.Core.PackageIdentity> arg208 = default;
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.NuGetProject> arg209 = default;
        NuGet.PackageManagement.ResolutionContext arg210 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg211 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg212 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg213 = default;
        System.Threading.CancellationToken arg214 = default;
        _ = value.PreviewUpdatePackagesAsync(arg208, arg209, arg210, arg211, arg212, arg213, arg214);
        string arg215 = default;
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.NuGetProject> arg216 = default;
        NuGet.PackageManagement.ResolutionContext arg217 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg218 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg219 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg220 = default;
        System.Threading.CancellationToken arg221 = default;
        _ = value.PreviewUpdatePackagesAsync(arg215, arg216, arg217, arg218, arg219, arg220, arg221);
        NuGet.Packaging.Core.PackageIdentity arg222 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg223 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg224 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg225 = default;
        System.Threading.CancellationToken arg226 = default;
        _ = value.RestorePackageAsync(arg222, arg223, arg224, arg225, arg226);
        NuGet.ProjectManagement.NuGetProject arg227 = default;
        string arg228 = default;
        NuGet.PackageManagement.UninstallationContext arg229 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg230 = default;
        System.Threading.CancellationToken arg231 = default;
        _ = value.UninstallPackageAsync(arg227, arg228, arg229, arg230, arg231);
        NuGet.ProjectManagement.INuGetProjectContext arg232 = default;
        global::NuGet.PackageManagement.NuGetPackageManager.ClearDirectInstall(arg232);
        NuGet.Packaging.PackageReference arg233 = default;
        NuGet.Frameworks.NuGetFramework arg234 = default;
        NuGet.PackageManagement.ResolutionContext arg235 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg236 = default;
        NuGet.Common.ILogger arg237 = default;
        System.Threading.CancellationToken arg238 = default;
        _ = global::NuGet.PackageManagement.NuGetPackageManager.GetLatestVersionAsync(arg233, arg234, arg235, arg236, arg237, arg238);
        string arg239 = default;
        NuGet.Frameworks.NuGetFramework arg240 = default;
        NuGet.PackageManagement.ResolutionContext arg241 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg242 = default;
        NuGet.Common.ILogger arg243 = default;
        System.Threading.CancellationToken arg244 = default;
        _ = global::NuGet.PackageManagement.NuGetPackageManager.GetLatestVersionAsync(arg239, arg240, arg241, arg242, arg243, arg244);
        string arg245 = default;
        NuGet.Frameworks.NuGetFramework arg246 = default;
        NuGet.PackageManagement.ResolutionContext arg247 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg248 = default;
        NuGet.Common.ILogger arg249 = default;
        System.Threading.CancellationToken arg250 = default;
        _ = global::NuGet.PackageManagement.NuGetPackageManager.GetLatestVersionAsync(arg245, arg246, arg247, arg248, arg249, arg250);
        string arg251 = default;
        NuGet.ProjectManagement.NuGetProject arg252 = default;
        NuGet.PackageManagement.ResolutionContext arg253 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg254 = default;
        NuGet.Common.ILogger arg255 = default;
        System.Threading.CancellationToken arg256 = default;
        _ = global::NuGet.PackageManagement.NuGetPackageManager.GetLatestVersionAsync(arg251, arg252, arg253, arg254, arg255, arg256);
        string arg257 = default;
        NuGet.ProjectManagement.NuGetProject arg258 = default;
        NuGet.PackageManagement.ResolutionContext arg259 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg260 = default;
        NuGet.Common.ILogger arg261 = default;
        System.Threading.CancellationToken arg262 = default;
        _ = global::NuGet.PackageManagement.NuGetPackageManager.GetLatestVersionAsync(arg257, arg258, arg259, arg260, arg261, arg262);
        NuGet.ProjectManagement.NuGetProject arg263 = default;
        NuGet.Packaging.Core.PackageIdentity arg264 = default;
        NuGet.PackageManagement.ISolutionManager arg265 = default;
        System.Threading.CancellationToken arg266 = default;
        bool arg267 = default;
        _ = global::NuGet.PackageManagement.NuGetPackageManager.PackageExistsInAnotherNuGetProject(arg263, arg264, arg265, arg266, arg267);
        NuGet.Packaging.Core.PackageIdentity arg268 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg269 = default;
        global::NuGet.PackageManagement.NuGetPackageManager.SetDirectInstall(arg268, arg269);
    }

    private static void Exercise_NuGet_PackageManagement_NuGetProjectAction()
    {
        _ = typeof(global::NuGet.PackageManagement.NuGetProjectAction);
        global::NuGet.PackageManagement.NuGetProjectAction value = default;
        NuGet.Packaging.Core.PackageIdentity arg1 = default;
        NuGet.PackageManagement.NuGetProjectActionType arg2 = default;
        NuGet.ProjectManagement.NuGetProject arg3 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg4 = default;
        _ = new DummyNuGetProjectAction(arg1, arg2, arg3, arg4);
        NuGet.Packaging.Core.PackageIdentity arg5 = default;
        NuGet.PackageManagement.NuGetProjectActionType arg6 = default;
        NuGet.ProjectManagement.NuGetProject arg7 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg8 = default;
        NuGet.Versioning.VersionRange arg9 = default;
        _ = new DummyNuGetProjectAction(arg5, arg6, arg7, arg8, arg9);
        _ = value.NuGetProjectActionType;
        _ = value.PackageIdentity;
        _ = value.Project;
        _ = value.SourceRepository;
        _ = value.VersionRange;
        NuGet.Packaging.Core.PackageIdentity arg10 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg11 = default;
        NuGet.ProjectManagement.NuGetProject arg12 = default;
        _ = global::NuGet.PackageManagement.NuGetProjectAction.CreateInstallProjectAction(arg10, arg11, arg12);
        NuGet.Packaging.Core.PackageIdentity arg13 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg14 = default;
        NuGet.ProjectManagement.NuGetProject arg15 = default;
        NuGet.Versioning.VersionRange arg16 = default;
        _ = global::NuGet.PackageManagement.NuGetProjectAction.CreateInstallProjectAction(arg13, arg14, arg15, arg16);
        NuGet.Packaging.Core.PackageIdentity arg17 = default;
        NuGet.ProjectManagement.NuGetProject arg18 = default;
        _ = global::NuGet.PackageManagement.NuGetProjectAction.CreateUninstallProjectAction(arg17, arg18);
    }

    private static void Exercise_NuGet_PackageManagement_NuGetProjectActionType()
    {
        _ = typeof(global::NuGet.PackageManagement.NuGetProjectActionType);
        _ = global::NuGet.PackageManagement.NuGetProjectActionType.Install;
        _ = global::NuGet.PackageManagement.NuGetProjectActionType.Uninstall;
        _ = global::NuGet.PackageManagement.NuGetProjectActionType.Update;
    }

    private static void Exercise_NuGet_PackageManagement_NuGetProjectEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.NuGetProjectEventArgs);
        global::NuGet.PackageManagement.NuGetProjectEventArgs value = default;
        _ = value.NuGetProject;
        NuGet.ProjectManagement.NuGetProject arg1 = default;
        _ = new global::NuGet.PackageManagement.NuGetProjectEventArgs(arg1);
    }

    private static void Exercise_NuGet_PackageManagement_PackageAlreadyInstalledException()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageAlreadyInstalledException);
        global::NuGet.PackageManagement.PackageAlreadyInstalledException value = default;
        string arg1 = default;
        _ = new global::NuGet.PackageManagement.PackageAlreadyInstalledException(arg1);
    }

    private static void Exercise_NuGet_PackageManagement_PackageDownloader()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageDownloader);
        NuGet.Protocol.Core.Types.SourceRepository arg1 = default;
        NuGet.Packaging.Core.PackageIdentity arg2 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg3 = default;
        string arg4 = default;
        NuGet.Common.ILogger arg5 = default;
        System.Threading.CancellationToken arg6 = default;
        _ = global::NuGet.PackageManagement.PackageDownloader.GetDownloadResourceResultAsync(arg1, arg2, arg3, arg4, arg5, arg6);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg7 = default;
        NuGet.Packaging.Core.PackageIdentity arg8 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg9 = default;
        string arg10 = default;
        NuGet.Common.ILogger arg11 = default;
        System.Threading.CancellationToken arg12 = default;
        _ = global::NuGet.PackageManagement.PackageDownloader.GetDownloadResourceResultAsync(arg7, arg8, arg9, arg10, arg11, arg12);
    }

    private static void Exercise_NuGet_PackageManagement_PackageGraphAnalysisUtilities()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageGraphAnalysisUtilities);
        NuGet.Packaging.Core.PackageDependencyInfo arg1 = default;
        System.Collections.Generic.IList<NuGet.Packaging.Core.PackageDependencyInfo> arg2 = default;
        _ = global::NuGet.PackageManagement.PackageGraphAnalysisUtilities.GetDependantPackages(arg1, arg2);
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg3 = default;
        NuGet.Frameworks.NuGetFramework arg4 = default;
        NuGet.Protocol.Core.Types.DependencyInfoResource arg5 = default;
        NuGet.Protocol.Core.Types.SourceCacheContext arg6 = default;
        bool arg7 = default;
        NuGet.Common.ILogger arg8 = default;
        System.Threading.CancellationToken arg9 = default;
        _ = global::NuGet.PackageManagement.PackageGraphAnalysisUtilities.GetDependencyInfoForPackageIdentitiesAsync(arg3, arg4, arg5, arg6, arg7, arg8, arg9);
        System.Collections.Generic.IList<NuGet.Packaging.Core.PackageDependencyInfo> arg10 = default;
        _ = global::NuGet.PackageManagement.PackageGraphAnalysisUtilities.GetPackagesWithDependants(arg10);
    }

    private static void Exercise_NuGet_PackageManagement_PackageManagementConstants()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageManagementConstants);
        _ = global::NuGet.PackageManagement.PackageManagementConstants.DefaultMaxDegreeOfParallelism;
        _ = global::NuGet.PackageManagement.PackageManagementConstants.DefaultRequestTimeout;
    }

    private static void Exercise_NuGet_PackageManagement_PackageManagementContext()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageManagementContext);
        global::NuGet.PackageManagement.PackageManagementContext value = default;
        _ = value.CommonOperations;
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg1 = default;
        NuGet.PackageManagement.ISolutionManager arg2 = default;
        NuGet.Configuration.ISettings arg3 = default;
        NuGet.ProjectManagement.ISourceControlManagerProvider arg4 = default;
        NuGet.PackageManagement.ICommonOperations arg5 = default;
        _ = new global::NuGet.PackageManagement.PackageManagementContext(arg1, arg2, arg3, arg4, arg5);
        _ = value.Settings;
        _ = value.SourceControlManagerProvider;
        _ = value.SourceRepositoryProvider;
        _ = value.VsSolutionManager;
    }

    private static void Exercise_NuGet_PackageManagement_PackagePreFetcher()
    {
        _ = typeof(global::NuGet.PackageManagement.PackagePreFetcher);
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.NuGetProjectAction> arg1 = default;
        NuGet.ProjectManagement.FolderNuGetProject arg2 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg3 = default;
        string arg4 = default;
        NuGet.Common.ILogger arg5 = default;
        System.Threading.CancellationToken arg6 = default;
        _ = global::NuGet.PackageManagement.PackagePreFetcher.GetPackagesAsync(arg1, arg2, arg3, arg4, arg5, arg6);
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.PackagePreFetcherResult> arg7 = default;
        string arg8 = default;
        NuGet.Common.ILogger arg9 = default;
        global::NuGet.PackageManagement.PackagePreFetcher.LogFetchMessages(arg7, arg8, arg9);
    }

    private static void Exercise_NuGet_PackageManagement_PackagePreFetcherResult()
    {
        _ = typeof(global::NuGet.PackageManagement.PackagePreFetcherResult);
        global::NuGet.PackageManagement.PackagePreFetcherResult value = default;
        value.Dispose();
        System.Guid arg1 = default;
        value.EmitTelemetryEvent(arg1);
        _ = value.EnsureResultAsync();
        _ = value.GetResultAsync();
        _ = value.InPackagesFolder;
        _ = value.IsComplete;
        _ = value.Package;
        System.Threading.Tasks.Task<NuGet.Protocol.Core.Types.DownloadResourceResult> arg2 = default;
        NuGet.Packaging.Core.PackageIdentity arg3 = default;
        NuGet.Configuration.PackageSource arg4 = default;
        _ = new global::NuGet.PackageManagement.PackagePreFetcherResult(arg2, arg3, arg4);
        string arg5 = default;
        NuGet.Packaging.Core.PackageIdentity arg6 = default;
        _ = new global::NuGet.PackageManagement.PackagePreFetcherResult(arg5, arg6);
        _ = value.Source;
        _ = global::NuGet.PackageManagement.PackagePreFetcherResult.PackagePreFetcherInformation;
        bool arg7 = default;
        new DummyPackagePreFetcherResult().InvokeDispose(arg7);
    }

    private static void Exercise_NuGet_PackageManagement_PackageProjectEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageProjectEventArgs);
        global::NuGet.PackageManagement.PackageProjectEventArgs value = default;
        _ = value.Id;
        _ = value.Name;
        string arg1 = default;
        string arg2 = default;
        _ = new global::NuGet.PackageManagement.PackageProjectEventArgs(arg1, arg2);
        string arg3 = default;
        string arg4 = default;
        string arg5 = default;
        _ = new global::NuGet.PackageManagement.PackageProjectEventArgs(arg3, arg4, arg5);
        _ = value.ProjectPath;
    }

    private static void Exercise_NuGet_PackageManagement_PackageProjectEvents()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageProjectEvents);
        global::NuGet.PackageManagement.PackageProjectEvents value = default;
        value.BatchEnd += default;
        value.BatchEnd -= default;
        value.BatchStart += default;
        value.BatchStart -= default;
        _ = new global::NuGet.PackageManagement.PackageProjectEvents();
    }

    private static void Exercise_NuGet_PackageManagement_PackageProjectEventsProvider()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageProjectEventsProvider);
        global::NuGet.PackageManagement.PackageProjectEventsProvider value = default;
        _ = value.GetPackageProjectEvents();
        _ = new global::NuGet.PackageManagement.PackageProjectEventsProvider();
    }

    private static void Exercise_NuGet_PackageManagement_PackageReferenceComparer()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageReferenceComparer);
        global::NuGet.PackageManagement.PackageReferenceComparer value = default;
        NuGet.Packaging.PackageReference arg1 = default;
        NuGet.Packaging.PackageReference arg2 = default;
        _ = value.Equals(arg1, arg2);
        NuGet.Packaging.PackageReference arg3 = default;
        _ = value.GetHashCode(arg3);
        _ = global::NuGet.PackageManagement.PackageReferenceComparer.Instance;
    }

    private static void Exercise_NuGet_PackageManagement_PackageReferenceRollbackException()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageReferenceRollbackException);
        global::NuGet.PackageManagement.PackageReferenceRollbackException value = default;
        _ = value.LogMessages;
        string arg1 = default;
        System.Collections.Generic.IEnumerable<NuGet.Common.ILogMessage> arg2 = default;
        _ = new global::NuGet.PackageManagement.PackageReferenceRollbackException(arg1, arg2);
    }

    private static void Exercise_NuGet_PackageManagement_PackageRestoreConsent()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageRestoreConsent);
        global::NuGet.PackageManagement.PackageRestoreConsent value = default;
        _ = value.IsAutomatic;
        value.IsAutomatic = default;
        _ = value.IsGranted;
        _ = value.IsGrantedInSettings;
        value.IsGrantedInSettings = default;
        NuGet.Configuration.ISettings arg1 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreConsent(arg1);
        NuGet.Configuration.ISettings arg2 = default;
        NuGet.Common.IEnvironmentVariableReader arg3 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreConsent(arg2, arg3);
        NuGet.Configuration.ISettings arg4 = default;
        NuGet.Common.IEnvironmentVariableReader arg5 = default;
        NuGet.Configuration.ConfigurationDefaults arg6 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreConsent(arg4, arg5, arg6);
    }

    private static void Exercise_NuGet_PackageManagement_PackageRestoreContext()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageRestoreContext);
        global::NuGet.PackageManagement.PackageRestoreContext value = default;
        _ = value.AuditSources;
        _ = value.EnableNuGetAudit;
        _ = value.Logger;
        _ = value.MaxNumberOfParallelTasks;
        _ = value.PackageManager;
        NuGet.PackageManagement.NuGetPackageManager arg1 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.PackageRestoreData> arg2 = default;
        System.Threading.CancellationToken arg3 = default;
        System.EventHandler<NuGet.PackageManagement.PackageRestoredEventArgs> arg4 = default;
        System.EventHandler<NuGet.PackageManagement.PackageRestoreFailedEventArgs> arg5 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg6 = default;
        System.Collections.Generic.IReadOnlyList<NuGet.Protocol.Core.Types.SourceRepository> arg7 = default;
        int arg8 = default;
        bool arg9 = default;
        System.Collections.Generic.Dictionary<string, NuGet.ProjectModel.RestoreAuditProperties> arg10 = default;
        NuGet.Common.ILogger arg11 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreContext(arg1, arg2, arg3, arg4, arg5, arg6, arg7, arg8, arg9, arg10, arg11);
        NuGet.PackageManagement.NuGetPackageManager arg12 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.PackageRestoreData> arg13 = default;
        System.Threading.CancellationToken arg14 = default;
        System.EventHandler<NuGet.PackageManagement.PackageRestoredEventArgs> arg15 = default;
        System.EventHandler<NuGet.PackageManagement.PackageRestoreFailedEventArgs> arg16 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg17 = default;
        int arg18 = default;
        NuGet.Common.ILogger arg19 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreContext(arg12, arg13, arg14, arg15, arg16, arg17, arg18, arg19);
        NuGet.PackageManagement.NuGetPackageManager arg20 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.PackageRestoreData> arg21 = default;
        System.Threading.CancellationToken arg22 = default;
        System.EventHandler<NuGet.PackageManagement.PackageRestoredEventArgs> arg23 = default;
        System.EventHandler<NuGet.PackageManagement.PackageRestoreFailedEventArgs> arg24 = default;
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourceRepository> arg25 = default;
        int arg26 = default;
        bool arg27 = default;
        System.Collections.Generic.Dictionary<string, NuGet.ProjectModel.RestoreAuditProperties> arg28 = default;
        NuGet.Common.ILogger arg29 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreContext(arg20, arg21, arg22, arg23, arg24, arg25, arg26, arg27, arg28, arg29);
        _ = value.PackageRestoreFailedEvent;
        _ = value.PackageRestoredEvent;
        _ = value.Packages;
        _ = value.RestoreAuditProperties;
        _ = value.SourceRepositories;
        _ = value.Token;
    }

    private static void Exercise_NuGet_PackageManagement_PackageRestoreData()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageRestoreData);
        global::NuGet.PackageManagement.PackageRestoreData value = default;
        _ = value.IsMissing;
        _ = value.PackageReference;
        NuGet.Packaging.PackageReference arg1 = default;
        System.Collections.Generic.IEnumerable<string> arg2 = default;
        bool arg3 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreData(arg1, arg2, arg3);
        _ = value.ProjectNames;
    }

    private static void Exercise_NuGet_PackageManagement_PackageRestoredEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageRestoredEventArgs);
        global::NuGet.PackageManagement.PackageRestoredEventArgs value = default;
        _ = value.Package;
        NuGet.Packaging.Core.PackageIdentity arg1 = default;
        bool arg2 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoredEventArgs(arg1, arg2);
        _ = value.Restored;
    }

    private static void Exercise_NuGet_PackageManagement_PackageRestoreFailedEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageRestoreFailedEventArgs);
        global::NuGet.PackageManagement.PackageRestoreFailedEventArgs value = default;
        _ = value.Exception;
        NuGet.Packaging.PackageReference arg1 = default;
        System.Exception arg2 = default;
        System.Collections.Generic.IEnumerable<string> arg3 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreFailedEventArgs(arg1, arg2, arg3);
        _ = value.ProjectNames;
        _ = value.RestoreFailedPackageReference;
    }

    private static void Exercise_NuGet_PackageManagement_PackageRestoreManager()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageRestoreManager);
        global::NuGet.PackageManagement.PackageRestoreManager value = default;
        value.AssetsFileMissingStatusChanged += default;
        value.AssetsFileMissingStatusChanged -= default;
        new DummyPackageRestoreManager().InvokeClearMissingEventForSolution();
        string arg1 = default;
        System.Threading.CancellationToken arg2 = default;
        _ = value.GetPackagesInSolutionAsync(arg1, arg2);
        string arg3 = default;
        System.Collections.Generic.Dictionary<NuGet.Packaging.PackageReference, System.Collections.Generic.List<string>> arg4 = default;
        _ = value.GetPackagesRestoreData(arg3, arg4);
        value.PackageRestoreFailedEvent += default;
        value.PackageRestoreFailedEvent -= default;
        NuGet.Protocol.Core.Types.ISourceRepositoryProvider arg5 = default;
        NuGet.Configuration.ISettings arg6 = default;
        NuGet.PackageManagement.ISolutionManager arg7 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreManager(arg5, arg6, arg7);
        value.PackageRestoredEvent += default;
        value.PackageRestoredEvent -= default;
        value.PackagesMissingStatusChanged += default;
        value.PackagesMissingStatusChanged -= default;
        NuGet.PackageManagement.PackageRestoreContext arg8 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg9 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg10 = default;
        _ = global::NuGet.PackageManagement.PackageRestoreManager.RestoreMissingPackagesAsync(arg8, arg9, arg10);
        bool arg11 = default;
        value.RaiseAssetsFileMissingEventForProjectAsync(arg11);
        string arg12 = default;
        System.Threading.CancellationToken arg13 = default;
        _ = value.RaisePackagesMissingEventForSolutionAsync(arg12, arg13);
        string arg14 = default;
        System.Collections.Generic.IEnumerable<NuGet.PackageManagement.PackageRestoreData> arg15 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg16 = default;
        NuGet.Protocol.Core.Types.PackageDownloadContext arg17 = default;
        NuGet.Common.ILogger arg18 = default;
        System.Threading.CancellationToken arg19 = default;
        _ = value.RestoreMissingPackagesAsync(arg14, arg15, arg16, arg17, arg18, arg19);
        string arg20 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg21 = default;
        NuGet.Common.ILogger arg22 = default;
        System.Threading.CancellationToken arg23 = default;
        _ = value.RestoreMissingPackagesInSolutionAsync(arg20, arg21, arg22, arg23);
    }

    private static void Exercise_NuGet_PackageManagement_PackageRestoreResult()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageRestoreResult);
        global::NuGet.PackageManagement.PackageRestoreResult value = default;
        _ = value.AuditCheckResult;
        bool arg1 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg2 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreResult(arg1, arg2);
        bool arg3 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg4 = default;
        NuGet.PackageManagement.AuditCheckResult? arg5 = default;
        _ = new global::NuGet.PackageManagement.PackageRestoreResult(arg3, arg4, arg5);
        _ = value.Restored;
        _ = value.RestoredPackages;
    }

    private static void Exercise_NuGet_PackageManagement_PackagesFolderPathUtility()
    {
        _ = typeof(global::NuGet.PackageManagement.PackagesFolderPathUtility);
        NuGet.PackageManagement.ISolutionManager arg1 = default;
        NuGet.Configuration.ISettings arg2 = default;
        _ = global::NuGet.PackageManagement.PackagesFolderPathUtility.GetPackagesFolderPath(arg1, arg2);
        string arg3 = default;
        NuGet.Configuration.ISettings arg4 = default;
        _ = global::NuGet.PackageManagement.PackagesFolderPathUtility.GetPackagesFolderPath(arg3, arg4);
    }

    private static void Exercise_NuGet_PackageManagement_PackagesMarkedForDeletionEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.PackagesMarkedForDeletionEventArgs);
        global::NuGet.PackageManagement.PackagesMarkedForDeletionEventArgs value = default;
        _ = value.DirectoriesMarkedForDeletion;
        System.Collections.Generic.IReadOnlyList<string> arg1 = default;
        _ = new global::NuGet.PackageManagement.PackagesMarkedForDeletionEventArgs(arg1);
    }

    private static void Exercise_NuGet_PackageManagement_PackagesMissingStatusEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.PackagesMissingStatusEventArgs);
        global::NuGet.PackageManagement.PackagesMissingStatusEventArgs value = default;
        _ = value.PackagesMissing;
        bool arg1 = default;
        _ = new global::NuGet.PackageManagement.PackagesMissingStatusEventArgs(arg1);
    }

    private static void Exercise_NuGet_PackageManagement_PackageWithDependants()
    {
        _ = typeof(global::NuGet.PackageManagement.PackageWithDependants);
        global::NuGet.PackageManagement.PackageWithDependants value = default;
        _ = value.DependantPackages;
        _ = value.Identity;
        _ = value.IsTopLevelPackage;
        NuGet.Packaging.Core.PackageIdentity arg1 = default;
        System.Collections.Generic.IReadOnlyList<NuGet.Packaging.Core.PackageIdentity> arg2 = default;
        _ = new global::NuGet.PackageManagement.PackageWithDependants(arg1, arg2);
    }

    private static void Exercise_NuGet_PackageManagement_ProductUpdateAvailableEventArgs()
    {
        _ = typeof(global::NuGet.PackageManagement.ProductUpdateAvailableEventArgs);
        global::NuGet.PackageManagement.ProductUpdateAvailableEventArgs value = default;
        _ = value.CurrentVersion;
        _ = value.NewVersion;
        System.Version arg1 = default;
        System.Version arg2 = default;
        _ = new global::NuGet.PackageManagement.ProductUpdateAvailableEventArgs(arg1, arg2);
    }

    private static void Exercise_NuGet_PackageManagement_ProjectContextLogger()
    {
        _ = typeof(global::NuGet.PackageManagement.ProjectContextLogger);
        global::NuGet.PackageManagement.ProjectContextLogger value = default;
        NuGet.ProjectManagement.INuGetProjectContext arg1 = default;
        _ = new global::NuGet.PackageManagement.ProjectContextLogger(arg1);
        NuGet.Common.ILogMessage arg2 = default;
        value.Log(arg2);
        NuGet.Common.ILogMessage arg3 = default;
        _ = value.LogAsync(arg3);
    }

    private static void Exercise_NuGet_PackageManagement_PrunePackageTree()
    {
        _ = typeof(global::NuGet.PackageManagement.PrunePackageTree);
        NuGet.PackageManagement.VersionConstraints arg1 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.IsExactVersion(arg1);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg2 = default;
        string arg3 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PruneAllButHighest(arg2, arg3);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg4 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg5 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PruneByPrimaryTargets(arg4, arg5);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg6 = default;
        NuGet.Versioning.NuGetVersion arg7 = default;
        NuGet.PackageManagement.VersionConstraints arg8 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PruneByUpdateConstraints(arg6, arg7, arg8);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg9 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.PackageReference> arg10 = default;
        NuGet.PackageManagement.VersionConstraints arg11 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PruneByUpdateConstraints(arg9, arg10, arg11);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg12 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.PackageReference> arg13 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PruneDisallowedVersions(arg12, arg13);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg14 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.PackageReference> arg15 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PruneDowngrades(arg14, arg15);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg16 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg17 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg18 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PrunePreleaseForStableTargets(arg16, arg17, arg18);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg19 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg20 = default;
        bool arg21 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.PrunePrereleaseExceptAllowed(arg19, arg20, arg21);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg22 = default;
        string arg23 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.RemoveAllPrereleaseVersionsForId(arg22, arg23);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg24 = default;
        NuGet.Packaging.Core.PackageIdentity arg25 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.RemoveAllVersionsForIdExcept(arg24, arg25);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg26 = default;
        NuGet.Packaging.Core.PackageIdentity arg27 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.RemoveAllVersionsLessThan(arg26, arg27);
        System.Collections.Generic.IEnumerable<NuGet.Protocol.Core.Types.SourcePackageDependencyInfo> arg28 = default;
        NuGet.Packaging.PackageReference arg29 = default;
        _ = global::NuGet.PackageManagement.PrunePackageTree.RemoveDisallowedVersions(arg28, arg29);
    }

    private static void Exercise_NuGet_PackageManagement_ResolutionContext()
    {
        _ = typeof(global::NuGet.PackageManagement.ResolutionContext);
        global::NuGet.PackageManagement.ResolutionContext value = default;
        _ = value.DependencyBehavior;
        _ = value.GatherCache;
        _ = value.IncludePrerelease;
        _ = value.IncludeUnlisted;
        _ = new global::NuGet.PackageManagement.ResolutionContext();
        NuGet.Resolver.DependencyBehavior arg1 = default;
        bool arg2 = default;
        bool arg3 = default;
        NuGet.PackageManagement.VersionConstraints arg4 = default;
        _ = new global::NuGet.PackageManagement.ResolutionContext(arg1, arg2, arg3, arg4);
        NuGet.Resolver.DependencyBehavior arg5 = default;
        bool arg6 = default;
        bool arg7 = default;
        NuGet.PackageManagement.VersionConstraints arg8 = default;
        NuGet.PackageManagement.GatherCache arg9 = default;
        NuGet.Protocol.Core.Types.SourceCacheContext arg10 = default;
        _ = new global::NuGet.PackageManagement.ResolutionContext(arg5, arg6, arg7, arg8, arg9, arg10);
        _ = value.SourceCacheContext;
        _ = value.VersionConstraints;
    }

    private static void Exercise_NuGet_PackageManagement_ResolvedAction()
    {
        _ = typeof(global::NuGet.PackageManagement.ResolvedAction);
        global::NuGet.PackageManagement.ResolvedAction value = default;
        _ = value.Action;
        _ = value.Project;
        NuGet.ProjectManagement.NuGetProject arg1 = default;
        NuGet.PackageManagement.NuGetProjectAction arg2 = default;
        _ = new global::NuGet.PackageManagement.ResolvedAction(arg1, arg2);
    }

    private static void Exercise_NuGet_PackageManagement_ResolvedPackage()
    {
        _ = typeof(global::NuGet.PackageManagement.ResolvedPackage);
        global::NuGet.PackageManagement.ResolvedPackage value = default;
        _ = value.Exists;
        _ = value.LatestVersion;
        NuGet.Versioning.NuGetVersion arg1 = default;
        bool arg2 = default;
        _ = new global::NuGet.PackageManagement.ResolvedPackage(arg1, arg2);
    }

    private static void Exercise_NuGet_PackageManagement_ResolverGather()
    {
        _ = typeof(global::NuGet.PackageManagement.ResolverGather);
        global::NuGet.PackageManagement.ResolverGather value = default;
        _ = value.MaxDegreeOfParallelism;
        value.MaxDegreeOfParallelism = default;
        _ = value.RequestTimeout;
        value.RequestTimeout = default;
        NuGet.PackageManagement.GatherContext arg1 = default;
        System.Threading.CancellationToken arg2 = default;
        _ = global::NuGet.PackageManagement.ResolverGather.GatherAsync(arg1, arg2);
    }

    private static void Exercise_NuGet_PackageManagement_SourceRepositoryComparer()
    {
        _ = typeof(global::NuGet.PackageManagement.SourceRepositoryComparer);
        global::NuGet.PackageManagement.SourceRepositoryComparer value = default;
        NuGet.Protocol.Core.Types.SourceRepository arg1 = default;
        NuGet.Protocol.Core.Types.SourceRepository arg2 = default;
        _ = value.Equals(arg1, arg2);
        NuGet.Protocol.Core.Types.SourceRepository arg3 = default;
        _ = value.GetHashCode(arg3);
        _ = global::NuGet.PackageManagement.SourceRepositoryComparer.Instance;
    }

    private static void Exercise_NuGet_PackageManagement_TelemetryConstants()
    {
        _ = typeof(global::NuGet.PackageManagement.TelemetryConstants);
        _ = global::NuGet.PackageManagement.TelemetryConstants.ExecuteActionStepName;
        _ = global::NuGet.PackageManagement.TelemetryConstants.GatherDependencyStepName;
        _ = global::NuGet.PackageManagement.TelemetryConstants.PreviewBuildIntegratedStepName;
        _ = global::NuGet.PackageManagement.TelemetryConstants.ResolveDependencyStepName;
        _ = global::NuGet.PackageManagement.TelemetryConstants.ResolvedActionsStepName;
    }

    private static void Exercise_NuGet_PackageManagement_UninstallationContext()
    {
        _ = typeof(global::NuGet.PackageManagement.UninstallationContext);
        global::NuGet.PackageManagement.UninstallationContext value = default;
        _ = value.ForceRemove;
        _ = value.RemoveDependencies;
        bool arg1 = default;
        bool arg2 = default;
        _ = new global::NuGet.PackageManagement.UninstallationContext(arg1, arg2);
    }

    private static void Exercise_NuGet_PackageManagement_UninstallResolver()
    {
        _ = typeof(global::NuGet.PackageManagement.UninstallResolver);
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageDependencyInfo> arg1 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg2 = default;
        System.Collections.Generic.IDictionary<NuGet.Packaging.Core.PackageIdentity, System.Collections.Generic.HashSet<NuGet.Packaging.Core.PackageIdentity>> arg3 = default;
        _ = global::NuGet.PackageManagement.UninstallResolver.GetPackageDependents(arg1, arg2, out arg3);
        NuGet.Packaging.Core.PackageIdentity arg4 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageDependencyInfo> arg5 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.Core.PackageIdentity> arg6 = default;
        NuGet.PackageManagement.UninstallationContext arg7 = default;
        _ = global::NuGet.PackageManagement.UninstallResolver.GetPackagesToBeUninstalled(arg4, arg5, arg6, arg7);
    }

    private static void Exercise_NuGet_PackageManagement_UriHelper()
    {
        _ = typeof(global::NuGet.PackageManagement.UriHelper);
        NuGet.Configuration.PackageSourceProvider arg1 = default;
        bool arg2 = default;
        _ = global::NuGet.PackageManagement.UriHelper.IsAnySourceAvailable(arg1, arg2);
        NuGet.Configuration.PackageSourceProvider arg3 = default;
        string arg4 = default;
        _ = global::NuGet.PackageManagement.UriHelper.IsAnySourceLocal(arg3, out arg4);
        NuGet.Configuration.PackageSourceProvider arg5 = default;
        _ = global::NuGet.PackageManagement.UriHelper.IsHttpSource(arg5);
        string arg6 = default;
        _ = global::NuGet.PackageManagement.UriHelper.IsHttpSource(arg6);
        string arg7 = default;
        NuGet.Configuration.PackageSourceProvider arg8 = default;
        _ = global::NuGet.PackageManagement.UriHelper.IsHttpSource(arg7, arg8);
        System.Uri arg9 = default;
        global::NuGet.PackageManagement.UriHelper.OpenExternalLink(arg9);
    }

    private static void Exercise_NuGet_PackageManagement_Utility_PackagesConfigLockFileUtility()
    {
        _ = typeof(global::NuGet.PackageManagement.Utility.PackagesConfigLockFileUtility);
        string arg1 = default;
        NuGet.Frameworks.NuGetFramework arg2 = default;
        string arg3 = default;
        System.Threading.CancellationToken arg4 = default;
        _ = global::NuGet.PackageManagement.Utility.PackagesConfigLockFileUtility.FromPackagesConfigFile(arg1, arg2, arg3, arg4);
        string arg5 = default;
        string arg6 = default;
        string arg7 = default;
        _ = global::NuGet.PackageManagement.Utility.PackagesConfigLockFileUtility.GetPackagesLockFilePath(arg5, arg6, arg7);
        string arg8 = default;
        string arg9 = default;
        string arg10 = default;
        string arg11 = default;
        string arg12 = default;
        NuGet.Frameworks.NuGetFramework arg13 = default;
        string arg14 = default;
        bool arg15 = default;
        System.Threading.CancellationToken arg16 = default;
        _ = global::NuGet.PackageManagement.Utility.PackagesConfigLockFileUtility.ValidatePackagesConfigLockFiles(arg8, arg9, arg10, arg11, arg12, arg13, arg14, arg15, arg16);
    }

    private static void Exercise_NuGet_PackageManagement_VersionConstraints()
    {
        _ = typeof(global::NuGet.PackageManagement.VersionConstraints);
        _ = global::NuGet.PackageManagement.VersionConstraints.ExactMajor;
        _ = global::NuGet.PackageManagement.VersionConstraints.ExactMinor;
        _ = global::NuGet.PackageManagement.VersionConstraints.ExactPatch;
        _ = global::NuGet.PackageManagement.VersionConstraints.ExactRelease;
        _ = global::NuGet.PackageManagement.VersionConstraints.None;
    }

    private static void Exercise_NuGet_ProjectManagement()
    {
        _ = typeof(global::NuGet.ProjectManagement.NuGetProject);
    }

    private static void Exercise_NuGet_ProjectManagement_BuildIntegratedInstallationContext()
    {
        _ = typeof(global::NuGet.ProjectManagement.BuildIntegratedInstallationContext);
        global::NuGet.ProjectManagement.BuildIntegratedInstallationContext value = new global::NuGet.ProjectManagement.BuildIntegratedInstallationContext()
        {
            AreAllPackagesConditional = default,
            SuccessfulFrameworks = default,
            UnsuccessfulFrameworks = default,
        };
        _ = value.AreAllPackagesConditional;
        _ = value.IncludeType;
        value.IncludeType = default;
        _ = value.SuccessfulFrameworks;
        _ = value.SuppressParent;
        value.SuppressParent = default;
        _ = value.UnsuccessfulFrameworks;
    }

    private static void Exercise_NuGet_ProjectManagement_BuildIntegratedPackageReference()
    {
        _ = typeof(global::NuGet.ProjectManagement.BuildIntegratedPackageReference);
        global::NuGet.ProjectManagement.BuildIntegratedPackageReference value = default;
        NuGet.LibraryModel.LibraryDependency arg1 = default;
        NuGet.Frameworks.NuGetFramework arg2 = default;
        _ = new global::NuGet.ProjectManagement.BuildIntegratedPackageReference(arg1, arg2);
        NuGet.LibraryModel.LibraryDependency arg3 = default;
        NuGet.Frameworks.NuGetFramework arg4 = default;
        NuGet.Packaging.Core.PackageIdentity arg5 = default;
        _ = new global::NuGet.ProjectManagement.BuildIntegratedPackageReference(arg3, arg4, arg5);
        _ = value.Dependency;
    }

    private static void Exercise_NuGet_ProjectManagement_BuildIntegratedProjectUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.BuildIntegratedProjectUtility);
        NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject arg1 = default;
        _ = global::NuGet.ProjectManagement.BuildIntegratedProjectUtility.GetLockFileOrNull(arg1);
        string arg2 = default;
        _ = global::NuGet.ProjectManagement.BuildIntegratedProjectUtility.GetLockFileOrNull(arg2);
        NuGet.ProjectModel.LockFile arg3 = default;
        _ = global::NuGet.ProjectManagement.BuildIntegratedProjectUtility.GetOrderedLockFileDependencies(arg3);
        NuGet.ProjectModel.LockFile arg4 = default;
        _ = global::NuGet.ProjectManagement.BuildIntegratedProjectUtility.GetOrderedLockFilePackageDependencies(arg4);
        NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject arg5 = default;
        _ = global::NuGet.ProjectManagement.BuildIntegratedProjectUtility.GetOrderedProjectPackageDependencies(arg5);
    }

    private static void Exercise_NuGet_ProjectManagement_CollectionsUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.CollectionsUtility);
        System.Collections.Generic.ICollection<object> arg1 = default;
        System.Collections.Generic.IEnumerable<object> arg2 = default;
        global::NuGet.ProjectManagement.CollectionsUtility.AddRange<object>(arg1, arg2);
        System.Collections.Generic.ICollection<object> arg3 = default;
        System.Func<object, bool> arg4 = default;
        _ = global::NuGet.ProjectManagement.CollectionsUtility.RemoveAll<object>(arg3, arg4);
    }

    private static void Exercise_NuGet_ProjectManagement_ConsoleProjectContext()
    {
        _ = typeof(global::NuGet.ProjectManagement.ConsoleProjectContext);
        global::NuGet.ProjectManagement.ConsoleProjectContext value = default;
        _ = value.ActionType;
        value.ActionType = default;
        NuGet.Common.ILogger arg1 = default;
        _ = new global::NuGet.ProjectManagement.ConsoleProjectContext(arg1);
        _ = value.ExecutionContext;
        NuGet.Common.ILogMessage arg2 = default;
        value.Log(arg2);
        NuGet.ProjectManagement.MessageLevel arg3 = default;
        string arg4 = default;
        object[] arg5 = default;
        value.Log(arg3, arg4, arg5);
        _ = value.OperationId;
        value.OperationId = default;
        _ = value.OriginalPackagesConfig;
        value.OriginalPackagesConfig = default;
        _ = value.PackageExtractionContext;
        value.PackageExtractionContext = default;
        NuGet.Common.ILogMessage arg6 = default;
        value.ReportError(arg6);
        string arg7 = default;
        value.ReportError(arg7);
        _ = value.SourceControlManagerProvider;
        string arg8 = default;
        _ = value.ResolveFileConflict(arg8);
    }

    private static void Exercise_NuGet_ProjectManagement_Constants()
    {
        _ = typeof(global::NuGet.ProjectManagement.Constants);
        _ = global::NuGet.ProjectManagement.Constants.ResourceAssemblyExtension;
        _ = global::NuGet.ProjectManagement.Constants.AssemblyReferencesExtensions;
        _ = global::NuGet.ProjectManagement.Constants.BeginIgnoreMarker;
        _ = global::NuGet.ProjectManagement.Constants.BinDirectory;
        _ = global::NuGet.ProjectManagement.Constants.EndIgnoreMarker;
        _ = global::NuGet.ProjectManagement.Constants.JSProjectExt;
        _ = global::NuGet.ProjectManagement.Constants.MirroringReferenceFile;
        _ = global::NuGet.ProjectManagement.Constants.NativeTFM;
        _ = global::NuGet.ProjectManagement.Constants.PackageReferenceFile;
        _ = global::NuGet.ProjectManagement.Constants.ProjectExt;
        _ = global::NuGet.ProjectManagement.Constants.ReadmeFileName;
        _ = global::NuGet.ProjectManagement.Constants.TargetFrameworkMoniker;
        _ = global::NuGet.ProjectManagement.Constants.TargetPlatformIdentifier;
        _ = global::NuGet.ProjectManagement.Constants.TargetPlatformVersion;
        _ = global::NuGet.ProjectManagement.Constants.Unpublished;
        _ = global::NuGet.ProjectManagement.Constants.VCXProjextExt;
    }

    private static void Exercise_NuGet_ProjectManagement_DependencyGraphCacheContext()
    {
        _ = typeof(global::NuGet.ProjectManagement.DependencyGraphCacheContext);
        global::NuGet.ProjectManagement.DependencyGraphCacheContext value = default;
        _ = value.DependencyGraphCache;
        value.DependencyGraphCache = default;
        _ = new global::NuGet.ProjectManagement.DependencyGraphCacheContext();
        NuGet.Common.ILogger arg1 = default;
        NuGet.Configuration.ISettings arg2 = default;
        _ = new global::NuGet.ProjectManagement.DependencyGraphCacheContext(arg1, arg2);
        _ = value.DirectReferenceCache;
        value.DirectReferenceCache = default;
        _ = value.Logger;
        _ = value.PackageSpecCache;
        value.PackageSpecCache = default;
        _ = value.Settings;
    }

    private static void Exercise_NuGet_ProjectManagement_EmptyNuGetProjectContext()
    {
        _ = typeof(global::NuGet.ProjectManagement.EmptyNuGetProjectContext);
        global::NuGet.ProjectManagement.EmptyNuGetProjectContext value = default;
        _ = value.ActionType;
        value.ActionType = default;
        _ = new global::NuGet.ProjectManagement.EmptyNuGetProjectContext();
        _ = value.ExecutionContext;
        NuGet.Common.ILogMessage arg1 = default;
        value.Log(arg1);
        NuGet.ProjectManagement.MessageLevel arg2 = default;
        string arg3 = default;
        object[] arg4 = default;
        value.Log(arg2, arg3, arg4);
        _ = value.OperationId;
        value.OperationId = default;
        _ = value.OriginalPackagesConfig;
        value.OriginalPackagesConfig = default;
        _ = value.PackageExtractionContext;
        value.PackageExtractionContext = default;
        NuGet.Common.ILogMessage arg5 = default;
        value.ReportError(arg5);
        string arg6 = default;
        value.ReportError(arg6);
        string arg7 = default;
        _ = value.ResolveFileConflict(arg7);
        _ = value.SourceControlManagerProvider;
    }

    private static void Exercise_NuGet_ProjectManagement_ExecutionContext()
    {
        _ = typeof(global::NuGet.ProjectManagement.ExecutionContext);
        global::NuGet.ProjectManagement.ExecutionContext value = default;
        _ = value.DirectInstall;
        new DummyExecutionContext().SetDirectInstall(default);
        _ = new DummyExecutionContext();
        string arg1 = default;
        _ = value.OpenFile(arg1);
    }

    private static void Exercise_NuGet_ProjectManagement_FileConflictAction()
    {
        _ = typeof(global::NuGet.ProjectManagement.FileConflictAction);
        _ = global::NuGet.ProjectManagement.FileConflictAction.Ignore;
        _ = global::NuGet.ProjectManagement.FileConflictAction.IgnoreAll;
        _ = global::NuGet.ProjectManagement.FileConflictAction.Overwrite;
        _ = global::NuGet.ProjectManagement.FileConflictAction.OverwriteAll;
        _ = global::NuGet.ProjectManagement.FileConflictAction.PromptUser;
    }

    private static void Exercise_NuGet_ProjectManagement_FileSystemUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.FileSystemUtility);
        string arg1 = default;
        string arg2 = default;
        System.Action<System.IO.Stream> arg3 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg4 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.AddFile(arg1, arg2, arg3, arg4);
        string arg5 = default;
        string arg6 = default;
        System.IO.Stream arg7 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg8 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.AddFile(arg5, arg6, arg7, arg8);
        string arg9 = default;
        System.Func<System.IO.Stream> arg10 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.ContentEquals(arg9, arg10);
        string arg11 = default;
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg12 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.ContentEqualsAsync(arg11, arg12);
        string arg13 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.CreateFile(arg13);
        string arg14 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg15 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.CreateFile(arg14, arg15);
        string arg16 = default;
        string arg17 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg18 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.CreateFile(arg16, arg17, arg18);
        string arg19 = default;
        bool arg20 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg21 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.DeleteDirectory(arg19, arg20, arg21);
        string arg22 = default;
        bool arg23 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg24 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.DeleteDirectorySafe(arg22, arg23, arg24);
        string arg25 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg26 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.DeleteFile(arg25, arg26);
        string arg27 = default;
        string arg28 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg29 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.DeleteFileAndParentDirectoriesIfEmpty(arg27, arg28, arg29);
        System.Collections.Generic.IEnumerable<NuGet.Packaging.ZipFilePair> arg30 = default;
        string arg31 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg32 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.DeleteFiles(arg30, arg31, arg32);
        string arg33 = default;
        string arg34 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.DirectoryExists(arg33, arg34);
        string arg35 = default;
        string arg36 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.FileExists(arg35, arg36);
        string arg37 = default;
        string arg38 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.GetDirectories(arg37, arg38);
        string arg39 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.GetFileStream(arg39);
        string arg40 = default;
        string arg41 = default;
        string arg42 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.GetFiles(arg40, arg41, arg42);
        string arg43 = default;
        string arg44 = default;
        string arg45 = default;
        bool arg46 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.GetFiles(arg43, arg44, arg45, arg46);
        string arg47 = default;
        string arg48 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.GetFullPath(arg47, arg48);
        string arg49 = default;
        string arg50 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.GetRelativePath(arg49, arg50);
        string arg51 = default;
        string arg52 = default;
        _ = global::NuGet.ProjectManagement.FileSystemUtility.MakeRelativePath(arg51, arg52);
        string arg53 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.MakeWritable(arg53);
        System.Collections.Generic.IEnumerable<string> arg54 = default;
        string arg55 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg56 = default;
        global::NuGet.ProjectManagement.FileSystemUtility.PendAddFiles(arg54, arg55, arg56);
    }

    private static void Exercise_NuGet_ProjectManagement_FileTransformExtensions()
    {
        _ = typeof(global::NuGet.ProjectManagement.FileTransformExtensions);
        global::NuGet.ProjectManagement.FileTransformExtensions value = default;
        NuGet.ProjectManagement.FileTransformExtensions arg1 = default;
        _ = value.Equals(arg1);
        string arg2 = default;
        string arg3 = default;
        _ = new global::NuGet.ProjectManagement.FileTransformExtensions(arg2, arg3);
        _ = value.InstallExtension;
        _ = value.UninstallExtension;
        _ = value.GetHashCode();
    }

    private static void Exercise_NuGet_ProjectManagement_FolderNuGetProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.FolderNuGetProject);
        global::NuGet.ProjectManagement.FolderNuGetProject value = default;
        NuGet.Packaging.Core.PackageIdentity arg1 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg2 = default;
        System.Threading.CancellationToken arg3 = default;
        _ = value.CopySatelliteFilesAsync(arg1, arg2, arg3);
        NuGet.Packaging.Core.PackageIdentity arg4 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg5 = default;
        System.Threading.CancellationToken arg6 = default;
        _ = value.DeletePackage(arg4, arg5, arg6);
        string arg7 = default;
        _ = new global::NuGet.ProjectManagement.FolderNuGetProject(arg7);
        string arg8 = default;
        NuGet.Packaging.PackagePathResolver arg9 = default;
        _ = new global::NuGet.ProjectManagement.FolderNuGetProject(arg8, arg9);
        string arg10 = default;
        NuGet.Packaging.PackagePathResolver arg11 = default;
        NuGet.Frameworks.NuGetFramework arg12 = default;
        _ = new global::NuGet.ProjectManagement.FolderNuGetProject(arg10, arg11, arg12);
        NuGet.Packaging.Core.PackageIdentity arg13 = default;
        _ = value.GetInstalledManifestFilePath(arg13);
        NuGet.Packaging.Core.PackageIdentity arg14 = default;
        _ = value.GetInstalledPackageFilePath(arg14);
        NuGet.Packaging.Core.PackageIdentity arg15 = default;
        _ = value.GetInstalledPath(arg15);
        NuGet.Packaging.Core.PackageIdentity arg16 = default;
        _ = value.GetPackageDownloadMarkerFilePath(arg16);
        NuGet.Packaging.Core.PackageIdentity arg17 = default;
        _ = value.ManifestExists(arg17);
        NuGet.Packaging.Core.PackageIdentity arg18 = default;
        _ = value.PackageAndManifestExists(arg18);
        NuGet.Packaging.Core.PackageIdentity arg19 = default;
        _ = value.PackageExists(arg19);
        NuGet.Packaging.Core.PackageIdentity arg20 = default;
        NuGet.Packaging.PackageSaveMode arg21 = default;
        _ = value.PackageExists(arg20, arg21);
        _ = value.Root;
        value.Root = default;
        System.Threading.CancellationToken arg22 = default;
        _ = value.GetInstalledPackagesAsync(arg22);
        NuGet.Packaging.Core.PackageIdentity arg23 = default;
        NuGet.Protocol.Core.Types.DownloadResourceResult arg24 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg25 = default;
        System.Threading.CancellationToken arg26 = default;
        _ = value.InstallPackageAsync(arg23, arg24, arg25, arg26);
        NuGet.Packaging.Core.PackageIdentity arg27 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg28 = default;
        System.Threading.CancellationToken arg29 = default;
        _ = value.UninstallPackageAsync(arg27, arg28, arg29);
    }

    private static void Exercise_NuGet_ProjectManagement_IDependencyGraphProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.IDependencyGraphProject);
        global::NuGet.ProjectManagement.IDependencyGraphProject value = default;
        NuGet.ProjectManagement.DependencyGraphCacheContext arg1 = default;
        _ = value.GetPackageSpecsAndAdditionalMessagesAsync(arg1);
        NuGet.ProjectManagement.DependencyGraphCacheContext arg2 = default;
        _ = value.GetPackageSpecsAsync(arg2);
        _ = value.MSBuildProjectPath;
    }

    private static void Exercise_NuGet_ProjectManagement_ImportLocation()
    {
        _ = typeof(global::NuGet.ProjectManagement.ImportLocation);
        _ = global::NuGet.ProjectManagement.ImportLocation.Bottom;
        _ = global::NuGet.ProjectManagement.ImportLocation.Top;
    }

    private static void Exercise_NuGet_ProjectManagement_IMSBuildNuGetProjectContext()
    {
        _ = typeof(global::NuGet.ProjectManagement.IMSBuildNuGetProjectContext);
        global::NuGet.ProjectManagement.IMSBuildNuGetProjectContext value = default;
        _ = value.BindingRedirectsDisabled;
        _ = value.SkipAssemblyReferences;
    }

    private static void Exercise_NuGet_ProjectManagement_IMSBuildProjectSystem()
    {
        _ = typeof(global::NuGet.ProjectManagement.IMSBuildProjectSystem);
        global::NuGet.ProjectManagement.IMSBuildProjectSystem value = default;
        value.AddBindingRedirects();
        string arg1 = default;
        value.AddExistingFile(arg1);
        string arg2 = default;
        System.IO.Stream arg3 = default;
        value.AddFile(arg2, arg3);
        string arg4 = default;
        string arg5 = default;
        _ = value.AddFrameworkReferenceAsync(arg4, arg5);
        string arg6 = default;
        NuGet.ProjectManagement.ImportLocation arg7 = default;
        value.AddImport(arg6, arg7);
        string arg8 = default;
        _ = value.AddReferenceAsync(arg8);
        _ = value.BeginProcessingAsync();
        string arg9 = default;
        bool arg10 = default;
        value.DeleteDirectory(arg9, arg10);
        _ = value.EndProcessingAsync();
        string arg11 = default;
        _ = value.FileExistsInProject(arg11);
        string arg12 = default;
        _ = value.GetDirectories(arg12);
        string arg13 = default;
        string arg14 = default;
        bool arg15 = default;
        _ = value.GetFiles(arg13, arg14, arg15);
        string arg16 = default;
        _ = value.GetFullPaths(arg16);
        // GetPropertyValue is annotated [RUC]/[RDC] - intentionally AOT-incompatible (uses dynamic)
        string arg18 = default;
        _ = value.IsSupportedFile(arg18);
        _ = value.NuGetProjectContext;
        value.NuGetProjectContext = default;
        _ = value.ProjectFileFullPath;
        _ = value.ProjectFullPath;
        _ = value.ProjectName;
        _ = value.ProjectUniqueName;
        string arg19 = default;
        _ = value.ReferenceExistsAsync(arg19);
        System.Collections.Generic.IEnumerable<string> arg20 = default;
        value.RegisterProcessedFiles(arg20);
        string arg21 = default;
        value.RemoveFile(arg21);
        string arg22 = default;
        value.RemoveImport(arg22);
        string arg23 = default;
        _ = value.RemoveReferenceAsync(arg23);
        string arg24 = default;
        _ = value.ResolvePath(arg24);
        _ = value.TargetFramework;
    }

    private static void Exercise_NuGet_ProjectManagement_InternalZipFileInfo()
    {
        _ = typeof(global::NuGet.ProjectManagement.InternalZipFileInfo);
        global::NuGet.ProjectManagement.InternalZipFileInfo value = default;
        string arg1 = default;
        string arg2 = default;
        _ = new global::NuGet.ProjectManagement.InternalZipFileInfo(arg1, arg2);
        _ = value.ZipArchiveEntryFullName;
        _ = value.ZipArchivePath;
    }

    private static void Exercise_NuGet_ProjectManagement_INuGetProjectContext()
    {
        _ = typeof(global::NuGet.ProjectManagement.INuGetProjectContext);
        global::NuGet.ProjectManagement.INuGetProjectContext value = default;
        _ = value.ActionType;
        value.ActionType = default;
        _ = value.ExecutionContext;
        NuGet.Common.ILogMessage arg1 = default;
        value.Log(arg1);
        NuGet.ProjectManagement.MessageLevel arg2 = default;
        string arg3 = default;
        object[] arg4 = default;
        value.Log(arg2, arg3, arg4);
        _ = value.OperationId;
        value.OperationId = default;
        _ = value.OriginalPackagesConfig;
        value.OriginalPackagesConfig = default;
        _ = value.PackageExtractionContext;
        value.PackageExtractionContext = default;
        NuGet.Common.ILogMessage arg5 = default;
        value.ReportError(arg5);
        string arg6 = default;
        value.ReportError(arg6);
        string arg7 = default;
        _ = value.ResolveFileConflict(arg7);
        _ = value.SourceControlManagerProvider;
    }

    private static void Exercise_NuGet_ProjectManagement_INuGetProjectServices()
    {
        _ = typeof(global::NuGet.ProjectManagement.INuGetProjectServices);
        global::NuGet.ProjectManagement.INuGetProjectServices value = default;
        _ = value.Capabilities;
        _ = value.ProjectSystem;
        _ = value.References;
        _ = value.ReferencesReader;
        _ = value.ScriptService;
    }

    private static void Exercise_NuGet_ProjectManagement_IPackageEventsProvider()
    {
        _ = typeof(global::NuGet.ProjectManagement.IPackageEventsProvider);
        global::NuGet.ProjectManagement.IPackageEventsProvider value = default;
        _ = value.GetPackageEvents();
    }

    private static void Exercise_NuGet_ProjectManagement_IPackageFileTransformer()
    {
        _ = typeof(global::NuGet.ProjectManagement.IPackageFileTransformer);
        global::NuGet.ProjectManagement.IPackageFileTransformer value = default;
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg1 = default;
        string arg2 = default;
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.InternalZipFileInfo> arg3 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg4 = default;
        System.Threading.CancellationToken arg5 = default;
        _ = value.RevertFileAsync(arg1, arg2, arg3, arg4, arg5);
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg6 = default;
        string arg7 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg8 = default;
        System.Threading.CancellationToken arg9 = default;
        _ = value.TransformFileAsync(arg6, arg7, arg8, arg9);
    }

    private static void Exercise_NuGet_ProjectManagement_IProjectScriptHostService()
    {
        _ = typeof(global::NuGet.ProjectManagement.IProjectScriptHostService);
        global::NuGet.ProjectManagement.IProjectScriptHostService value = default;
        NuGet.Packaging.Core.PackageIdentity arg1 = default;
        string arg2 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg3 = default;
        bool arg4 = default;
        System.Threading.CancellationToken arg5 = default;
        _ = value.ExecutePackageInitScriptAsync(arg1, arg2, arg3, arg4, arg5);
        NuGet.Packaging.Core.PackageIdentity arg6 = default;
        string arg7 = default;
        string arg8 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg9 = default;
        bool arg10 = default;
        System.Threading.CancellationToken arg11 = default;
        _ = value.ExecutePackageScriptAsync(arg6, arg7, arg8, arg9, arg10, arg11);
    }

    private static void Exercise_NuGet_ProjectManagement_IProjectSystemCapabilities()
    {
        _ = typeof(global::NuGet.ProjectManagement.IProjectSystemCapabilities);
        global::NuGet.ProjectManagement.IProjectSystemCapabilities value = default;
        _ = value.NominatesOnSolutionLoad;
        _ = value.SupportsPackageReferences;
    }

    private static void Exercise_NuGet_ProjectManagement_IProjectSystemReferencesReader()
    {
        _ = typeof(global::NuGet.ProjectManagement.IProjectSystemReferencesReader);
        global::NuGet.ProjectManagement.IProjectSystemReferencesReader value = default;
        string arg1 = default;
        string[] arg2 = default;
        _ = value.GetItemsAsync(arg1, arg2);
        NuGet.Frameworks.NuGetFramework arg3 = default;
        System.Threading.CancellationToken arg4 = default;
        _ = value.GetPackageReferencesAsync(arg3, arg4);
        NuGet.Common.ILogger arg5 = default;
        System.Threading.CancellationToken arg6 = default;
        _ = value.GetProjectReferencesAsync(arg5, arg6);
    }

    private static void Exercise_NuGet_ProjectManagement_IProjectSystemReferencesService()
    {
        _ = typeof(global::NuGet.ProjectManagement.IProjectSystemReferencesService);
        global::NuGet.ProjectManagement.IProjectSystemReferencesService value = default;
        NuGet.LibraryModel.LibraryDependency arg1 = default;
        System.Threading.CancellationToken arg2 = default;
        _ = value.AddOrUpdatePackageReferenceAsync(arg1, arg2);
        string arg3 = default;
        _ = value.RemovePackageReferenceAsync(arg3);
    }

    private static void Exercise_NuGet_ProjectManagement_IProjectSystemService()
    {
        _ = typeof(global::NuGet.ProjectManagement.IProjectSystemService);
        global::NuGet.ProjectManagement.IProjectSystemService value = default;
        System.Threading.CancellationToken arg1 = default;
        _ = value.SaveProjectAsync(arg1);
    }

    private static void Exercise_NuGet_ProjectManagement_ISourceControlManagerProvider()
    {
        _ = typeof(global::NuGet.ProjectManagement.ISourceControlManagerProvider);
        global::NuGet.ProjectManagement.ISourceControlManagerProvider value = default;
        _ = value.GetSourceControlManager();
    }

    private static void Exercise_NuGet_ProjectManagement_JsonConfigUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.JsonConfigUtility);
        Newtonsoft.Json.Linq.JObject arg1 = default;
        NuGet.Packaging.Core.PackageDependency arg2 = default;
        global::NuGet.ProjectManagement.JsonConfigUtility.AddDependency(arg1, arg2);
        Newtonsoft.Json.Linq.JObject arg3 = default;
        NuGet.Packaging.Core.PackageIdentity arg4 = default;
        global::NuGet.ProjectManagement.JsonConfigUtility.AddDependency(arg3, arg4);
        Newtonsoft.Json.Linq.JObject arg5 = default;
        NuGet.Frameworks.NuGetFramework arg6 = default;
        global::NuGet.ProjectManagement.JsonConfigUtility.AddFramework(arg5, arg6);
        Newtonsoft.Json.Linq.JObject arg7 = default;
        global::NuGet.ProjectManagement.JsonConfigUtility.ClearFrameworks(arg7);
        Newtonsoft.Json.Linq.JObject arg8 = default;
        _ = global::NuGet.ProjectManagement.JsonConfigUtility.GetDependencies(arg8);
        Newtonsoft.Json.Linq.JObject arg9 = default;
        _ = global::NuGet.ProjectManagement.JsonConfigUtility.GetFrameworks(arg9);
        Newtonsoft.Json.Linq.JToken arg10 = default;
        _ = global::NuGet.ProjectManagement.JsonConfigUtility.ParseDependency(arg10);
        Newtonsoft.Json.Linq.JObject arg11 = default;
        string arg12 = default;
        global::NuGet.ProjectManagement.JsonConfigUtility.RemoveDependency(arg11, arg12);
    }

    private static void Exercise_NuGet_ProjectManagement_LoggerAdapter()
    {
        _ = typeof(global::NuGet.ProjectManagement.LoggerAdapter);
        global::NuGet.ProjectManagement.LoggerAdapter value = default;
        NuGet.ProjectManagement.INuGetProjectContext arg1 = default;
        _ = new global::NuGet.ProjectManagement.LoggerAdapter(arg1);
        _ = value.ProjectLogger;
        NuGet.Common.ILogMessage arg2 = default;
        value.Log(arg2);
        NuGet.Common.ILogMessage arg3 = default;
        _ = value.LogAsync(arg3);
        string arg4 = default;
        value.LogDebug(arg4);
        string arg5 = default;
        value.LogError(arg5);
        string arg6 = default;
        value.LogInformation(arg6);
        string arg7 = default;
        value.LogInformationSummary(arg7);
        string arg8 = default;
        value.LogMinimal(arg8);
        string arg9 = default;
        value.LogVerbose(arg9);
        string arg10 = default;
        value.LogWarning(arg10);
    }

    private static void Exercise_NuGet_ProjectManagement_MessageLevel()
    {
        _ = typeof(global::NuGet.ProjectManagement.MessageLevel);
        _ = global::NuGet.ProjectManagement.MessageLevel.Debug;
        _ = global::NuGet.ProjectManagement.MessageLevel.Error;
        _ = global::NuGet.ProjectManagement.MessageLevel.Info;
        _ = global::NuGet.ProjectManagement.MessageLevel.Warning;
    }

    private static void Exercise_NuGet_ProjectManagement_MessageLevelExtensions()
    {
        _ = typeof(global::NuGet.ProjectManagement.MessageLevelExtensions);
        NuGet.ProjectManagement.MessageLevel arg1 = default;
        _ = global::NuGet.ProjectManagement.MessageLevelExtensions.ToLogLevel(arg1);
    }

    private static void Exercise_NuGet_ProjectManagement_MSBuildNuGetProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.MSBuildNuGetProject);
        global::NuGet.ProjectManagement.MSBuildNuGetProject value = default;
        value.AddBindingRedirects();
        _ = value.DoesPackagesConfigExists();
        _ = value.FolderNuGetProject;
        NuGet.ProjectManagement.DependencyGraphCacheContext arg1 = default;
        _ = value.GetPackageSpecsAndAdditionalMessagesAsync(arg1);
        NuGet.ProjectManagement.DependencyGraphCacheContext arg2 = default;
        _ = value.GetPackageSpecsAsync(arg2);
        NuGet.ProjectManagement.IMSBuildProjectSystem arg3 = default;
        string arg4 = default;
        string arg5 = default;
        _ = new global::NuGet.ProjectManagement.MSBuildNuGetProject(arg3, arg4, arg5);
        _ = value.MSBuildProjectPath;
        value.PackageInstalled += default;
        value.PackageInstalled -= default;
        value.PackageInstalling += default;
        value.PackageInstalling -= default;
        value.PackageReferenceAdded += default;
        value.PackageReferenceAdded -= default;
        value.PackageReferenceRemoved += default;
        value.PackageReferenceRemoved -= default;
        value.PackageUninstalled += default;
        value.PackageUninstalled -= default;
        value.PackageUninstalling += default;
        value.PackageUninstalling -= default;
        _ = value.PackagesConfigNuGetProject;
        _ = value.ProjectSystem;
        System.Threading.CancellationToken arg6 = default;
        _ = value.GetInstalledPackagesAsync(arg6);
        NuGet.Packaging.Core.PackageIdentity arg7 = default;
        NuGet.Protocol.Core.Types.DownloadResourceResult arg8 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg9 = default;
        System.Threading.CancellationToken arg10 = default;
        _ = value.InstallPackageAsync(arg7, arg8, arg9, arg10);
        NuGet.ProjectManagement.INuGetProjectContext arg11 = default;
        System.Threading.CancellationToken arg12 = default;
        _ = value.PostProcessAsync(arg11, arg12);
        NuGet.Packaging.Core.PackageIdentity arg13 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg14 = default;
        System.Threading.CancellationToken arg15 = default;
        _ = value.UninstallPackageAsync(arg13, arg14, arg15);
    }

    private static void Exercise_NuGet_ProjectManagement_MSBuildNuGetProjectSystemUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.MSBuildNuGetProjectSystemUtility);
        NuGet.Frameworks.NuGetFramework arg1 = default;
        System.Collections.Generic.IEnumerable<NuGet.Packaging.FrameworkSpecificGroup> arg2 = default;
        _ = global::NuGet.ProjectManagement.MSBuildNuGetProjectSystemUtility.GetMostCompatibleGroup(arg1, arg2);
        NuGet.Packaging.FrameworkSpecificGroup arg3 = default;
        _ = global::NuGet.ProjectManagement.MSBuildNuGetProjectSystemUtility.IsValid(arg3);
        NuGet.Packaging.FrameworkSpecificGroup arg4 = default;
        _ = global::NuGet.ProjectManagement.MSBuildNuGetProjectSystemUtility.Normalize(arg4);
    }

    private static void Exercise_NuGet_ProjectManagement_NuGetActionType()
    {
        _ = typeof(global::NuGet.ProjectManagement.NuGetActionType);
        _ = global::NuGet.ProjectManagement.NuGetActionType.Install;
        _ = global::NuGet.ProjectManagement.NuGetActionType.Reinstall;
        _ = global::NuGet.ProjectManagement.NuGetActionType.Uninstall;
        _ = global::NuGet.ProjectManagement.NuGetActionType.Update;
        _ = global::NuGet.ProjectManagement.NuGetActionType.UpdateAll;
    }

    private static void Exercise_NuGet_ProjectManagement_NuGetProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.NuGetProject);
        global::NuGet.ProjectManagement.NuGetProject value = default;
        string arg1 = default;
        _ = value.GetMetadata<object>(arg1);
        string arg2 = default;
        _ = value.GetMetadataOrNull(arg2);
        _ = new DummyNuGetProject().GetInternalMetadata();
        _ = value.Metadata;
        _ = new DummyNuGetProject();
        System.Collections.Generic.Dictionary<string, object> arg3 = default;
        _ = new DummyNuGetProject(arg3);
        _ = value.ProjectServices;
        new DummyNuGetProject().SetProjectServices(default);
        _ = value.ProjectStyle;
        new DummyNuGetProject().SetProjectStyle(default);
        System.Threading.CancellationToken arg4 = default;
        _ = value.SaveAsync(arg4);
        string arg5 = default;
        object arg6 = default;
        _ = value.TryGetMetadata<object>(arg5, out arg6);
        System.Threading.CancellationToken arg7 = default;
        _ = value.GetInstalledPackagesAsync(arg7);
        NuGet.Packaging.Core.PackageIdentity arg8 = default;
        NuGet.Protocol.Core.Types.DownloadResourceResult arg9 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg10 = default;
        System.Threading.CancellationToken arg11 = default;
        _ = value.InstallPackageAsync(arg8, arg9, arg10, arg11);
        NuGet.Packaging.Core.PackageIdentity arg12 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg13 = default;
        System.Threading.CancellationToken arg14 = default;
        _ = value.UninstallPackageAsync(arg12, arg13, arg14);
        NuGet.ProjectManagement.NuGetProject arg15 = default;
        _ = global::NuGet.ProjectManagement.NuGetProject.GetUniqueNameOrName(arg15);
        NuGet.ProjectManagement.INuGetProjectContext arg16 = default;
        System.Threading.CancellationToken arg17 = default;
        _ = value.PostProcessAsync(arg16, arg17);
        NuGet.ProjectManagement.INuGetProjectContext arg18 = default;
        System.Threading.CancellationToken arg19 = default;
        _ = value.PreProcessAsync(arg18, arg19);
    }

    private static void Exercise_NuGet_ProjectManagement_NuGetProjectMetadataKeys()
    {
        _ = typeof(global::NuGet.ProjectManagement.NuGetProjectMetadataKeys);
        _ = global::NuGet.ProjectManagement.NuGetProjectMetadataKeys.FullPath;
        _ = global::NuGet.ProjectManagement.NuGetProjectMetadataKeys.Name;
        _ = global::NuGet.ProjectManagement.NuGetProjectMetadataKeys.ProjectId;
        _ = global::NuGet.ProjectManagement.NuGetProjectMetadataKeys.SupportedFrameworks;
        _ = global::NuGet.ProjectManagement.NuGetProjectMetadataKeys.TargetFramework;
        _ = global::NuGet.ProjectManagement.NuGetProjectMetadataKeys.UniqueName;
    }

    private static void Exercise_NuGet_ProjectManagement_PackageEventArgs()
    {
        _ = typeof(global::NuGet.ProjectManagement.PackageEventArgs);
        global::NuGet.ProjectManagement.PackageEventArgs value = default;
        _ = value.Identity;
        _ = value.InstallPath;
        _ = new global::NuGet.ProjectManagement.PackageEventArgs();
        NuGet.ProjectManagement.NuGetProject arg1 = default;
        NuGet.Packaging.Core.PackageIdentity arg2 = default;
        string arg3 = default;
        _ = new global::NuGet.ProjectManagement.PackageEventArgs(arg1, arg2, arg3);
        _ = value.Project;
    }

    private static void Exercise_NuGet_ProjectManagement_PackageEvents()
    {
        _ = typeof(global::NuGet.ProjectManagement.PackageEvents);
        global::NuGet.ProjectManagement.PackageEvents value = default;
        value.PackageInstalled += default;
        value.PackageInstalled -= default;
        value.PackageInstalling += default;
        value.PackageInstalling -= default;
        value.PackageReferenceAdded += default;
        value.PackageReferenceAdded -= default;
        value.PackageReferenceRemoved += default;
        value.PackageReferenceRemoved -= default;
        value.PackageUninstalled += default;
        value.PackageUninstalled -= default;
        value.PackageUninstalling += default;
        value.PackageUninstalling -= default;
    }

    private static void Exercise_NuGet_ProjectManagement_PackageEventsProvider()
    {
        _ = typeof(global::NuGet.ProjectManagement.PackageEventsProvider);
        global::NuGet.ProjectManagement.PackageEventsProvider value = default;
        _ = value.GetPackageEvents();
        _ = new global::NuGet.ProjectManagement.PackageEventsProvider();
    }

    private static void Exercise_NuGet_ProjectManagement_PackagesConfigNuGetProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.PackagesConfigNuGetProject);
        global::NuGet.ProjectManagement.PackagesConfigNuGetProject value = default;
        _ = value.FullPath;
        _ = value.GetPackagesConfig();
        _ = value.PackagesConfigExists();
        string arg1 = default;
        System.Collections.Generic.Dictionary<string, object> arg2 = default;
        _ = new global::NuGet.ProjectManagement.PackagesConfigNuGetProject(arg1, arg2);
        System.Threading.CancellationToken arg3 = default;
        _ = value.GetInstalledPackagesAsync(arg3);
        NuGet.Packaging.Core.PackageIdentity arg4 = default;
        NuGet.Protocol.Core.Types.DownloadResourceResult arg5 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg6 = default;
        System.Threading.CancellationToken arg7 = default;
        _ = value.InstallPackageAsync(arg4, arg5, arg6, arg7);
        NuGet.Packaging.Core.PackageIdentity arg8 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg9 = default;
        System.Threading.CancellationToken arg10 = default;
        _ = value.UninstallPackageAsync(arg8, arg9, arg10);
    }

    private static void Exercise_NuGet_ProjectManagement_PowerShellScripts()
    {
        _ = typeof(global::NuGet.ProjectManagement.PowerShellScripts);
        _ = global::NuGet.ProjectManagement.PowerShellScripts.InitPS1RelativePath;
        _ = global::NuGet.ProjectManagement.PowerShellScripts.Install;
        _ = global::NuGet.ProjectManagement.PowerShellScripts.Uninstall;
    }

    private static void Exercise_NuGet_ProjectManagement_Preprocessor()
    {
        _ = typeof(global::NuGet.ProjectManagement.Preprocessor);
        global::NuGet.ProjectManagement.Preprocessor value = default;
        _ = new global::NuGet.ProjectManagement.Preprocessor();
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg1 = default;
        string arg2 = default;
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.InternalZipFileInfo> arg3 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg4 = default;
        System.Threading.CancellationToken arg5 = default;
        _ = value.RevertFileAsync(arg1, arg2, arg3, arg4, arg5);
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg6 = default;
        string arg7 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg8 = default;
        System.Threading.CancellationToken arg9 = default;
        _ = value.TransformFileAsync(arg6, arg7, arg8, arg9);
    }

    private static void Exercise_NuGet_ProjectManagement_ProjectBuildProperties()
    {
        _ = typeof(global::NuGet.ProjectManagement.ProjectBuildProperties);
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.AssemblyName;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.AssetTargetFallback;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.CLRSupport;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.CentralPackageFloatingVersionsEnabled;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.CentralPackageTransitivePinningEnabled;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.CentralPackageVersionOverrideEnabled;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.Clear;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.DotnetCliToolTargetFramework;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.ExcludeAssets;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.IncludeAssets;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.MSBuildProjectExtensionsPath;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.ManagePackageVersionsCentrally;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.NoWarn;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.NuGetAudit;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.NuGetAuditLevel;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.NuGetAuditMode;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.NuGetLockFilePath;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.PackageId;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.PackageTargetFallback;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.PackageVersion;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.PrivateAssets;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.ProjectTypeGuids;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.ReferenceOutputAssembly;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreAdditionalProjectFallbackFolders;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreAdditionalProjectFallbackFoldersExcludes;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreAdditionalProjectSources;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreEnablePackagePruning;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreFallbackFolders;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreLockedMode;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestorePackagePruningDefault;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestorePackagesPath;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestorePackagesWithLockFile;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreProjectStyle;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreSources;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RestoreUseLegacyDependencyResolver;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RuntimeIdentifier;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RuntimeIdentifierGraphPath;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RuntimeIdentifiers;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.RuntimeSupports;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.SdkAnalysisLevel;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetFramework;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetFrameworkIdentifier;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetFrameworkMoniker;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetFrameworkProfile;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetFrameworkVersion;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetFrameworks;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetPlatformIdentifier;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetPlatformMinVersion;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetPlatformMoniker;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TargetPlatformVersion;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.TreatWarningsAsErrors;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.UsingMicrosoftNETSdk;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.Version;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.WarningsAsErrors;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.WarningsNotAsErrors;
        _ = global::NuGet.ProjectManagement.ProjectBuildProperties.WindowsTargetPlatformMinVersion;
    }

    private static void Exercise_NuGet_ProjectManagement_ProjectItemProperties()
    {
        _ = typeof(global::NuGet.ProjectManagement.ProjectItemProperties);
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.Aliases;
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.ExcludeAssets;
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.GeneratePathProperty;
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.IncludeAssets;
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.IsImplicitlyDefined;
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.NoWarn;
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.PrivateAssets;
        _ = global::NuGet.ProjectManagement.ProjectItemProperties.VersionOverride;
    }

    private static void Exercise_NuGet_ProjectManagement_ProjectItems()
    {
        _ = typeof(global::NuGet.ProjectManagement.ProjectItems);
        _ = global::NuGet.ProjectManagement.ProjectItems.FrameworkReference;
        _ = global::NuGet.ProjectManagement.ProjectItems.NuGetAuditSuppress;
        _ = global::NuGet.ProjectManagement.ProjectItems.PackageDownload;
        _ = global::NuGet.ProjectManagement.ProjectItems.PackageReference;
        _ = global::NuGet.ProjectManagement.ProjectItems.PackageVersion;
        _ = global::NuGet.ProjectManagement.ProjectItems.ProjectReference;
        _ = global::NuGet.ProjectManagement.ProjectItems.PrunePackageReference;
    }

    private static void Exercise_NuGet_ProjectManagement_Projects_BuildIntegratedNuGetProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject);
        global::NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject value = default;
        _ = new DummyBuildIntegratedNuGetProject();
        string arg1 = default;
        _ = value.AddFileToProjectAsync(arg1);
        _ = value.GetAssetsFilePathAsync();
        _ = value.GetAssetsFilePathOrNullAsync();
        _ = value.GetCacheFilePathAsync();
        NuGet.ProjectManagement.DependencyGraphCacheContext arg2 = default;
        _ = value.GetPackageSpecsAndAdditionalMessagesAsync(arg2);
        NuGet.ProjectManagement.DependencyGraphCacheContext arg3 = default;
        _ = value.GetPackageSpecsAsync(arg3);
        string arg4 = default;
        NuGet.Versioning.VersionRange arg5 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg6 = default;
        NuGet.ProjectManagement.BuildIntegratedInstallationContext arg7 = default;
        System.Threading.CancellationToken arg8 = default;
        _ = value.InstallPackageAsync(arg4, arg5, arg6, arg7, arg8);
        _ = value.MSBuildProjectPath;
        _ = value.ProjectName;
        string arg9 = default;
        NuGet.ProjectManagement.BuildIntegratedInstallationContext arg10 = default;
        System.Threading.CancellationToken arg11 = default;
        _ = value.UninstallPackageAsync(arg9, arg10, arg11);
        NuGet.Packaging.Core.PackageIdentity arg12 = default;
        NuGet.Protocol.Core.Types.DownloadResourceResult arg13 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg14 = default;
        System.Threading.CancellationToken arg15 = default;
        _ = value.InstallPackageAsync(arg12, arg13, arg14, arg15);
    }

    private static void Exercise_NuGet_ProjectManagement_Projects_INuGetIntegratedProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.Projects.INuGetIntegratedProject);
    }

    private static void Exercise_NuGet_ProjectManagement_Projects_ProjectJsonNuGetProject()
    {
        _ = typeof(global::NuGet.ProjectManagement.Projects.ProjectJsonNuGetProject);
        global::NuGet.ProjectManagement.Projects.ProjectJsonNuGetProject value = default;
        NuGet.Frameworks.NuGetFramework arg1 = default;
        _ = new DummyProjectJsonNuGetProject().InvokeIsUAPFramework(arg1);
        _ = value.JsonConfigPath;
        string arg2 = default;
        string arg3 = default;
        _ = new global::NuGet.ProjectManagement.Projects.ProjectJsonNuGetProject(arg2, arg3);
        string arg4 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg5 = default;
        System.Threading.CancellationToken arg6 = default;
        _ = value.RemoveDependencyAsync(arg4, arg5, arg6);
        string arg7 = default;
        _ = value.AddFileToProjectAsync(arg7);
        _ = value.GetAssetsFilePathAsync();
        _ = value.GetAssetsFilePathOrNullAsync();
        _ = value.GetCacheFilePathAsync();
        System.Threading.CancellationToken arg8 = default;
        _ = value.GetInstalledPackagesAsync(arg8);
        NuGet.ProjectManagement.DependencyGraphCacheContext arg9 = default;
        _ = value.GetPackageSpecsAndAdditionalMessagesAsync(arg9);
        NuGet.ProjectManagement.DependencyGraphCacheContext arg10 = default;
        _ = value.GetPackageSpecsAsync(arg10);
        string arg11 = default;
        NuGet.Versioning.VersionRange arg12 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg13 = default;
        NuGet.ProjectManagement.BuildIntegratedInstallationContext arg14 = default;
        System.Threading.CancellationToken arg15 = default;
        _ = value.InstallPackageAsync(arg11, arg12, arg13, arg14, arg15);
        _ = value.MSBuildProjectPath;
        _ = value.ProjectName;
        NuGet.Packaging.Core.PackageIdentity arg16 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg17 = default;
        System.Threading.CancellationToken arg18 = default;
        _ = value.UninstallPackageAsync(arg16, arg17, arg18);
        string arg19 = default;
        NuGet.ProjectManagement.BuildIntegratedInstallationContext arg20 = default;
        System.Threading.CancellationToken arg21 = default;
        _ = value.UninstallPackageAsync(arg19, arg20, arg21);
        _ = new DummyProjectJsonNuGetProject().InvokeGetMSBuildProjectExtensionsPathAsync();
        _ = new DummyProjectJsonNuGetProject().InvokeUpdateInternalTargetFrameworkAsync();
    }

    private static void Exercise_NuGet_ProjectManagement_SourceControlManager()
    {
        _ = typeof(global::NuGet.ProjectManagement.SourceControlManager);
        global::NuGet.ProjectManagement.SourceControlManager value = default;
        _ = value.IsPackagesFolderBoundToSourceControl();
        _ = new DummySourceControlManager(default).GetSettings();
        new DummySourceControlManager(default).SetSettings(default);
        NuGet.Configuration.ISettings arg1 = default;
        _ = new DummySourceControlManager(arg1);
        string arg2 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg3 = default;
        _ = value.CreateFile(arg2, arg3);
        System.Collections.Generic.IEnumerable<string> arg4 = default;
        string arg5 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg6 = default;
        value.PendAddFiles(arg4, arg5, arg6);
        System.Collections.Generic.IEnumerable<string> arg7 = default;
        string arg8 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg9 = default;
        value.PendDeleteFiles(arg7, arg8, arg9);
    }

    private static void Exercise_NuGet_ProjectManagement_SourceControlUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.SourceControlUtility);
        NuGet.Configuration.ISettings arg1 = default;
        global::NuGet.ProjectManagement.SourceControlUtility.DisableSourceControlMode(arg1);
        NuGet.ProjectManagement.INuGetProjectContext arg2 = default;
        _ = global::NuGet.ProjectManagement.SourceControlUtility.GetSourceControlManager(arg2);
        NuGet.ProjectManagement.INuGetProjectContext arg3 = default;
        _ = global::NuGet.ProjectManagement.SourceControlUtility.IsPackagesFolderBoundToSourceControl(arg3);
        NuGet.Configuration.ISettings arg4 = default;
        _ = global::NuGet.ProjectManagement.SourceControlUtility.IsSourceControlDisabled(arg4);
    }

    private static void Exercise_NuGet_ProjectManagement_StreamUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.StreamUtility);
        System.IO.Stream arg1 = default;
        System.IO.Stream arg2 = default;
        _ = global::NuGet.ProjectManagement.StreamUtility.ContentEquals(arg1, arg2);
        System.IO.Stream arg3 = default;
        _ = global::NuGet.ProjectManagement.StreamUtility.IsBinary(arg3);
        string arg4 = default;
        _ = global::NuGet.ProjectManagement.StreamUtility.StreamFromString(arg4);
        string arg5 = default;
        System.Text.Encoding arg6 = default;
        _ = global::NuGet.ProjectManagement.StreamUtility.StreamFromString(arg5, arg6);
    }

    private static void Exercise_NuGet_ProjectManagement_XdtTransformer()
    {
        _ = typeof(global::NuGet.ProjectManagement.XdtTransformer);
        global::NuGet.ProjectManagement.XdtTransformer value = default;
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg1 = default;
        string arg2 = default;
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.InternalZipFileInfo> arg3 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg4 = default;
        System.Threading.CancellationToken arg5 = default;
        _ = value.RevertFileAsync(arg1, arg2, arg3, arg4, arg5);
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg6 = default;
        string arg7 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg8 = default;
        System.Threading.CancellationToken arg9 = default;
        _ = value.TransformFileAsync(arg6, arg7, arg8, arg9);
        _ = new global::NuGet.ProjectManagement.XdtTransformer();
    }

    private static void Exercise_NuGet_ProjectManagement_XElementExtensions()
    {
        _ = typeof(global::NuGet.ProjectManagement.XElementExtensions);
        System.Xml.Linq.XContainer arg1 = default;
        System.Xml.Linq.XContainer arg2 = default;
        global::NuGet.ProjectManagement.XElementExtensions.AddIndented(arg1, arg2);
        System.Collections.Generic.IEnumerable<System.Xml.Linq.XContainer> arg3 = default;
        string arg4 = default;
        _ = global::NuGet.ProjectManagement.XElementExtensions.ElementsNoNamespace(arg3, arg4);
        System.Xml.Linq.XContainer arg5 = default;
        string arg6 = default;
        _ = global::NuGet.ProjectManagement.XElementExtensions.ElementsNoNamespace(arg5, arg6);
        System.Xml.Linq.XElement arg7 = default;
        System.Xml.Linq.XElement arg8 = default;
        _ = global::NuGet.ProjectManagement.XElementExtensions.Except(arg7, arg8);
        System.Xml.Linq.XElement arg9 = default;
        string arg10 = default;
        string arg11 = default;
        _ = global::NuGet.ProjectManagement.XElementExtensions.GetOptionalAttributeValue(arg9, arg10, arg11);
        System.Xml.Linq.XContainer arg12 = default;
        string arg13 = default;
        string arg14 = default;
        _ = global::NuGet.ProjectManagement.XElementExtensions.GetOptionalElementValue(arg12, arg13, arg14);
        System.Xml.Linq.XElement arg15 = default;
        System.Xml.Linq.XElement arg16 = default;
        _ = global::NuGet.ProjectManagement.XElementExtensions.MergeWith(arg15, arg16);
        System.Xml.Linq.XElement arg17 = default;
        System.Xml.Linq.XElement arg18 = default;
        System.Collections.Generic.IDictionary<System.Xml.Linq.XName, System.Action<System.Xml.Linq.XElement, System.Xml.Linq.XElement>> arg19 = default;
        _ = global::NuGet.ProjectManagement.XElementExtensions.MergeWith(arg17, arg18, arg19);
        System.Xml.Linq.XElement arg20 = default;
        System.Func<System.Xml.Linq.XAttribute, bool> arg21 = default;
        global::NuGet.ProjectManagement.XElementExtensions.RemoveAttributes(arg20, arg21);
        System.Xml.Linq.XNode arg22 = default;
        global::NuGet.ProjectManagement.XElementExtensions.RemoveIndented(arg22);
    }

    private static void Exercise_NuGet_ProjectManagement_XmlTransformer()
    {
        _ = typeof(global::NuGet.ProjectManagement.XmlTransformer);
        global::NuGet.ProjectManagement.XmlTransformer value = default;
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg1 = default;
        string arg2 = default;
        System.Collections.Generic.IEnumerable<NuGet.ProjectManagement.InternalZipFileInfo> arg3 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg4 = default;
        System.Threading.CancellationToken arg5 = default;
        _ = value.RevertFileAsync(arg1, arg2, arg3, arg4, arg5);
        System.Func<System.Threading.Tasks.Task<System.IO.Stream>> arg6 = default;
        string arg7 = default;
        NuGet.ProjectManagement.IMSBuildProjectSystem arg8 = default;
        System.Threading.CancellationToken arg9 = default;
        _ = value.TransformFileAsync(arg6, arg7, arg8, arg9);
        System.Collections.Generic.IDictionary<System.Xml.Linq.XName, System.Action<System.Xml.Linq.XElement, System.Xml.Linq.XElement>> arg10 = default;
        _ = new global::NuGet.ProjectManagement.XmlTransformer(arg10);
    }

    private static void Exercise_NuGet_ProjectManagement_XmlUtility()
    {
        _ = typeof(global::NuGet.ProjectManagement.XmlUtility);
        System.Xml.Linq.XName arg1 = default;
        string arg2 = default;
        string arg3 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg4 = default;
        _ = global::NuGet.ProjectManagement.XmlUtility.CreateDocument(arg1, arg2, arg3, arg4);
        System.Xml.Linq.XName arg5 = default;
        string arg6 = default;
        string arg7 = default;
        NuGet.ProjectManagement.INuGetProjectContext arg8 = default;
        _ = global::NuGet.ProjectManagement.XmlUtility.GetOrCreateDocument(arg5, arg6, arg7, arg8);
    }

    private sealed class DummyExecutionContext : global::NuGet.ProjectManagement.ExecutionContext
    {
        public void SetDirectInstall(global::NuGet.Packaging.Core.PackageIdentity packageIdentity) => DirectInstall = packageIdentity;

        public override global::System.Threading.Tasks.Task OpenFile(string fullPath) => global::System.Threading.Tasks.Task.CompletedTask;
    }

    private sealed class DummyNuGetProject : global::NuGet.ProjectManagement.NuGetProject
    {
        public DummyNuGetProject() { }
        public DummyNuGetProject(global::System.Collections.Generic.Dictionary<string, object> optionalMetadata) : base(optionalMetadata) { }
        public global::System.Collections.Generic.Dictionary<string, object> GetInternalMetadata() => InternalMetadata;
        public void SetProjectServices(global::NuGet.ProjectManagement.INuGetProjectServices projectServices) => ProjectServices = projectServices;
        public void SetProjectStyle(global::NuGet.ProjectModel.ProjectStyle projectStyle) => ProjectStyle = projectStyle;
        public override global::System.Threading.Tasks.Task<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReference>> GetInstalledPackagesAsync(global::System.Threading.CancellationToken token) => global::System.Threading.Tasks.Task.FromResult<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReference>>(global::System.Array.Empty<global::NuGet.Packaging.PackageReference>());
        public override global::System.Threading.Tasks.Task<bool> InstallPackageAsync(global::NuGet.Packaging.Core.PackageIdentity packageIdentity, global::NuGet.Protocol.Core.Types.DownloadResourceResult downloadResourceResult, global::NuGet.ProjectManagement.INuGetProjectContext nuGetProjectContext, global::System.Threading.CancellationToken token) => global::System.Threading.Tasks.Task.FromResult(false);
        public override global::System.Threading.Tasks.Task<bool> UninstallPackageAsync(global::NuGet.Packaging.Core.PackageIdentity packageIdentity, global::NuGet.ProjectManagement.INuGetProjectContext nuGetProjectContext, global::System.Threading.CancellationToken token) => global::System.Threading.Tasks.Task.FromResult(false);
    }

    private sealed class DummyNuGetProjectAction : global::NuGet.PackageManagement.NuGetProjectAction
    {
        public DummyNuGetProjectAction(global::NuGet.Packaging.Core.PackageIdentity packageIdentity, global::NuGet.PackageManagement.NuGetProjectActionType nuGetProjectActionType, global::NuGet.ProjectManagement.NuGetProject project, global::NuGet.Protocol.Core.Types.SourceRepository sourceRepository)
            : base(packageIdentity, nuGetProjectActionType, project, sourceRepository)
        {
        }

        public DummyNuGetProjectAction(global::NuGet.Packaging.Core.PackageIdentity packageIdentity, global::NuGet.PackageManagement.NuGetProjectActionType nuGetProjectActionType, global::NuGet.ProjectManagement.NuGetProject project, global::NuGet.Protocol.Core.Types.SourceRepository sourceRepository, global::NuGet.Versioning.VersionRange versionRange)
            : base(packageIdentity, nuGetProjectActionType, project, sourceRepository, versionRange)
        {
        }
    }

    private sealed class DummyPackagePreFetcherResult : global::NuGet.PackageManagement.PackagePreFetcherResult
    {
        public DummyPackagePreFetcherResult()
            : base(string.Empty, default)
        {
        }

        public void InvokeDispose(bool disposing) => Dispose(disposing);
    }

    private sealed class DummyPackageRestoreManager : global::NuGet.PackageManagement.PackageRestoreManager
    {
        public DummyPackageRestoreManager()
            : base(default, default, default)
        {
        }

        public void InvokeClearMissingEventForSolution() => ClearMissingEventForSolution();
    }

    private sealed class DummyBuildIntegratedNuGetProject : global::NuGet.ProjectManagement.Projects.BuildIntegratedNuGetProject
    {
        public override string MSBuildProjectPath => string.Empty;
        public override string ProjectName => string.Empty;
        public override global::System.Threading.Tasks.Task AddFileToProjectAsync(string filePath) => global::System.Threading.Tasks.Task.CompletedTask;
        public override global::System.Threading.Tasks.Task<string> GetAssetsFilePathAsync() => global::System.Threading.Tasks.Task.FromResult(string.Empty);
        public override global::System.Threading.Tasks.Task<string> GetAssetsFilePathOrNullAsync() => global::System.Threading.Tasks.Task.FromResult(string.Empty);
        public override global::System.Threading.Tasks.Task<string> GetCacheFilePathAsync() => global::System.Threading.Tasks.Task.FromResult(string.Empty);
        public override global::System.Threading.Tasks.Task<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReference>> GetInstalledPackagesAsync(global::System.Threading.CancellationToken token) => global::System.Threading.Tasks.Task.FromResult<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReference>>(global::System.Array.Empty<global::NuGet.Packaging.PackageReference>());
        public override global::System.Threading.Tasks.Task<global::System.Collections.Generic.IReadOnlyList<global::NuGet.ProjectModel.PackageSpec>> GetPackageSpecsAsync(global::NuGet.ProjectManagement.DependencyGraphCacheContext context) => global::System.Threading.Tasks.Task.FromResult<global::System.Collections.Generic.IReadOnlyList<global::NuGet.ProjectModel.PackageSpec>>(global::System.Array.Empty<global::NuGet.ProjectModel.PackageSpec>());
        public override global::System.Threading.Tasks.Task<(global::System.Collections.Generic.IReadOnlyList<global::NuGet.ProjectModel.PackageSpec> dgSpecs, global::System.Collections.Generic.IReadOnlyList<global::NuGet.ProjectModel.IAssetsLogMessage> additionalMessages)> GetPackageSpecsAndAdditionalMessagesAsync(global::NuGet.ProjectManagement.DependencyGraphCacheContext context) => global::System.Threading.Tasks.Task.FromResult<(global::System.Collections.Generic.IReadOnlyList<global::NuGet.ProjectModel.PackageSpec>, global::System.Collections.Generic.IReadOnlyList<global::NuGet.ProjectModel.IAssetsLogMessage>)>((global::System.Array.Empty<global::NuGet.ProjectModel.PackageSpec>(), global::System.Array.Empty<global::NuGet.ProjectModel.IAssetsLogMessage>()));
        public override global::System.Threading.Tasks.Task<bool> InstallPackageAsync(string packageId, global::NuGet.Versioning.VersionRange range, global::NuGet.ProjectManagement.INuGetProjectContext nuGetProjectContext, global::NuGet.ProjectManagement.BuildIntegratedInstallationContext installationContext, global::System.Threading.CancellationToken token) => global::System.Threading.Tasks.Task.FromResult(false);
        public override global::System.Threading.Tasks.Task<bool> UninstallPackageAsync(global::NuGet.Packaging.Core.PackageIdentity packageIdentity, global::NuGet.ProjectManagement.INuGetProjectContext nuGetProjectContext, global::System.Threading.CancellationToken token) => global::System.Threading.Tasks.Task.FromResult(false);
        public override global::System.Threading.Tasks.Task<bool> UninstallPackageAsync(string packageId, global::NuGet.ProjectManagement.BuildIntegratedInstallationContext installationContext, global::System.Threading.CancellationToken token) => global::System.Threading.Tasks.Task.FromResult(false);
    }

    private sealed class DummyProjectJsonNuGetProject : global::NuGet.ProjectManagement.Projects.ProjectJsonNuGetProject
    {
        public DummyProjectJsonNuGetProject()
            : base(string.Empty, string.Empty)
        {
        }

        public bool InvokeIsUAPFramework(global::NuGet.Frameworks.NuGetFramework framework) => IsUAPFramework(framework);
        public global::System.Threading.Tasks.Task<string> InvokeGetMSBuildProjectExtensionsPathAsync() => GetMSBuildProjectExtensionsPathAsync();
        public global::System.Threading.Tasks.Task InvokeUpdateInternalTargetFrameworkAsync() => UpdateInternalTargetFrameworkAsync();
    }

    private sealed class DummySourceControlManager : global::NuGet.ProjectManagement.SourceControlManager
    {
        public DummySourceControlManager(global::NuGet.Configuration.ISettings settings) : base(settings) { }
        public global::NuGet.Configuration.ISettings GetSettings() => Settings;
        public void SetSettings(global::NuGet.Configuration.ISettings settings) => Settings = settings;
        public override global::System.IO.Stream CreateFile(string fullPath, global::NuGet.ProjectManagement.INuGetProjectContext nuGetProjectContext) => global::System.IO.Stream.Null;
        public override void PendAddFiles(global::System.Collections.Generic.IEnumerable<string> fullPaths, string root, global::NuGet.ProjectManagement.INuGetProjectContext nuGetProjectContext) { }
        public override void PendDeleteFiles(global::System.Collections.Generic.IEnumerable<string> fullPaths, string root, global::NuGet.ProjectManagement.INuGetProjectContext nuGetProjectContext) { }
    }
}
