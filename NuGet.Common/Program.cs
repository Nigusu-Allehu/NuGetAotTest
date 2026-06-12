// Copyright (c) .NET Foundation. All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.
#pragma warning disable
using System;
using System.Threading.Tasks;
using NuGet.Common;

await AotExerciser.RunAsync();

internal static class AotExerciser
{
    private static bool ShouldRunDangerousApis => Environment.GetEnvironmentVariable("NUGET_COMMON_AOT_RUN_DANGEROUS") == "1";

    public static async Task RunAsync()
    {
        await ExerciseNuGetCommonActivityCorrelationIdAsync();
        await ExerciseNuGetCommonAggregateEnumerableAsyncOfStringAsync();
        await ExerciseNuGetCommonAggregateEnumeratorAsyncOfStringAsync();
        await ExerciseNuGetCommonAsyncLazyAsync();
        await ExerciseNuGetCommonAsyncLazyOfStringAsync();
        await ExerciseNuGetCommonAuthTypeFilteredCredentialsAsync();
        await ExerciseNuGetCommonClientVersionUtilityAsync();
        await ExerciseNuGetCommonCommandLineArgumentCombinationExceptionAsync();
        await ExerciseNuGetCommonComparisonUtilityAsync();
        await ExerciseNuGetCommonConcurrencyUtilitiesAsync();
        await ExerciseNuGetCommonCryptoHashProviderAsync();
        await ExerciseNuGetCommonCryptoHashUtilityAsync();
        await ExerciseNuGetCommonCultureUtilityAsync();
        await ExerciseNuGetCommonDatetimeUtilityAsync();
        await ExerciseNuGetCommonEnvironmentVariableWrapperAsync();
        await ExerciseNuGetCommonExceptionLoggerAsync();
        await ExerciseNuGetCommonExceptionUtilitiesAsync();
        await ExerciseNuGetCommonFileUtilityAsync();
        await ExerciseNuGetCommonHashAlgorithmNameAsync();
        await ExerciseNuGetCommonICollectorLoggerAsync();
        await ExerciseNuGetCommonIEnumerableAsyncOfStringAsync();
        await ExerciseNuGetCommonIEnumeratorAsyncOfStringAsync();
        await ExerciseNuGetCommonIEnvironmentVariableReaderAsync();
        await ExerciseNuGetCommonILogFileContextAsync();
        await ExerciseNuGetCommonILogMessageAsync();
        await ExerciseNuGetCommonILogMessageExceptionAsync();
        await ExerciseNuGetCommonILoggerAsync();
        await ExerciseNuGetCommonINuGetLogMessageAsync();
        await ExerciseNuGetCommonINuGetPathContextAsync();
        await ExerciseNuGetCommonINuGetTelemetryServiceAsync();
        await ExerciseNuGetCommonIPackLogMessageAsync();
        await ExerciseNuGetCommonIRestoreLogMessageAsync();
        await ExerciseNuGetCommonITelemetrySessionAsync();
        await ExerciseNuGetCommonLegacyLoggerAdapterAsync();
        await ExerciseNuGetCommonLocalResourceUtilsAsync();
        await ExerciseNuGetCommonLogLevelAsync();
        await ExerciseNuGetCommonLogMessageAsync();
        await ExerciseNuGetCommonLogMessagePropertiesAsync();
        await ExerciseNuGetCommonLoggerBaseAsync();
        await ExerciseNuGetCommonLoggingExtensionsAsync();
        await ExerciseNuGetCommonMSBuildStringUtilityAsync();
        await ExerciseNuGetCommonMigrationsMigrationRunnerAsync();
        await ExerciseNuGetCommonNetworkProtocolUtilityAsync();
        await ExerciseNuGetCommonNuGetEnvironmentAsync();
        await ExerciseNuGetCommonNuGetFolderPathAsync();
        await ExerciseNuGetCommonNuGetLogCodeAsync();
        await ExerciseNuGetCommonNuGetOperationStatusAsync();
        await ExerciseNuGetCommonNullLoggerAsync();
        await ExerciseNuGetCommonPackagingLogMessageAsync();
        await ExerciseNuGetCommonPathResolverAsync();
        await ExerciseNuGetCommonPathResolverSearchPathResultAsync();
        await ExerciseNuGetCommonPathUtilityAsync();
        await ExerciseNuGetCommonPathValidatorAsync();
        await ExerciseNuGetCommonPreprocessorAsync();
        await ExerciseNuGetCommonProjectJsonPathUtilitiesAsync();
        await ExerciseNuGetCommonRestoreLogMessageAsync();
        await ExerciseNuGetCommonRevocationModeAsync();
        await ExerciseNuGetCommonRuntimeEnvironmentHelperAsync();
        await ExerciseNuGetCommonSignatureAlgorithmNameAsync();
        await ExerciseNuGetCommonSignatureValidationModeAsync();
        await ExerciseNuGetCommonTelemetryActivityAsync();
        await ExerciseNuGetCommonTelemetryEventAsync();
        await ExerciseNuGetCommonTelemetryServiceUtilityAsync();
        await ExerciseNuGetCommonTokenAsync();
        await ExerciseNuGetCommonTokenCategoryAsync();
        await ExerciseNuGetCommonTokenizerAsync();
        await ExerciseNuGetCommonUriUtilityAsync();
        await ExerciseNuGetCommonWarningLevelAsync();
    }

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

