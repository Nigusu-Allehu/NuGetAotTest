#pragma warning disable

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Credentials;
using NuGet.Protocol.Core.Types;
using NuGet.Protocol.Plugins;
using SystemWebProxy = System.Net.WebProxy;

await NuGetCredentialsAotExerciser.ExerciseAllAsync();

public static class NuGetCredentialsAotExerciser
{
    public static async Task ExerciseAllAsync()
    {
        ExerciseCredentialResponse();
        await ExerciseCredentialServiceAsync();
        ExerciseCredentialStatus();
        ExerciseCredentialsConstants();
        ExerciseDefaultCredentialServiceUtility();
        await ExerciseDefaultNetworkCredentialsCredentialProviderAsync();
        ExerciseICredentialProvider();
        await ExercisePluginCredentialProviderAsync();
        ExercisePluginCredentialProviderBuilder();
        ExercisePluginCredentialRequest();
        ExercisePluginCredentialResponse();
        ExercisePluginCredentialResponseExitCode();
        ExercisePluginException();
        ExercisePluginUnexpectedStatusException();
        ExercisePreviewFeatureSettings();
        ExerciseProviderException();
        await ExerciseSecurePluginCredentialProviderAsync();
        await ExerciseSecurePluginCredentialProviderBuilderAsync();
    }

    private static void ExerciseCredentialResponse()
    {
        CredentialResponse responseWithStatus = new(CredentialStatus.ProviderNotApplicable);
        CredentialResponse responseWithCredentials = new(new NetworkCredential("user", "password"));

        _ = responseWithStatus.Credentials;
        _ = responseWithStatus.Status;
        _ = responseWithCredentials.Credentials;
        _ = responseWithCredentials.Status;
    }

    private static async Task ExerciseCredentialServiceAsync()
    {
        Uri uri = new("https://example.org/v3/index.json");
        AsyncLazy<IEnumerable<ICredentialProvider>> providers = new(async () => new ICredentialProvider[]
        {
            new StubCredentialProvider(),
        });
        CredentialService service = new(providers, nonInteractive: true, handlesDefaultCredentials: true);

        _ = service.HandlesDefaultCredentials;
        _ = await service.GetCredentialsAsync(uri, proxy: null, CredentialRequestType.Unauthorized, "message", CancellationToken.None);
        _ = service.TryGetLastKnownGoodCredentialsFromCache(uri, isProxy: false, out ICredentials? cachedCredentials);
        _ = cachedCredentials;
    }

    private static void ExerciseCredentialStatus()
    {
        _ = CredentialStatus.Success;
        _ = CredentialStatus.ProviderNotApplicable;
        _ = CredentialStatus.UserCanceled;
    }

    private static void ExerciseCredentialsConstants()
    {
        _ = CredentialsConstants.ProviderTimeoutSecondsDefault;
        _ = CredentialsConstants.ProviderTimeoutSecondsEnvar;
        _ = CredentialsConstants.ProviderTimeoutSecondsSetting;
    }

    private static void ExerciseDefaultCredentialServiceUtility()
    {
        bool original = PreviewFeatureSettings.DefaultCredentialsAfterCredentialProviders;

        try
        {
            DefaultCredentialServiceUtility.UpdateCredentialServiceDelegatingLogger(NullLogger.Instance);
            DefaultCredentialServiceUtility.SetupDefaultCredentialService(NullLogger.Instance, nonInteractive: true);
        }
        catch
        {
        }
        finally
        {
            PreviewFeatureSettings.DefaultCredentialsAfterCredentialProviders = original;
        }
    }

    private static async Task ExerciseDefaultNetworkCredentialsCredentialProviderAsync()
    {
        DefaultNetworkCredentialsCredentialProvider provider = new();

        _ = provider.Id;
        _ = await provider.GetAsync(new Uri("https://example.org"), proxy: null, CredentialRequestType.Unauthorized, "message", isRetry: false, nonInteractive: true, CancellationToken.None);
        _ = await provider.GetAsync(new Uri("https://example.org"), proxy: null, CredentialRequestType.Unauthorized, "message", isRetry: true, nonInteractive: true, CancellationToken.None);
    }

    private static void ExerciseICredentialProvider()
    {
        _ = typeof(ICredentialProvider);
    }