    private static async Task TryAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch
        {
        }
    }

    private static void Consume<T>(T value)
    {
        _ = value;
    }

    private static async Task ExerciseNuGetCommonActivityCorrelationIdAsync()
    {
        Consume(typeof(NuGet.Common.ActivityCorrelationId));
        Try(() => NuGet.Common.ActivityCorrelationId.Clear());
        Try(() => Consume(NuGet.Common.ActivityCorrelationId.Current));
        Try(() => NuGet.Common.ActivityCorrelationId.StartNew());
    }

    private static async Task ExerciseNuGetCommonAggregateEnumerableAsyncOfStringAsync()
    {
        Consume(typeof(NuGet.Common.AggregateEnumerableAsync<string>));
        NuGet.Common.AggregateEnumerableAsync<string> instance = default!;
        Try(() => Consume(new NuGet.Common.AggregateEnumerableAsync<string>(default!, default!, default!)));
        Try(() => Consume(instance.GetEnumeratorAsync()));
    }

    private static async Task ExerciseNuGetCommonAggregateEnumeratorAsyncOfStringAsync()
    {
        Consume(typeof(NuGet.Common.AggregateEnumeratorAsync<string>));
        NuGet.Common.AggregateEnumeratorAsync<string> instance = default!;
        Try(() => Consume(new NuGet.Common.AggregateEnumeratorAsync<string>(default!, default!, default!)));
        Try(() => Consume(instance.Current));
        await TryAsync(async () => Consume(await instance.MoveNextAsync()));
    }

    private static async Task ExerciseNuGetCommonAsyncLazyAsync()
    {
        Consume(typeof(NuGet.Common.AsyncLazy));
        Try(() => Consume(NuGet.Common.AsyncLazy.New<string>((Func<Task<string>>)default!)));
        Try(() => Consume(NuGet.Common.AsyncLazy.New<string>((Func<string>)default!)));
        Try(() => Consume(NuGet.Common.AsyncLazy.New<string>((Lazy<Task<string>>)default!)));
        Try(() => Consume(NuGet.Common.AsyncLazy.New<string>((string)default!)));
    }

    private static async Task ExerciseNuGetCommonAsyncLazyOfStringAsync()
    {
        Consume(typeof(NuGet.Common.AsyncLazy<string>));
        NuGet.Common.AsyncLazy<string> instance = default!;
        Try(() => Consume(new NuGet.Common.AsyncLazy<string>((Func<Task<string>>)default!)));
        Try(() => Consume(new NuGet.Common.AsyncLazy<string>((Lazy<Task<string>>)default!)));
        Try(() => Consume(instance.GetAwaiter()));
        Try(() => Consume((System.Lazy<System.Threading.Tasks.Task<string>>)instance));
    }

    private static async Task ExerciseNuGetCommonAuthTypeFilteredCredentialsAsync()
    {
        Consume(typeof(NuGet.Common.AuthTypeFilteredCredentials));
        NuGet.Common.AuthTypeFilteredCredentials instance = default!;
        Try(() => Consume(new NuGet.Common.AuthTypeFilteredCredentials(default!, default!)));
        Try(() => Consume(instance.AuthTypes));
        Try(() => Consume(instance.GetCredential(default!, default!)));
        Try(() => Consume(instance.InnerCredential));
    }

    private static async Task ExerciseNuGetCommonClientVersionUtilityAsync()
    {
        Consume(typeof(NuGet.Common.ClientVersionUtility));
        Try(() => Consume(NuGet.Common.ClientVersionUtility.GetNuGetAssemblyVersion()));
    }

    private static async Task ExerciseNuGetCommonCommandLineArgumentCombinationExceptionAsync()
    {
        Consume(typeof(NuGet.Common.CommandLineArgumentCombinationException));
        NuGet.Common.CommandLineArgumentCombinationException instance = default!;
        Try(() => Consume(new NuGet.Common.CommandLineArgumentCombinationException(default!)));
        Try(() => Consume(instance.AsLogMessage()));
    }

    private static async Task ExerciseNuGetCommonComparisonUtilityAsync()
    {
        Consume(typeof(NuGet.Common.ComparisonUtility));
        Try(() => Consume(NuGet.Common.ComparisonUtility.FrameworkReferenceNameComparer));
    }

    private static async Task ExerciseNuGetCommonConcurrencyUtilitiesAsync()
    {
        Consume(typeof(NuGet.Common.ConcurrencyUtilities));
        Try(() => NuGet.Common.ConcurrencyUtilities.ExecuteWithFileLocked(default!, default!));
        await TryAsync(async () => Consume(await NuGet.Common.ConcurrencyUtilities.ExecuteWithFileLockedAsync<string>(default!, default!, default!)));
    }

    private static async Task ExerciseNuGetCommonCryptoHashProviderAsync()
    {
        Consume(typeof(NuGet.Common.CryptoHashProvider));
        NuGet.Common.CryptoHashProvider instance = default!;
        Try(() => Consume(instance.CalculateHash((System.IO.Stream)default!)));
        Try(() => Consume(instance.CalculateHash((byte[])default!)));
        Try(() => Consume(new NuGet.Common.CryptoHashProvider()));
        Try(() => Consume(new NuGet.Common.CryptoHashProvider(default!)));
        Try(() => Consume(instance.VerifyHash(default!, default!)));
    }

    private static async Task ExerciseNuGetCommonCryptoHashUtilityAsync()
    {
        Consume(typeof(NuGet.Common.CryptoHashUtility));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ComputeHash((NuGet.Common.HashAlgorithmName)default!, (byte[])default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ComputeHash((System.Security.Cryptography.HashAlgorithm)default!, (System.IO.Stream)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ComputeHash((System.Security.Cryptography.HashAlgorithm)default!, (System.IO.Stream)default!, default)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ComputeHashAsBase64((System.Security.Cryptography.HashAlgorithm)default!, (System.IO.Stream)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ComputeHashAsBase64((System.Security.Cryptography.HashAlgorithm)default!, (System.IO.Stream)default!, default)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ConvertToOid((NuGet.Common.HashAlgorithmName)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ConvertToOidString((NuGet.Common.HashAlgorithmName)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ConvertToOidString((NuGet.Common.SignatureAlgorithmName)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.ConvertToSystemSecurityHashAlgorithmName((NuGet.Common.HashAlgorithmName)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.GetHashAlgorithm((NuGet.Common.HashAlgorithmName)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.GetHashAlgorithm((string)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.GetHashAlgorithmName((string)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.GetHashProvider((NuGet.Common.HashAlgorithmName)default!)));
        Try(() => Consume(NuGet.Common.CryptoHashUtility.OidToHashAlgorithmName((string)default!)));
    }

    private static async Task ExerciseNuGetCommonCultureUtilityAsync()
    {
        Consume(typeof(NuGet.Common.CultureUtility));
        Try(() => NuGet.Common.CultureUtility.DisableLocalization());
    }

    private static async Task ExerciseNuGetCommonDatetimeUtilityAsync()
    {
        Consume(typeof(NuGet.Common.DatetimeUtility));
        Try(() => Consume(NuGet.Common.DatetimeUtility.ToReadableTimeFormat(default!)));
    }

    private static async Task ExerciseNuGetCommonEnvironmentVariableWrapperAsync()
    {
        Consume(typeof(NuGet.Common.EnvironmentVariableWrapper));
        NuGet.Common.EnvironmentVariableWrapper instance = default!;
        Try(() => Consume(new NuGet.Common.EnvironmentVariableWrapper()));
        Try(() => Consume(instance.GetEnvironmentVariable(default!)));
        Try(() => Consume(NuGet.Common.EnvironmentVariableWrapper.Instance));
    }

    private static async Task ExerciseNuGetCommonExceptionLoggerAsync()
    {
        Consume(typeof(NuGet.Common.ExceptionLogger));
        NuGet.Common.ExceptionLogger instance = default!;
        Try(() => Consume(new NuGet.Common.ExceptionLogger(default!)));
        Try(() => Consume(instance.ShowStack));
        Try(() => Consume(NuGet.Common.ExceptionLogger.Instance));
    }

    private static async Task ExerciseNuGetCommonExceptionUtilitiesAsync()
    {
        Consume(typeof(NuGet.Common.ExceptionUtilities));
        Try(() => Consume(NuGet.Common.ExceptionUtilities.DisplayMessage((System.AggregateException)default!)));
        Try(() => Consume(NuGet.Common.ExceptionUtilities.DisplayMessage((System.Exception)default!)));
        Try(() => Consume(NuGet.Common.ExceptionUtilities.DisplayMessage((System.Exception)default!, default)));
        Try(() => Consume(NuGet.Common.ExceptionUtilities.DisplayMessage((System.Reflection.TargetInvocationException)default!)));
        Try(() => NuGet.Common.ExceptionUtilities.LogException(default!, default!));
        Try(() => NuGet.Common.ExceptionUtilities.LogException(default!, default!, default!));
        Try(() => Consume(NuGet.Common.ExceptionUtilities.Unwrap(default!)));
    }

    private static async Task ExerciseNuGetCommonFileUtilityAsync()
    {
        Consume(typeof(NuGet.Common.FileUtility));
        Try(() => NuGet.Common.FileUtility.Delete(default!));
        await TryAsync(() => NuGet.Common.FileUtility.DeleteWithLock(default!));
        Try(() => Consume(NuGet.Common.FileUtility.GetTempFilePath(default!)));
        Try(() => NuGet.Common.FileUtility.Move(default!, default!));
        Try(() => NuGet.Common.FileUtility.Replace((System.Action<string>)default!, (string)default!));
        Try(() => NuGet.Common.FileUtility.Replace((string)default!, (string)default!));
        await TryAsync(() => NuGet.Common.FileUtility.ReplaceAsync(default!, default!));
        await TryAsync(() => NuGet.Common.FileUtility.ReplaceWithLock(default!, default!));
        Try(() => Consume(NuGet.Common.FileUtility.SafeRead<string>(default!, default!)));
        await TryAsync(async () => Consume(await NuGet.Common.FileUtility.SafeReadAsync<string>(default!, default!)));
        Try(() => Consume(NuGet.Common.FileUtility.FileSharePermissions));
        Try(() => Consume(NuGet.Common.FileUtility.MaxTries));
    }

    private static async Task ExerciseNuGetCommonHashAlgorithmNameAsync()
    {
        Consume(typeof(NuGet.Common.HashAlgorithmName));
        Consume(NuGet.Common.HashAlgorithmName.SHA1);
        Consume(NuGet.Common.HashAlgorithmName.SHA256);
        Consume(NuGet.Common.HashAlgorithmName.SHA384);
        Consume(NuGet.Common.HashAlgorithmName.SHA512);
        Consume(NuGet.Common.HashAlgorithmName.Unknown);
    }

    private static async Task ExerciseNuGetCommonICollectorLoggerAsync()
    {
        Consume(typeof(NuGet.Common.ICollectorLogger));
    }

    private static async Task ExerciseNuGetCommonIEnumerableAsyncOfStringAsync()
    {
        Consume(typeof(NuGet.Common.IEnumerableAsync<string>));
    }

    private static async Task ExerciseNuGetCommonIEnumeratorAsyncOfStringAsync()
    {
        Consume(typeof(NuGet.Common.IEnumeratorAsync<string>));
    }

    private static async Task ExerciseNuGetCommonIEnvironmentVariableReaderAsync()
    {
        Consume(typeof(NuGet.Common.IEnvironmentVariableReader));
    }

    private static async Task ExerciseNuGetCommonILogFileContextAsync()
    {
        Consume(typeof(NuGet.Common.ILogFileContext));
    }

    private static async Task ExerciseNuGetCommonILogMessageAsync()
    {
        Consume(typeof(NuGet.Common.ILogMessage));
    }

    private static async Task ExerciseNuGetCommonILogMessageExceptionAsync()
    {
        Consume(typeof(NuGet.Common.ILogMessageException));
    }

    private static async Task ExerciseNuGetCommonILoggerAsync()
    {
        Consume(typeof(NuGet.Common.ILogger));
    }

    private static async Task ExerciseNuGetCommonINuGetLogMessageAsync()
    {
        Consume(typeof(NuGet.Common.INuGetLogMessage));
    }

    private static async Task ExerciseNuGetCommonINuGetPathContextAsync()
    {
        Consume(typeof(NuGet.Common.INuGetPathContext));
    }

    private static async Task ExerciseNuGetCommonINuGetTelemetryServiceAsync()
    {
        Consume(typeof(NuGet.Common.INuGetTelemetryService));
    }

    private static async Task ExerciseNuGetCommonIPackLogMessageAsync()
    {
        Consume(typeof(NuGet.Common.IPackLogMessage));
    }

    private static async Task ExerciseNuGetCommonIRestoreLogMessageAsync()
    {
        Consume(typeof(NuGet.Common.IRestoreLogMessage));
    }

    private static async Task ExerciseNuGetCommonITelemetrySessionAsync()
    {
        Consume(typeof(NuGet.Common.ITelemetrySession));
    }

    private static async Task ExerciseNuGetCommonLegacyLoggerAdapterAsync()
    {
        Consume(typeof(NuGet.Common.LegacyLoggerAdapter));
        NuGet.Common.LegacyLoggerAdapter instance = default!;
        Try(() => Consume(new DummyLegacyLoggerAdapter()));
        Try(() => instance.Log(default!, default!));
        await TryAsync(() => instance.LogAsync(default!, default!));
        Try(() => instance.LogDebug(default!));
        Try(() => instance.LogError(default!));
        Try(() => instance.LogInformation(default!));
        Try(() => instance.LogInformationSummary(default!));
        Try(() => instance.LogMinimal(default!));
        Try(() => instance.LogVerbose(default!));
        Try(() => instance.LogWarning(default!));
        Try(() => instance.Log(default!));
        await TryAsync(() => instance.LogAsync(default!));
    }

    private static async Task ExerciseNuGetCommonLocalResourceUtilsAsync()
    {
        Consume(typeof(NuGet.Common.LocalResourceUtils));
        Try(() => NuGet.Common.LocalResourceUtils.DeleteDirectoryTree(default!, default!));
    }

    private static async Task ExerciseNuGetCommonLogLevelAsync()
    {
        Consume(typeof(NuGet.Common.LogLevel));
        Consume(NuGet.Common.LogLevel.Debug);
        Consume(NuGet.Common.LogLevel.Error);
        Consume(NuGet.Common.LogLevel.Information);
        Consume(NuGet.Common.LogLevel.Minimal);
        Consume(NuGet.Common.LogLevel.Verbose);
        Consume(NuGet.Common.LogLevel.Warning);
    }

    private static async Task ExerciseNuGetCommonLogMessageAsync()
    {
        Consume(typeof(NuGet.Common.LogMessage));
        NuGet.Common.LogMessage instance = default!;
        Try(() => Consume(instance.Code));
        Try(() => instance.Code = default!);
        Try(() => Consume(instance.Level));
        Try(() => instance.Level = default!);
        Try(() => Consume(new NuGet.Common.LogMessage(default!, default!)));
        Try(() => Consume(new NuGet.Common.LogMessage(default!, default!, default!)));
        Try(() => Consume(instance.Message));
        Try(() => instance.Message = default!);
        Try(() => Consume(instance.ProjectPath));
        Try(() => instance.ProjectPath = default!);
        Try(() => Consume(instance.Time));
        Try(() => instance.Time = default!);
        Try(() => Consume(instance.WarningLevel));
        Try(() => instance.WarningLevel = default!);
        Try(() => Consume(instance.ToString()));
        Try(() => Consume(NuGet.Common.LogMessage.Create(default!, default!)));
        Try(() => Consume(NuGet.Common.LogMessage.CreateError(default!, default!)));
        Try(() => Consume(NuGet.Common.LogMessage.CreateWarning(default!, default!)));
    }

    private static async Task ExerciseNuGetCommonLogMessagePropertiesAsync()
    {
        Consume(typeof(NuGet.Common.LogMessageProperties));
        Try(() => Consume(NuGet.Common.LogMessageProperties.CODE));
        Try(() => Consume(NuGet.Common.LogMessageProperties.END_COLUMN_NUMBER));
        Try(() => Consume(NuGet.Common.LogMessageProperties.END_LINE_NUMBER));
        Try(() => Consume(NuGet.Common.LogMessageProperties.FILE_PATH));
        Try(() => Consume(NuGet.Common.LogMessageProperties.LEVEL));
        Try(() => Consume(NuGet.Common.LogMessageProperties.LIBRARY_ID));
        Try(() => Consume(NuGet.Common.LogMessageProperties.MESSAGE));
        Try(() => Consume(NuGet.Common.LogMessageProperties.START_COLUMN_NUMBER));
        Try(() => Consume(NuGet.Common.LogMessageProperties.START_LINE_NUMBER));
        Try(() => Consume(NuGet.Common.LogMessageProperties.TARGET_GRAPHS));
        Try(() => Consume(NuGet.Common.LogMessageProperties.WARNING_LEVEL));
    }

    private static async Task ExerciseNuGetCommonLoggerBaseAsync()
    {
        Consume(typeof(NuGet.Common.LoggerBase));
        NuGet.Common.LoggerBase instance = default!;
        Try(() => Consume(new DummyLogger()));
        Try(() => Consume(new DummyLogger(default!)));
        Try(() => Consume(instance.VerbosityLevel));
        Try(() => instance.VerbosityLevel = default!);
        Try(() => instance.Log(default!));
        await TryAsync(() => instance.LogAsync(default!));
        Try(() => Consume(new DummyLogger().CallCollectMessage(default!)));
        Try(() => Consume(new DummyLogger().CallDisplayMessage(default!)));
        Try(() => instance.Log(default!, default!));
        await TryAsync(() => instance.LogAsync(default!, default!));
        Try(() => instance.LogDebug(default!));
        Try(() => instance.LogError(default!));
        Try(() => instance.LogInformation(default!));
        Try(() => instance.LogInformationSummary(default!));
        Try(() => instance.LogMinimal(default!));
        Try(() => instance.LogVerbose(default!));
        Try(() => instance.LogWarning(default!));
    }

    private static async Task ExerciseNuGetCommonLoggingExtensionsAsync()
    {
        Consume(typeof(NuGet.Common.LoggingExtensions));
        Try(() => Consume(NuGet.Common.LoggingExtensions.FormatWithCode(default!)));
        Try(() => Consume(NuGet.Common.LoggingExtensions.GetName(default!)));
        string? valueOut0 = default!;
        Try(() => Consume(NuGet.Common.LoggingExtensions.TryGetName(default!, out valueOut0)));
    }

    private static async Task ExerciseNuGetCommonMSBuildStringUtilityAsync()
    {
        Consume(typeof(NuGet.Common.MSBuildStringUtility));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.Convert(default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.GetBooleanOrNull(default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.GetNuGetLogCodes(default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.IsTrue(default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.IsTrueOrEmpty(default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.Split(default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.Split(default!, default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.TrimAndExcludeNullOrEmpty(default!)));
        Try(() => Consume(NuGet.Common.MSBuildStringUtility.TrimAndGetNullForEmpty(default!)));
    }

    private static async Task ExerciseNuGetCommonMigrationsMigrationRunnerAsync()
    {
        Consume(typeof(NuGet.Common.Migrations.MigrationRunner));
        if (ShouldRunDangerousApis) { Try(() => NuGet.Common.Migrations.MigrationRunner.Run()); }
    }

    private static async Task ExerciseNuGetCommonNetworkProtocolUtilityAsync()
    {
        Consume(typeof(NuGet.Common.NetworkProtocolUtility));
        Try(() => NuGet.Common.NetworkProtocolUtility.SetConnectionLimit());
    }

    private static async Task ExerciseNuGetCommonNuGetEnvironmentAsync()
    {
        Consume(typeof(NuGet.Common.NuGetEnvironment));
        Try(() => Consume(NuGet.Common.NuGetEnvironment.GetDotNetLocation()));
        Try(() => Consume(NuGet.Common.NuGetEnvironment.GetFolderPath(default!)));
    }

    private static async Task ExerciseNuGetCommonNuGetFolderPathAsync()
    {
        Consume(typeof(NuGet.Common.NuGetFolderPath));
        Consume(NuGet.Common.NuGetFolderPath.DefaultMsBuildPath);
        Consume(NuGet.Common.NuGetFolderPath.HttpCacheDirectory);
        Consume(NuGet.Common.NuGetFolderPath.MachineWideConfigDirectory);
        Consume(NuGet.Common.NuGetFolderPath.MachineWideSettingsBaseDirectory);
        Consume(NuGet.Common.NuGetFolderPath.NuGetHome);
        Consume(NuGet.Common.NuGetFolderPath.NuGetPluginsCacheDirectory);
        Consume(NuGet.Common.NuGetFolderPath.Temp);
        Consume(NuGet.Common.NuGetFolderPath.UserSettingsDirectory);
    }

    private static async Task ExerciseNuGetCommonNuGetLogCodeAsync()
    {
        Consume(typeof(NuGet.Common.NuGetLogCode));
        Consume(NuGet.Common.NuGetLogCode.NU1000);
        Consume(NuGet.Common.NuGetLogCode.NU1001);
        Consume(NuGet.Common.NuGetLogCode.NU1002);
        Consume(NuGet.Common.NuGetLogCode.NU1003);
        Consume(NuGet.Common.NuGetLogCode.NU1004);
        Consume(NuGet.Common.NuGetLogCode.NU1005);
        Consume(NuGet.Common.NuGetLogCode.NU1006);
        Consume(NuGet.Common.NuGetLogCode.NU1007);
        Consume(NuGet.Common.NuGetLogCode.NU1008);
        Consume(NuGet.Common.NuGetLogCode.NU1009);
        Consume(NuGet.Common.NuGetLogCode.NU1010);
        Consume(NuGet.Common.NuGetLogCode.NU1011);
        Consume(NuGet.Common.NuGetLogCode.NU1012);
        Consume(NuGet.Common.NuGetLogCode.NU1013);
        Consume(NuGet.Common.NuGetLogCode.NU1014);
        Consume(NuGet.Common.NuGetLogCode.NU1015);
        Consume(NuGet.Common.NuGetLogCode.NU1016);
        Consume(NuGet.Common.NuGetLogCode.NU1017);
        Consume(NuGet.Common.NuGetLogCode.NU1018);
        Consume(NuGet.Common.NuGetLogCode.NU1019);
        Consume(NuGet.Common.NuGetLogCode.NU1100);
        Consume(NuGet.Common.NuGetLogCode.NU1101);
        Consume(NuGet.Common.NuGetLogCode.NU1102);
        Consume(NuGet.Common.NuGetLogCode.NU1103);
        Consume(NuGet.Common.NuGetLogCode.NU1104);
        Consume(NuGet.Common.NuGetLogCode.NU1105);
        Consume(NuGet.Common.NuGetLogCode.NU1106);
        Consume(NuGet.Common.NuGetLogCode.NU1107);
        Consume(NuGet.Common.NuGetLogCode.NU1108);
        Consume(NuGet.Common.NuGetLogCode.NU1109);
        Consume(NuGet.Common.NuGetLogCode.NU1110);
        Consume(NuGet.Common.NuGetLogCode.NU1201);
        Consume(NuGet.Common.NuGetLogCode.NU1202);
        Consume(NuGet.Common.NuGetLogCode.NU1203);
        Consume(NuGet.Common.NuGetLogCode.NU1204);
        Consume(NuGet.Common.NuGetLogCode.NU1211);
        Consume(NuGet.Common.NuGetLogCode.NU1212);
        Consume(NuGet.Common.NuGetLogCode.NU1213);
        Consume(NuGet.Common.NuGetLogCode.NU1301);
        Consume(NuGet.Common.NuGetLogCode.NU1302);
        Consume(NuGet.Common.NuGetLogCode.NU1401);
        Consume(NuGet.Common.NuGetLogCode.NU1402);
        Consume(NuGet.Common.NuGetLogCode.NU1403);
        Consume(NuGet.Common.NuGetLogCode.NU1410);
        Consume(NuGet.Common.NuGetLogCode.NU1500);
        Consume(NuGet.Common.NuGetLogCode.NU1501);
        Consume(NuGet.Common.NuGetLogCode.NU1502);
        Consume(NuGet.Common.NuGetLogCode.NU1503);
        Consume(NuGet.Common.NuGetLogCode.NU1504);
        Consume(NuGet.Common.NuGetLogCode.NU1505);
        Consume(NuGet.Common.NuGetLogCode.NU1506);
        Consume(NuGet.Common.NuGetLogCode.NU1507);
        Consume(NuGet.Common.NuGetLogCode.NU1508);
        Consume(NuGet.Common.NuGetLogCode.NU1509);
        Consume(NuGet.Common.NuGetLogCode.NU1510);
        Consume(NuGet.Common.NuGetLogCode.NU1511);
        Consume(NuGet.Common.NuGetLogCode.NU1601);
        Consume(NuGet.Common.NuGetLogCode.NU1602);
        Consume(NuGet.Common.NuGetLogCode.NU1603);
        Consume(NuGet.Common.NuGetLogCode.NU1604);
        Consume(NuGet.Common.NuGetLogCode.NU1605);
        Consume(NuGet.Common.NuGetLogCode.NU1608);
        Consume(NuGet.Common.NuGetLogCode.NU1701);
        Consume(NuGet.Common.NuGetLogCode.NU1702);
        Consume(NuGet.Common.NuGetLogCode.NU1703);
        Consume(NuGet.Common.NuGetLogCode.NU1801);
        Consume(NuGet.Common.NuGetLogCode.NU1802);
        Consume(NuGet.Common.NuGetLogCode.NU1803);
        Consume(NuGet.Common.NuGetLogCode.NU1900);
        Consume(NuGet.Common.NuGetLogCode.NU1901);
        Consume(NuGet.Common.NuGetLogCode.NU1902);
        Consume(NuGet.Common.NuGetLogCode.NU1903);
        Consume(NuGet.Common.NuGetLogCode.NU1904);
        Consume(NuGet.Common.NuGetLogCode.NU1905);
        Consume(NuGet.Common.NuGetLogCode.NU3000);
        Consume(NuGet.Common.NuGetLogCode.NU3001);
        Consume(NuGet.Common.NuGetLogCode.NU3002);
        Consume(NuGet.Common.NuGetLogCode.NU3003);
        Consume(NuGet.Common.NuGetLogCode.NU3004);
        Consume(NuGet.Common.NuGetLogCode.NU3005);
        Consume(NuGet.Common.NuGetLogCode.NU3006);
        Consume(NuGet.Common.NuGetLogCode.NU3007);
        Consume(NuGet.Common.NuGetLogCode.NU3008);
        Consume(NuGet.Common.NuGetLogCode.NU3009);
        Consume(NuGet.Common.NuGetLogCode.NU3010);
        Consume(NuGet.Common.NuGetLogCode.NU3011);
        Consume(NuGet.Common.NuGetLogCode.NU3012);
        Consume(NuGet.Common.NuGetLogCode.NU3013);
        Consume(NuGet.Common.NuGetLogCode.NU3014);
        Consume(NuGet.Common.NuGetLogCode.NU3015);
        Consume(NuGet.Common.NuGetLogCode.NU3016);
        Consume(NuGet.Common.NuGetLogCode.NU3017);
        Consume(NuGet.Common.NuGetLogCode.NU3018);
        Consume(NuGet.Common.NuGetLogCode.NU3019);
        Consume(NuGet.Common.NuGetLogCode.NU3020);
        Consume(NuGet.Common.NuGetLogCode.NU3021);
        Consume(NuGet.Common.NuGetLogCode.NU3022);
        Consume(NuGet.Common.NuGetLogCode.NU3023);
        Consume(NuGet.Common.NuGetLogCode.NU3024);
        Consume(NuGet.Common.NuGetLogCode.NU3025);
        Consume(NuGet.Common.NuGetLogCode.NU3026);
        Consume(NuGet.Common.NuGetLogCode.NU3027);
        Consume(NuGet.Common.NuGetLogCode.NU3028);
        Consume(NuGet.Common.NuGetLogCode.NU3029);
        Consume(NuGet.Common.NuGetLogCode.NU3030);
        Consume(NuGet.Common.NuGetLogCode.NU3031);
        Consume(NuGet.Common.NuGetLogCode.NU3032);
        Consume(NuGet.Common.NuGetLogCode.NU3033);
        Consume(NuGet.Common.NuGetLogCode.NU3034);
        Consume(NuGet.Common.NuGetLogCode.NU3035);
        Consume(NuGet.Common.NuGetLogCode.NU3036);
        Consume(NuGet.Common.NuGetLogCode.NU3037);
        Consume(NuGet.Common.NuGetLogCode.NU3038);
        Consume(NuGet.Common.NuGetLogCode.NU3039);
        Consume(NuGet.Common.NuGetLogCode.NU3040);
        Consume(NuGet.Common.NuGetLogCode.NU3041);
        Consume(NuGet.Common.NuGetLogCode.NU3042);
        Consume(NuGet.Common.NuGetLogCode.NU3043);
        Consume(NuGet.Common.NuGetLogCode.NU5000);
        Consume(NuGet.Common.NuGetLogCode.NU5001);
        Consume(NuGet.Common.NuGetLogCode.NU5002);
        Consume(NuGet.Common.NuGetLogCode.NU5003);
        Consume(NuGet.Common.NuGetLogCode.NU5004);
        Consume(NuGet.Common.NuGetLogCode.NU5005);
        Consume(NuGet.Common.NuGetLogCode.NU5007);
        Consume(NuGet.Common.NuGetLogCode.NU5008);
        Consume(NuGet.Common.NuGetLogCode.NU5009);
        Consume(NuGet.Common.NuGetLogCode.NU5010);
        Consume(NuGet.Common.NuGetLogCode.NU5011);
        Consume(NuGet.Common.NuGetLogCode.NU5012);
        Consume(NuGet.Common.NuGetLogCode.NU5013);
        Consume(NuGet.Common.NuGetLogCode.NU5014);
        Consume(NuGet.Common.NuGetLogCode.NU5015);
        Consume(NuGet.Common.NuGetLogCode.NU5016);
        Consume(NuGet.Common.NuGetLogCode.NU5017);
        Consume(NuGet.Common.NuGetLogCode.NU5018);
        Consume(NuGet.Common.NuGetLogCode.NU5019);
        Consume(NuGet.Common.NuGetLogCode.NU5020);
        Consume(NuGet.Common.NuGetLogCode.NU5021);
        Consume(NuGet.Common.NuGetLogCode.NU5022);
        Consume(NuGet.Common.NuGetLogCode.NU5023);
        Consume(NuGet.Common.NuGetLogCode.NU5024);
        Consume(NuGet.Common.NuGetLogCode.NU5025);
        Consume(NuGet.Common.NuGetLogCode.NU5026);
        Consume(NuGet.Common.NuGetLogCode.NU5027);
        Consume(NuGet.Common.NuGetLogCode.NU5028);
        Consume(NuGet.Common.NuGetLogCode.NU5029);
        Consume(NuGet.Common.NuGetLogCode.NU5030);
        Consume(NuGet.Common.NuGetLogCode.NU5031);
        Consume(NuGet.Common.NuGetLogCode.NU5032);
        Consume(NuGet.Common.NuGetLogCode.NU5033);
        Consume(NuGet.Common.NuGetLogCode.NU5034);
        Consume(NuGet.Common.NuGetLogCode.NU5035);
        Consume(NuGet.Common.NuGetLogCode.NU5036);
        Consume(NuGet.Common.NuGetLogCode.NU5037);
        Consume(NuGet.Common.NuGetLogCode.NU5038);
        Consume(NuGet.Common.NuGetLogCode.NU5039);
        Consume(NuGet.Common.NuGetLogCode.NU5040);
        Consume(NuGet.Common.NuGetLogCode.NU5041);
        Consume(NuGet.Common.NuGetLogCode.NU5042);
        Consume(NuGet.Common.NuGetLogCode.NU5045);
        Consume(NuGet.Common.NuGetLogCode.NU5046);
        Consume(NuGet.Common.NuGetLogCode.NU5047);
        Consume(NuGet.Common.NuGetLogCode.NU5048);
        Consume(NuGet.Common.NuGetLogCode.NU5049);
        Consume(NuGet.Common.NuGetLogCode.NU5050);
        Consume(NuGet.Common.NuGetLogCode.NU5051);
        Consume(NuGet.Common.NuGetLogCode.NU5100);
        Consume(NuGet.Common.NuGetLogCode.NU5101);
        Consume(NuGet.Common.NuGetLogCode.NU5102);
        Consume(NuGet.Common.NuGetLogCode.NU5103);
        Consume(NuGet.Common.NuGetLogCode.NU5104);
        Consume(NuGet.Common.NuGetLogCode.NU5105);
        Consume(NuGet.Common.NuGetLogCode.NU5106);
        Consume(NuGet.Common.NuGetLogCode.NU5107);
        Consume(NuGet.Common.NuGetLogCode.NU5108);
        Consume(NuGet.Common.NuGetLogCode.NU5109);
        Consume(NuGet.Common.NuGetLogCode.NU5110);
        Consume(NuGet.Common.NuGetLogCode.NU5111);
        Consume(NuGet.Common.NuGetLogCode.NU5112);
        Consume(NuGet.Common.NuGetLogCode.NU5114);
        Consume(NuGet.Common.NuGetLogCode.NU5115);
        Consume(NuGet.Common.NuGetLogCode.NU5116);
        Consume(NuGet.Common.NuGetLogCode.NU5117);
        Consume(NuGet.Common.NuGetLogCode.NU5118);
        Consume(NuGet.Common.NuGetLogCode.NU5119);
        Consume(NuGet.Common.NuGetLogCode.NU5120);
        Consume(NuGet.Common.NuGetLogCode.NU5121);
        Consume(NuGet.Common.NuGetLogCode.NU5122);
        Consume(NuGet.Common.NuGetLogCode.NU5123);
        Consume(NuGet.Common.NuGetLogCode.NU5124);
        Consume(NuGet.Common.NuGetLogCode.NU5125);
        Consume(NuGet.Common.NuGetLogCode.NU5126);
        Consume(NuGet.Common.NuGetLogCode.NU5127);
        Consume(NuGet.Common.NuGetLogCode.NU5128);
        Consume(NuGet.Common.NuGetLogCode.NU5129);
        Consume(NuGet.Common.NuGetLogCode.NU5130);
        Consume(NuGet.Common.NuGetLogCode.NU5131);
        Consume(NuGet.Common.NuGetLogCode.NU5132);
        Consume(NuGet.Common.NuGetLogCode.NU5133);
        Consume(NuGet.Common.NuGetLogCode.NU5500);
        Consume(NuGet.Common.NuGetLogCode.NU5501);
        Consume(NuGet.Common.NuGetLogCode.Undefined);
    }

    private static async Task ExerciseNuGetCommonNuGetOperationStatusAsync()
    {
        Consume(typeof(NuGet.Common.NuGetOperationStatus));
        Consume(NuGet.Common.NuGetOperationStatus.Cancelled);
        Consume(NuGet.Common.NuGetOperationStatus.Failed);
        Consume(NuGet.Common.NuGetOperationStatus.NoOp);
        Consume(NuGet.Common.NuGetOperationStatus.Succeeded);
    }

    private static async Task ExerciseNuGetCommonNullLoggerAsync()
    {
        Consume(typeof(NuGet.Common.NullLogger));
        NuGet.Common.NullLogger instance = default!;
        Try(() => Consume(new NuGet.Common.NullLogger()));
        Try(() => instance.Log(default!));
        Try(() => instance.Log(default!, default!));
        await TryAsync(() => instance.LogAsync(default!));
        await TryAsync(() => instance.LogAsync(default!, default!));
        Try(() => Consume(NuGet.Common.NullLogger.Instance));
    }

    private static async Task ExerciseNuGetCommonPackagingLogMessageAsync()
    {
        Consume(typeof(NuGet.Common.PackagingLogMessage));
        NuGet.Common.PackagingLogMessage instance = default!;
        Try(() => Consume(instance.Code));
        Try(() => instance.Code = default!);
        Try(() => Consume(instance.EndColumnNumber));
        Try(() => instance.EndColumnNumber = default!);
        Try(() => Consume(instance.EndLineNumber));
        Try(() => instance.EndLineNumber = default!);
        Try(() => Consume(instance.FilePath));
        Try(() => instance.FilePath = default!);
        Try(() => Consume(instance.Framework));
        Try(() => instance.Framework = default!);
        Try(() => Consume(instance.Level));
        Try(() => instance.Level = default!);
        Try(() => Consume(instance.LibraryId));
        Try(() => instance.LibraryId = default!);
        Try(() => Consume(instance.Message));
        Try(() => instance.Message = default!);
        Try(() => Consume(instance.ProjectPath));
        Try(() => instance.ProjectPath = default!);
        Try(() => Consume(instance.StartColumnNumber));
        Try(() => instance.StartColumnNumber = default!);
        Try(() => Consume(instance.StartLineNumber));
        Try(() => instance.StartLineNumber = default!);
        Try(() => Consume(instance.Time));
        Try(() => instance.Time = default!);
        Try(() => Consume(instance.WarningLevel));
        Try(() => instance.WarningLevel = default!);
        Try(() => Consume(NuGet.Common.PackagingLogMessage.CreateError(default!, default!)));
        Try(() => Consume(NuGet.Common.PackagingLogMessage.CreateMessage(default!, default!)));
        Try(() => Consume(NuGet.Common.PackagingLogMessage.CreateWarning(default!, default!)));
        Try(() => Consume(NuGet.Common.PackagingLogMessage.CreateWarning(default!, default!, default!, default!)));
    }

    private static async Task ExerciseNuGetCommonPathResolverAsync()
    {
        Consume(typeof(NuGet.Common.PathResolver));
        Try(() => NuGet.Common.PathResolver.FilterPackageFiles<string>(default!, default!, default!));
        Try(() => Consume(NuGet.Common.PathResolver.GetFilteredPackageFiles<string>(default!, default!, default!)));
        Try(() => Consume(NuGet.Common.PathResolver.GetMatches<string>(default!, default!, default!)));
        Try(() => Consume(NuGet.Common.PathResolver.IsDirectoryPath(default!)));
        Try(() => Consume(NuGet.Common.PathResolver.IsWildcardSearch(default!)));
        Try(() => Consume(NuGet.Common.PathResolver.NormalizeWildcardForExcludedFiles(default!, default!)));
        Try(() => Consume(NuGet.Common.PathResolver.PerformWildcardSearch(default!, default!)));
        string valueOut0 = default!;
        Try(() => Consume(NuGet.Common.PathResolver.PerformWildcardSearch(default!, default!, default!, out valueOut0)));
    }

    private static async Task ExerciseNuGetCommonPathResolverSearchPathResultAsync()
    {
        Consume(typeof(NuGet.Common.PathResolver.SearchPathResult));
        NuGet.Common.PathResolver.SearchPathResult instance = default!;
        Try(() => Consume(instance.IsFile));
        Try(() => Consume(instance.Path));
        Try(() => Consume(new NuGet.Common.PathResolver.SearchPathResult()));
        Try(() => Consume(new NuGet.Common.PathResolver.SearchPathResult(default!, default!)));
    }

    private static async Task ExerciseNuGetCommonPathUtilityAsync()
    {
        Consume(typeof(NuGet.Common.PathUtility));
        Try(() => NuGet.Common.PathUtility.EnsureParentDirectory(default!));
        Try(() => Consume(NuGet.Common.PathUtility.EnsureTrailingForwardSlash(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.EnsureTrailingSlash(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.EscapePSPath(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetAbsolutePath(default!, default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetDirectoryName(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetEntry(default!, default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetPath(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetPathWithBackSlashes(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetPathWithDirectorySeparator(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetPathWithForwardSlashes(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetRelativePath(default!, default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetRelativePath(default!, default!, default!)));
        Try(() => Consume(NuGet.Common.PathUtility.GetStringComparerBasedOnOS()));
        Try(() => Consume(NuGet.Common.PathUtility.GetStringComparisonBasedOnOS()));
        Try(() => Consume(NuGet.Common.PathUtility.GetUniquePathsBasedOnOS(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.HasTrailingDirectorySeparator(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.IsChildOfDirectory(default!, default!)));
        Try(() => Consume(NuGet.Common.PathUtility.IsDirectorySeparatorChar(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.IsFileSystemCaseInsensitive));
        Try(() => Consume(NuGet.Common.PathUtility.IsSubdirectory(default!, default!)));
        Try(() => Consume(NuGet.Common.PathUtility.ReplaceAltDirSeparatorWithDirSeparator(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.ReplaceDirSeparatorWithAltDirSeparator(default!)));
        Try(() => Consume(NuGet.Common.PathUtility.SmartTruncate(default!, default!)));
        Try(() => Consume(NuGet.Common.PathUtility.StripLeadingDirectorySeparators(default!)));
    }

    private static async Task ExerciseNuGetCommonPathValidatorAsync()
    {
        Consume(typeof(NuGet.Common.PathValidator));
        Try(() => Consume(NuGet.Common.PathValidator.IsValidLocalPath(default!)));
        Try(() => Consume(NuGet.Common.PathValidator.IsValidRelativePath(default!)));
        Try(() => Consume(NuGet.Common.PathValidator.IsValidSource(default!)));
        Try(() => Consume(NuGet.Common.PathValidator.IsValidUncPath(default!)));
        Try(() => Consume(NuGet.Common.PathValidator.IsValidUrl(default!)));
    }

    private static async Task ExerciseNuGetCommonPreprocessorAsync()
    {
        Consume(typeof(NuGet.Common.Preprocessor));
        Try(() => Consume(NuGet.Common.Preprocessor.Process(default!, default!)));
        await TryAsync(async () => Consume(await NuGet.Common.Preprocessor.ProcessAsync(default!, default!, default!)));
    }

    private static async Task ExerciseNuGetCommonProjectJsonPathUtilitiesAsync()
    {
        Consume(typeof(NuGet.Common.ProjectJsonPathUtilities));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.GetLockFilePath(default!)));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.GetProjectConfigPath(default!, default!)));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.GetProjectConfigWithProjectName(default!)));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.GetProjectLockFileNameWithProjectName(default!)));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.GetProjectNameFromConfigFileName(default!)));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.IsProjectConfig(default!)));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.ProjectConfigFileEnding));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.ProjectConfigFileName));
        Try(() => Consume(NuGet.Common.ProjectJsonPathUtilities.ProjectLockFileName));
    }

    private static async Task ExerciseNuGetCommonRestoreLogMessageAsync()
    {
        Consume(typeof(NuGet.Common.RestoreLogMessage));
        NuGet.Common.RestoreLogMessage instance = default!;
        Try(() => Consume(instance.Code));
        Try(() => instance.Code = default!);
        Try(() => Consume(instance.EndColumnNumber));
        Try(() => instance.EndColumnNumber = default!);
        Try(() => Consume(instance.EndLineNumber));
        Try(() => instance.EndLineNumber = default!);
        Try(() => Consume(instance.FilePath));
        Try(() => instance.FilePath = default!);
        Try(() => Consume(instance.Level));
        Try(() => instance.Level = default!);
        Try(() => Consume(instance.LibraryId));
        Try(() => instance.LibraryId = default!);
        Try(() => Consume(instance.Message));
        Try(() => instance.Message = default!);
        Try(() => Consume(instance.ProjectPath));
        Try(() => instance.ProjectPath = default!);
        Try(() => Consume(new NuGet.Common.RestoreLogMessage(default!, default!, default!)));
        Try(() => Consume(new NuGet.Common.RestoreLogMessage(default!, default!, default!, default!)));
        Try(() => Consume(new NuGet.Common.RestoreLogMessage(default!, default!, default!, default!, default!)));
        Try(() => Consume(new NuGet.Common.RestoreLogMessage(default!, default!)));
        Try(() => Consume(instance.ShouldDisplay));
        Try(() => instance.ShouldDisplay = default!);
        Try(() => Consume(instance.StartColumnNumber));
        Try(() => instance.StartColumnNumber = default!);
        Try(() => Consume(instance.StartLineNumber));
        Try(() => instance.StartLineNumber = default!);
        Try(() => Consume(instance.TargetGraphs));
        Try(() => instance.TargetGraphs = default!);
        Try(() => Consume(instance.Time));
        Try(() => instance.Time = default!);
        Try(() => Consume(instance.WarningLevel));
        Try(() => instance.WarningLevel = default!);
        Try(() => Consume(NuGet.Common.RestoreLogMessage.CreateError(default!, default!)));
        Try(() => Consume(NuGet.Common.RestoreLogMessage.CreateError(default!, default!, default!, default!)));
        Try(() => Consume(NuGet.Common.RestoreLogMessage.CreateWarning(default!, default!)));
        Try(() => Consume(NuGet.Common.RestoreLogMessage.CreateWarning(default!, default!, default!, default!)));
    }

    private static async Task ExerciseNuGetCommonRevocationModeAsync()
    {
        Consume(typeof(NuGet.Common.RevocationMode));
        Consume(NuGet.Common.RevocationMode.Offline);
        Consume(NuGet.Common.RevocationMode.Online);
    }

    private static async Task ExerciseNuGetCommonRuntimeEnvironmentHelperAsync()
    {
        Consume(typeof(NuGet.Common.RuntimeEnvironmentHelper));
        Try(() => Consume(NuGet.Common.RuntimeEnvironmentHelper.IsLinux));
        Try(() => Consume(NuGet.Common.RuntimeEnvironmentHelper.IsMacOSX));
        Try(() => Consume(NuGet.Common.RuntimeEnvironmentHelper.IsMono));
        Try(() => Consume(NuGet.Common.RuntimeEnvironmentHelper.IsRunningInVisualStudio));
        Try(() => Consume(NuGet.Common.RuntimeEnvironmentHelper.IsWindows));
    }

    private static async Task ExerciseNuGetCommonSignatureAlgorithmNameAsync()
    {
        Consume(typeof(NuGet.Common.SignatureAlgorithmName));
        Consume(NuGet.Common.SignatureAlgorithmName.SHA256RSA);
        Consume(NuGet.Common.SignatureAlgorithmName.SHA384RSA);
        Consume(NuGet.Common.SignatureAlgorithmName.SHA512RSA);
        Consume(NuGet.Common.SignatureAlgorithmName.Unknown);
    }

    private static async Task ExerciseNuGetCommonSignatureValidationModeAsync()
    {
        Consume(typeof(NuGet.Common.SignatureValidationMode));
        Consume(NuGet.Common.SignatureValidationMode.Accept);
        Consume(NuGet.Common.SignatureValidationMode.Require);
    }

    private static async Task ExerciseNuGetCommonTelemetryActivityAsync()
    {
        Consume(typeof(NuGet.Common.TelemetryActivity));
        NuGet.Common.TelemetryActivity instance = default!;
        Try(() => instance.Dispose());
        Try(() => instance.EndIntervalMeasure(default!));
        Try(() => Consume(instance.OperationId));
        Try(() => Consume(instance.ParentId));
        Try(() => Consume(instance.StartIndependentInterval(default!)));
        Try(() => instance.StartIntervalMeasure());
        Try(() => Consume(instance.TelemetryEvent));
        Try(() => instance.TelemetryEvent = default!);
        Try(() => Consume(NuGet.Common.TelemetryActivity.Create((NuGet.Common.TelemetryEvent)default!)));
        Try(() => Consume(NuGet.Common.TelemetryActivity.Create((System.Guid)default!, (NuGet.Common.TelemetryEvent)default!)));
        Try(() => Consume(NuGet.Common.TelemetryActivity.Create((System.Guid)default!, (string)default!)));
        Try(() => Consume(NuGet.Common.TelemetryActivity.Create((string)default!)));
        Try(() => NuGet.Common.TelemetryActivity.EmitTelemetryEvent(default!));
        Try(() => Consume(NuGet.Common.TelemetryActivity.NuGetTelemetryService));
        Try(() => NuGet.Common.TelemetryActivity.NuGetTelemetryService = default!);
    }

    private static async Task ExerciseNuGetCommonTelemetryEventAsync()
    {
        Consume(typeof(NuGet.Common.TelemetryEvent));
        NuGet.Common.TelemetryEvent instance = default!;
        Try(() => instance.AddPiiData(default!, default!));
        Try(() => Consume(instance.ComplexData));
        Try(() => Consume(instance.Count));
        Try(() => Consume(instance.GetEnumerator()));
        Try(() => Consume(instance.GetPiiData()));
        Try(() => Consume(instance.Name));
        Try(() => Consume(new NuGet.Common.TelemetryEvent(default!)));
        Try(() => Consume(new NuGet.Common.TelemetryEvent(default!, default!)));
        Try(() => Consume(instance[default!]));
        Try(() => instance[default!] = default!);
    }

    private static async Task ExerciseNuGetCommonTelemetryServiceUtilityAsync()
    {
        Consume(typeof(NuGet.Common.TelemetryServiceUtility));
        Try(() => Consume(NuGet.Common.TelemetryServiceUtility.GetTimerElapsedTime()));
        Try(() => Consume(NuGet.Common.TelemetryServiceUtility.GetTimerElapsedTimeInSeconds()));
        Try(() => NuGet.Common.TelemetryServiceUtility.StartOrResumeTimer());
        Try(() => NuGet.Common.TelemetryServiceUtility.StopTimer());
    }

    private static async Task ExerciseNuGetCommonTokenAsync()
    {
        Consume(typeof(NuGet.Common.Token));
        NuGet.Common.Token instance = default!;
        Try(() => Consume(instance.Category));
        Try(() => Consume(new NuGet.Common.Token(default!, default!)));
        Try(() => Consume(instance.Value));
    }

    private static async Task ExerciseNuGetCommonTokenCategoryAsync()
    {
        Consume(typeof(NuGet.Common.TokenCategory));
        Consume(NuGet.Common.TokenCategory.Text);
        Consume(NuGet.Common.TokenCategory.Variable);
    }

    private static async Task ExerciseNuGetCommonTokenizerAsync()
    {
        Consume(typeof(NuGet.Common.Tokenizer));
        NuGet.Common.Tokenizer instance = default!;
        Try(() => Consume(instance.Read()));
        Try(() => Consume(new NuGet.Common.Tokenizer(default!)));
    }

    private static async Task ExerciseNuGetCommonUriUtilityAsync()
    {
        Consume(typeof(NuGet.Common.UriUtility));
        Try(() => Consume(NuGet.Common.UriUtility.CreateSourceUri(default!, default!)));
        Try(() => Consume(NuGet.Common.UriUtility.GetAbsolutePath(default!, default!)));
        Try(() => Consume(NuGet.Common.UriUtility.GetAbsolutePathFromFile(default!, default!)));
        Try(() => Consume(NuGet.Common.UriUtility.GetLocalPath(default!)));
        Try(() => Consume(NuGet.Common.UriUtility.IsNuGetOrg(default!)));
        Try(() => Consume(NuGet.Common.UriUtility.TryCreateSourceUri(default!, default!)));
        Try(() => Consume(NuGet.Common.UriUtility.UrlEncodeOdataParameter(default!)));
    }

    private static async Task ExerciseNuGetCommonWarningLevelAsync()
    {
        Consume(typeof(NuGet.Common.WarningLevel));
        Consume(NuGet.Common.WarningLevel.Default);
        Consume(NuGet.Common.WarningLevel.Important);
        Consume(NuGet.Common.WarningLevel.Minimal);
        Consume(NuGet.Common.WarningLevel.Severe);
    }

    private sealed class DummyLogger : LoggerBase
    {
        public DummyLogger()
        {
        }

        public DummyLogger(LogLevel verbosityLevel)
            : base(verbosityLevel)
        {
        }

        public override void Log(ILogMessage message)
        {
        }

        public override Task LogAsync(ILogMessage message) => Task.CompletedTask;

        public bool CallCollectMessage(LogLevel level) => CollectMessage(level);

        public bool CallDisplayMessage(LogLevel level) => DisplayMessage(level);
    }

    private sealed class DummyLegacyLoggerAdapter : LegacyLoggerAdapter
    {
        public override void LogDebug(string data)
        {
        }

        public override void LogError(string data)
        {
        }

        public override void LogInformation(string data)
        {
        }

        public override void LogInformationSummary(string data)
        {
        }

        public override void LogMinimal(string data)
        {
        }

        public override void LogVerbose(string data)
        {
        }

        public override void LogWarning(string data)
        {
        }

    }
}