    private static async Task ExercisePluginCredentialProviderAsync()
    {
        PluginCredentialProvider provider = new(NullLogger.Instance, "CredentialProvider.Test.exe", timeoutSeconds: 5, verbosity: "detailed");
        ProcessStartInfo startInfo = new()
        {
            FileName = Environment.GetEnvironmentVariable("ComSpec") ?? "cmd.exe",
            Arguments = "/c echo {}",
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        _ = provider.Id;
        _ = provider.Path;
        _ = provider.TimeoutSeconds;
        _ = await provider.GetAsync(new Uri("https://example.org"), proxy: null, CredentialRequestType.Proxy, "message", isRetry: false, nonInteractive: true, CancellationToken.None);
        _ = provider.Execute(startInfo, CancellationToken.None, out string standardOutput);
        _ = standardOutput;
    }

    private static void ExercisePluginCredentialProviderBuilder()
    {
        DummyExtensionLocator extensionLocator = new(
            "C:\\plugins\\CredentialProvider.B.exe",
            "C:\\plugins\\CredentialProvider.A.exe");
        DummyEnvironmentVariableReader environmentVariableReader = new();
        PluginCredentialProviderBuilder builder1 = new(extensionLocator, NullSettings.Instance, NullLogger.Instance);
        PluginCredentialProviderBuilder builder2 = new(extensionLocator, NullSettings.Instance, NullLogger.Instance, environmentVariableReader);

        _ = new List<ICredentialProvider>(builder1.BuildAll("quiet"));
        _ = new List<ICredentialProvider>(builder2.BuildAll("normal"));
    }

    private static void ExercisePluginCredentialRequest()
    {
        PluginCredentialRequest request = new()
        {
            IsRetry = true,
            NonInteractive = true,
            Uri = "https://example.org/feed/index.json",
            Verbosity = "quiet",
        };

        _ = request.IsRetry;
        _ = request.NonInteractive;
        _ = request.Uri;
        _ = request.Verbosity;
    }

    private static void ExercisePluginCredentialResponse()
    {
        PluginCredentialResponse response = new()
        {
            AuthTypes = new List<string> { "basic" },
            Message = "message",
            Password = "password",
            Username = "user",
        };

        _ = response.AuthTypes;
        _ = response.IsValid;
        _ = response.Message;
        _ = response.Password;
        _ = response.Username;
    }

    private static void ExercisePluginCredentialResponseExitCode()
    {
        _ = PluginCredentialResponseExitCode.Success;
        _ = PluginCredentialResponseExitCode.ProviderNotApplicable;
        _ = PluginCredentialResponseExitCode.Failure;
    }

    private static void ExercisePluginException()
    {
        PluginCredentialResponse response = new()
        {
            AuthTypes = new List<string> { "basic" },
            Message = "message",
            Password = "password",
            Username = "user",
        };
        Exception inner = new InvalidOperationException("inner");

        _ = new NuGet.Credentials.PluginException();
        _ = new NuGet.Credentials.PluginException("message");
        _ = new NuGet.Credentials.PluginException("message", inner);
        _ = NuGet.Credentials.PluginException.Create("plugin.exe", inner);
        _ = NuGet.Credentials.PluginException.CreateAbortMessage("plugin.exe", "abort");
        _ = NuGet.Credentials.PluginException.CreateInvalidResponseExceptionMessage("plugin.exe", PluginCredentialResponseExitCode.Success, response);
        _ = NuGet.Credentials.PluginException.CreateNotStartedMessage("plugin.exe");
        _ = NuGet.Credentials.PluginException.CreatePathNotFoundMessage("plugin.exe", "C:\\missing\\plugin.exe");
        _ = NuGet.Credentials.PluginException.CreateTimeoutMessage("plugin.exe", 5000);
        _ = NuGet.Credentials.PluginException.CreateUnreadableResponseExceptionMessage("plugin.exe", PluginCredentialResponseExitCode.Failure);
    }

    private static void ExercisePluginUnexpectedStatusException()
    {
        Exception inner = new InvalidOperationException("inner");

        _ = new PluginUnexpectedStatusException();
        _ = new PluginUnexpectedStatusException("message");
        _ = new PluginUnexpectedStatusException("message", inner);
        _ = PluginUnexpectedStatusException.CreateUnexpectedStatusMessage("plugin.exe", PluginCredentialResponseExitCode.Failure);
    }

    private static void ExercisePreviewFeatureSettings()
    {
        bool original = PreviewFeatureSettings.DefaultCredentialsAfterCredentialProviders;

        _ = PreviewFeatureSettings.DefaultCredentialsAfterCredentialProvidersEnvironmentVariableName;
        _ = PreviewFeatureSettings.DefaultCredentialsAfterCredentialProviders;
        PreviewFeatureSettings.DefaultCredentialsAfterCredentialProviders = !original;
        _ = PreviewFeatureSettings.DefaultCredentialsAfterCredentialProviders;
        PreviewFeatureSettings.DefaultCredentialsAfterCredentialProviders = original;
    }

    private static void ExerciseProviderException()
    {
        Exception inner = new InvalidOperationException("inner");

        _ = new ProviderException();
        _ = new ProviderException("message");
        _ = new ProviderException("message", inner);
    }

    private static async Task ExerciseSecurePluginCredentialProviderAsync()
    {
        DummyPluginManager pluginManager = new();
        SecurePluginCredentialProvider provider = new(pluginManager, CreatePluginDiscoveryResult(), canShowDialog: false, NullLogger.Instance);

        _ = provider.Id;
        _ = await provider.GetAsync(new Uri("https://example.org"), proxy: new SystemWebProxy("http://localhost:8080"), CredentialRequestType.Unauthorized, "message", isRetry: false, nonInteractive: true, CancellationToken.None);
    }

    private static async Task ExerciseSecurePluginCredentialProviderBuilderAsync()
    {
        SecurePluginCredentialProviderBuilder builder = new(new DummyPluginManager(), canShowDialog: true, NullLogger.Instance);

        _ = await builder.BuildAllAsync();
    }

    private static PluginDiscoveryResult CreatePluginDiscoveryResult()
    {
        PluginFile pluginFile = new("C:\\plugins\\CredentialProvider.Valid.exe", new Lazy<PluginFileState>(() => PluginFileState.Valid), requiresDotnetHost: false);
        return new PluginDiscoveryResult(pluginFile);
    }

    private sealed class StubCredentialProvider : ICredentialProvider
    {
        public string Id { get; } = "StubCredentialProvider";

        public Task<CredentialResponse> GetAsync(Uri uri, IWebProxy proxy, CredentialRequestType type, string message, bool isRetry, bool nonInteractive, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (isRetry)
            {
                return Task.FromResult(new CredentialResponse(CredentialStatus.ProviderNotApplicable));
            }

            return Task.FromResult(new CredentialResponse(new NetworkCredential("user", "password")));
        }
    }

    private sealed class DummyExtensionLocator : IExtensionLocator
    {
        private readonly string[] _paths;

        public DummyExtensionLocator(params string[] paths)
        {
            _paths = paths;
        }

        public IEnumerable<string> FindExtensions()
        {
            return _paths;
        }

        public IEnumerable<string> FindCredentialProviders()
        {
            return _paths;
        }
    }

    private sealed class DummyEnvironmentVariableReader : IEnvironmentVariableReader
    {
        public string? GetEnvironmentVariable(string variable)
        {
            return null;
        }
    }

    private sealed class DummyPluginManager : IPluginManager
    {
        public Task<IEnumerable<PluginCreationResult>> CreatePluginsAsync(SourceRepository source, CancellationToken cancellationToken)
        {
            return Task.FromResult<IEnumerable<PluginCreationResult>>(Array.Empty<PluginCreationResult>());
        }

        public Task<IEnumerable<PluginDiscoveryResult>> FindAvailablePluginsAsync(CancellationToken cancellationToken)
        {
            IEnumerable<PluginDiscoveryResult> results = new[] { CreatePluginDiscoveryResult() };
            return Task.FromResult(results);
        }

        public Task<Tuple<bool, PluginCreationResult>> TryGetSourceAgnosticPluginAsync(PluginDiscoveryResult pluginDiscoveryResult, OperationClaim requestedOperationClaim, CancellationToken cancellationToken)
        {
            return Task.FromResult(Tuple.Create(false, new PluginCreationResult("Plugin creation was intentionally skipped.")));
        }
    }
}


