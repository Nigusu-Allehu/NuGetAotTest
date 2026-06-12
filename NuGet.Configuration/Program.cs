#pragma warning disable
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using NuGet.Common;
using NuGet.Configuration;

AotExerciser.Run();

internal static class AotExerciser
{
    public static void Run()
    {
        Exercise_NuGet_Configuration_AddItem();
        Exercise_NuGet_Configuration_AuthorItem();
        Exercise_NuGet_Configuration_CertificateItem();
        Exercise_NuGet_Configuration_ClearItem();
        Exercise_NuGet_Configuration_ClientCertItem();
        Exercise_NuGet_Configuration_ClientCertificateProvider();
        Exercise_NuGet_Configuration_ConfigurationConstants();
        Exercise_NuGet_Configuration_ConfigurationDefaults();
        Exercise_NuGet_Configuration_CredentialRequestType();
        Exercise_NuGet_Configuration_CredentialsItem();
        Exercise_NuGet_Configuration_EncryptionUtility();
        Exercise_NuGet_Configuration_FileClientCertItem();
        Exercise_NuGet_Configuration_IClientCertificateProvider();
        Exercise_NuGet_Configuration_ICredentialCache();
        Exercise_NuGet_Configuration_ICredentialService();
        Exercise_NuGet_Configuration_IExtensionLocator();
        Exercise_NuGet_Configuration_IMachineWideSettings();
        Exercise_NuGet_Configuration_IPackageSourceProvider();
        Exercise_NuGet_Configuration_IProxyCache();
        Exercise_NuGet_Configuration_IProxyCredentialCache();
        Exercise_NuGet_Configuration_ISettings();
        Exercise_NuGet_Configuration_NuGetConfigurationException();
        Exercise_NuGet_Configuration_NuGetConstants();
        Exercise_NuGet_Configuration_NuGetPathContext();
        Exercise_NuGet_Configuration_NullSettings();
        Exercise_NuGet_Configuration_OwnersItem();
        Exercise_NuGet_Configuration_PackagePatternItem();
        Exercise_NuGet_Configuration_PackageSource();
        Exercise_NuGet_Configuration_PackageSourceCredential();
        Exercise_NuGet_Configuration_PackageSourceMapping();
        Exercise_NuGet_Configuration_PackageSourceMappingProvider();
        Exercise_NuGet_Configuration_PackageSourceMappingSourceItem();
        Exercise_NuGet_Configuration_PackageSourceProvider();
        Exercise_NuGet_Configuration_ProxyCache();
        Exercise_NuGet_Configuration_RepositoryItem();
        Exercise_NuGet_Configuration_SettingBase();
        Exercise_NuGet_Configuration_SettingElement();
        Exercise_NuGet_Configuration_SettingElementType();
        Exercise_NuGet_Configuration_SettingItem();
        Exercise_NuGet_Configuration_SettingSection();
        Exercise_NuGet_Configuration_SettingText();
        Exercise_NuGet_Configuration_Settings();
        Exercise_NuGet_Configuration_SettingsGroup_T();
        Exercise_NuGet_Configuration_SettingsLoadingContext();
        Exercise_NuGet_Configuration_SettingsUtility();
        Exercise_NuGet_Configuration_SourceItem();
        Exercise_NuGet_Configuration_StoreClientCertItem();
        Exercise_NuGet_Configuration_TrustedSignerItem();
        Exercise_NuGet_Configuration_UnknownItem();
        Exercise_NuGet_Configuration_VirtualSettingSection();
        Exercise_NuGet_Configuration_WebProxy();
        Exercise_NuGet_Configuration_XPlatMachineWideSetting();
    }

    private static T Any<T>() => default!;

    private static VirtualSettingSection CreateVirtualSettingSection() => (VirtualSettingSection)FormatterServices.GetUninitializedObject(typeof(VirtualSettingSection));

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

    private static void Exercise_NuGet_Configuration_AddItem()
    {
        _ = typeof(global::NuGet.Configuration.AddItem);
        Try(() => _ = new global::NuGet.Configuration.AddItem(Any<string>(), Any<string?>()));
        Try(() => _ = new global::NuGet.Configuration.AddItem(Any<string>(), Any<string?>(), Any<System.Collections.Generic.IReadOnlyDictionary<string, string>?>()));
        Try(() => new DerivedAddItem().AddOrUpdateAdditionalAttribute(Any<string>(), Any<string>()));
        Try(() => _ = new DerivedAddItem().AdditionalAttributes);
        Try(() => _ = new DerivedAddItem().Key);
        Try(() => _ = new DerivedAddItem().Clone());
        Try(() => _ = new DerivedAddItem().DisallowedValuesAccessor);
        Try(() => _ = new DerivedAddItem().ElementName);
        Try(() => _ = new DerivedAddItem().RequiredAttributesAccessor);
        Try(() => _ = new DerivedAddItem().Equals(Any<object?>()));
        Try(() => _ = new DerivedAddItem().GetHashCode());
        Try(() => _ = new DerivedAddItem().GetValueAsPath());
        Try(() => _ = new DerivedAddItem().Value);
        Try(() => new DerivedAddItem().Value = Any<string>());
    }

    private static void Exercise_NuGet_Configuration_AuthorItem()
    {
        _ = typeof(global::NuGet.Configuration.AuthorItem);
        Try(() => _ = new global::NuGet.Configuration.AuthorItem(Any<string>(), Any<NuGet.Configuration.CertificateItem[]>()));
        Try(() => _ = Any<NuGet.Configuration.AuthorItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.AuthorItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.AuthorItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.AuthorItem>().GetHashCode());
    }

    private static void Exercise_NuGet_Configuration_CertificateItem()
    {
        _ = typeof(global::NuGet.Configuration.CertificateItem);
        Try(() => _ = Any<NuGet.Configuration.CertificateItem>().AllowUntrustedRoot);
        Try(() => Any<NuGet.Configuration.CertificateItem>().AllowUntrustedRoot = Any<bool>());
        Try(() => _ = new global::NuGet.Configuration.CertificateItem(Any<string>(), Any<NuGet.Common.HashAlgorithmName>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Configuration.CertificateItem>().Fingerprint);
        Try(() => Any<NuGet.Configuration.CertificateItem>().Fingerprint = Any<string>());
        Try(() => _ = Any<NuGet.Configuration.CertificateItem>().HashAlgorithm);
        Try(() => Any<NuGet.Configuration.CertificateItem>().HashAlgorithm = Any<NuGet.Common.HashAlgorithmName>());
        Try(() => _ = Any<NuGet.Configuration.CertificateItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.CertificateItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.CertificateItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.CertificateItem>().GetHashCode());
    }

    private static void Exercise_NuGet_Configuration_ClearItem()
    {
        _ = typeof(global::NuGet.Configuration.ClearItem);
        Try(() => _ = new global::NuGet.Configuration.ClearItem());
        Try(() => _ = Any<NuGet.Configuration.ClearItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.ClearItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.ClearItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.ClearItem>().GetHashCode());
        Try(() => _ = Any<NuGet.Configuration.ClearItem>().IsEmpty());
    }

    private static void Exercise_NuGet_Configuration_ClientCertItem()
    {
        _ = typeof(global::NuGet.Configuration.ClientCertItem);
        Try(() => _ = new DerivedClientCertItem(Any<string>()));
        Try(() => _ = new DerivedClientCertItem().PackageSource);
        Try(() => new DerivedClientCertItem().SetPackageSourceAccessor(Any<string>()));
        Try(() => _ = new DerivedClientCertItem().Search());
        Try(() => _ = new DerivedClientCertItem().CanHaveChildrenAccessor);
        Try(() => _ = new DerivedClientCertItem().Equals(Any<object?>()));
        Try(() => _ = new DerivedClientCertItem().GetHashCode());
    }

    private static void Exercise_NuGet_Configuration_ClientCertificateProvider()
    {
        _ = typeof(global::NuGet.Configuration.ClientCertificateProvider);
        Try(() => Any<NuGet.Configuration.ClientCertificateProvider>().AddOrUpdate(Any<NuGet.Configuration.ClientCertItem>()));
        Try(() => _ = new global::NuGet.Configuration.ClientCertificateProvider(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = Any<NuGet.Configuration.ClientCertificateProvider>().GetClientCertificate(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.ClientCertificateProvider>().GetClientCertificates());
        Try(() => Any<NuGet.Configuration.ClientCertificateProvider>().Remove(Any<System.Collections.Generic.IReadOnlyList<NuGet.Configuration.ClientCertItem>>()));
    }

    private static void Exercise_NuGet_Configuration_ConfigurationConstants()
    {
        _ = typeof(global::NuGet.Configuration.ConfigurationConstants);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.GetConfigKeys());
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ActivePackageSourceSectionName);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Add);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.AllowInsecureConnections);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.AllowUntrustedRoot);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ApiKeys);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.AuditSources);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Author);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.BeginIgnoreMarker);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.BindingRedirectsSection);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Certificate);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Clear);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ClearTextPasswordAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ClearTextPasswordToken);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ClientCertificates);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Config);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Configuration);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ConfigurationDefaultsFile);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.CredentialsSectionName);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.DefaultPackageManagementFormatKey);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.DefaultPushSource);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.DependencyVersion);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.DisableTLSCertificateValidation);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.DisabledPackageSources);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.DoNotShowPackageManagementSelectionKey);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Enabled);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.EndIgnoreMarker);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.FailOnBindingRedirects);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.FallbackPackageFolders);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.FileCertificate);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.FindByAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.FindValueAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Fingerprint);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.FingerprintAlgorithm);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.GlobalPackagesFolder);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.HashAlgorithm);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.HostKey);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.KeyAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.MaxHttpRequestsPerSource);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.NameAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.NoProxy);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Owners);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Package);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PackageManagementSection);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PackageRestore);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PackageSourceAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PackageSourceMapping);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PackageSources);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PasswordAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PasswordKey);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PasswordToken);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PathAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.PatternAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ProtocolVersionAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.Repository);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.RepositoryPath);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ServiceIndex);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.SignatureValidationMode);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.SkipBindingRedirectsKey);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.StoreCertificate);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.StoreLocationAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.StoreNameAttribute);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.TrustedSigners);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.UpdatePackageLastAccessTime);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.UserKey);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.UsernameToken);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ValidAuthenticationTypesToken);
        Try(() => _ = global::NuGet.Configuration.ConfigurationConstants.ValueAttribute);
    }

    private static void Exercise_NuGet_Configuration_ConfigurationDefaults()
    {
        _ = typeof(global::NuGet.Configuration.ConfigurationDefaults);
        Try(() => _ = Any<NuGet.Configuration.ConfigurationDefaults>().DefaultAuditSources);
        Try(() => _ = Any<NuGet.Configuration.ConfigurationDefaults>().DefaultPackageRestoreConsent);
        Try(() => _ = Any<NuGet.Configuration.ConfigurationDefaults>().DefaultPackageSources);
        Try(() => _ = Any<NuGet.Configuration.ConfigurationDefaults>().DefaultPushSource);
        Try(() => _ = global::NuGet.Configuration.ConfigurationDefaults.Instance);
    }

    private static void Exercise_NuGet_Configuration_CredentialRequestType()
    {
        _ = typeof(global::NuGet.Configuration.CredentialRequestType);
        _ = global::NuGet.Configuration.CredentialRequestType.Forbidden;
        _ = global::NuGet.Configuration.CredentialRequestType.Proxy;
        _ = global::NuGet.Configuration.CredentialRequestType.Unauthorized;
    }

    private static void Exercise_NuGet_Configuration_CredentialsItem()
    {
        _ = typeof(global::NuGet.Configuration.CredentialsItem);
        Try(() => _ = new global::NuGet.Configuration.CredentialsItem(Any<string>(), Any<string>(), Any<string>(), Any<bool>(), Any<string?>()));
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().IsPasswordClearText);
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().Password);
        Try(() => Any<NuGet.Configuration.CredentialsItem>().UpdatePassword(Any<string>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().Username);
        Try(() => Any<NuGet.Configuration.CredentialsItem>().Username = Any<string>());
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().ValidAuthenticationTypes);
        Try(() => Any<NuGet.Configuration.CredentialsItem>().ValidAuthenticationTypes = Any<string?>());
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().GetHashCode());
        Try(() => _ = Any<NuGet.Configuration.CredentialsItem>().IsEmpty());
    }

    private static void Exercise_NuGet_Configuration_EncryptionUtility()
    {
        _ = typeof(global::NuGet.Configuration.EncryptionUtility);
        Try(() => _ = global::NuGet.Configuration.EncryptionUtility.DecryptString(Any<string>()));
        Try(() => _ = global::NuGet.Configuration.EncryptionUtility.EncryptString(Any<string>()));
    }

    private static void Exercise_NuGet_Configuration_FileClientCertItem()
    {
        _ = typeof(global::NuGet.Configuration.FileClientCertItem);
        Try(() => _ = new global::NuGet.Configuration.FileClientCertItem(Any<string>(), Any<string>(), Any<string?>(), Any<bool>(), Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.FileClientCertItem>().FilePath);
        Try(() => _ = Any<NuGet.Configuration.FileClientCertItem>().IsPasswordIsClearText);
        Try(() => _ = Any<NuGet.Configuration.FileClientCertItem>().Password);
        Try(() => Any<NuGet.Configuration.FileClientCertItem>().Update(Any<string>(), Any<string?>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Configuration.FileClientCertItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.FileClientCertItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.FileClientCertItem>().Search());
    }

    private static void Exercise_NuGet_Configuration_IClientCertificateProvider()
    {
        _ = typeof(global::NuGet.Configuration.IClientCertificateProvider);
    }

    private static void Exercise_NuGet_Configuration_ICredentialCache()
    {
        _ = typeof(global::NuGet.Configuration.ICredentialCache);
    }

    private static void Exercise_NuGet_Configuration_ICredentialService()
    {
        _ = typeof(global::NuGet.Configuration.ICredentialService);
    }

    private static void Exercise_NuGet_Configuration_IExtensionLocator()
    {
        _ = typeof(global::NuGet.Configuration.IExtensionLocator);
    }

    private static void Exercise_NuGet_Configuration_IMachineWideSettings()
    {
        _ = typeof(global::NuGet.Configuration.IMachineWideSettings);
    }

    private static void Exercise_NuGet_Configuration_IPackageSourceProvider()
    {
        _ = typeof(global::NuGet.Configuration.IPackageSourceProvider);
    }

    private static void Exercise_NuGet_Configuration_IProxyCache()
    {
        _ = typeof(global::NuGet.Configuration.IProxyCache);
    }

    private static void Exercise_NuGet_Configuration_IProxyCredentialCache()
    {
        _ = typeof(global::NuGet.Configuration.IProxyCredentialCache);
    }

    private static void Exercise_NuGet_Configuration_ISettings()
    {
        _ = typeof(global::NuGet.Configuration.ISettings);
    }

    private static void Exercise_NuGet_Configuration_NuGetConfigurationException()
    {
        _ = typeof(global::NuGet.Configuration.NuGetConfigurationException);
        Try(() => _ = new DerivedNuGetConfigurationException(Any<System.Runtime.Serialization.SerializationInfo>(), Any<System.Runtime.Serialization.StreamingContext>()));
        Try(() => _ = new global::NuGet.Configuration.NuGetConfigurationException(Any<string>()));
        Try(() => _ = new global::NuGet.Configuration.NuGetConfigurationException(Any<string>(), Any<System.Exception?>()));
    }

    private static void Exercise_NuGet_Configuration_NuGetConstants()
    {
        _ = typeof(global::NuGet.Configuration.NuGetConstants);
        _ = global::NuGet.Configuration.NuGetConstants.V2FeedUrl;
        _ = global::NuGet.Configuration.NuGetConstants.V3FeedUrl;
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.DefaultConfigContent);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.DefaultGalleryServerUrl);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.FeedName);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.ManifestExtension);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.ManifestSymbolsExtension);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.NuGetHostName);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.NuGetSolutionSettingsFolder);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.NuGetSymbolHostName);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.PackageExtension);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.PackageReferenceFile);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.PackageSpecFileName);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.ReadmeExtension);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.ReadmeFileName);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.SnupkgExtension);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.SymbolsExtension);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.V1FeedUrl);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.V2LegacyFeedUrl);
        Try(() => _ = global::NuGet.Configuration.NuGetConstants.V2LegacyOfficialPackageSourceUrl);
    }

    private static void Exercise_NuGet_Configuration_NuGetPathContext()
    {
        _ = typeof(global::NuGet.Configuration.NuGetPathContext);
        Try(() => _ = Any<NuGet.Configuration.NuGetPathContext>().FallbackPackageFolders);
        Try(() => _ = new global::NuGet.Configuration.NuGetPathContext { FallbackPackageFolders = Any<System.Collections.Generic.IReadOnlyList<string>>(), UserPackageFolder = Any<string>(), HttpCacheFolder = Any<string>() });
        Try(() => _ = Any<NuGet.Configuration.NuGetPathContext>().HttpCacheFolder);
        Try(() => _ = new global::NuGet.Configuration.NuGetPathContext { FallbackPackageFolders = Any<System.Collections.Generic.IReadOnlyList<string>>(), UserPackageFolder = Any<string>(), HttpCacheFolder = Any<string>() });
        Try(() => _ = new global::NuGet.Configuration.NuGetPathContext { FallbackPackageFolders = Any<System.Collections.Generic.IReadOnlyList<string>>(), UserPackageFolder = Any<string>(), HttpCacheFolder = Any<string>() });
        Try(() => _ = Any<NuGet.Configuration.NuGetPathContext>().UserPackageFolder);
        Try(() => _ = new global::NuGet.Configuration.NuGetPathContext { FallbackPackageFolders = Any<System.Collections.Generic.IReadOnlyList<string>>(), UserPackageFolder = Any<string>(), HttpCacheFolder = Any<string>() });
        Try(() => _ = global::NuGet.Configuration.NuGetPathContext.Create(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.NuGetPathContext.Create(Any<string>()));
    }

    private static void Exercise_NuGet_Configuration_NullSettings()
    {
        _ = typeof(global::NuGet.Configuration.NullSettings);
        Try(() => Any<NuGet.Configuration.NullSettings>().AddOrUpdate(Any<string>(), Any<NuGet.Configuration.SettingItem>()));
        Try(() => _ = Any<NuGet.Configuration.NullSettings>().GetConfigFilePaths());
        Try(() => _ = Any<NuGet.Configuration.NullSettings>().GetConfigRoots());
        Try(() => _ = Any<NuGet.Configuration.NullSettings>().GetSection(Any<string>()));
        Try(() => _ = new global::NuGet.Configuration.NullSettings());
        Try(() => Any<NuGet.Configuration.NullSettings>().Remove(Any<string>(), Any<NuGet.Configuration.SettingItem>()));
        Try(() => Any<NuGet.Configuration.NullSettings>().SaveToDisk());
        Try(() => { System.EventHandler? handler = static (_, _) => { }; Any<NuGet.Configuration.NullSettings>().SettingsChanged += handler; Any<NuGet.Configuration.NullSettings>().SettingsChanged -= handler; });
        Try(() => _ = global::NuGet.Configuration.NullSettings.Instance);
    }

    private static void Exercise_NuGet_Configuration_OwnersItem()
    {
        _ = typeof(global::NuGet.Configuration.OwnersItem);
        Try(() => _ = Any<NuGet.Configuration.OwnersItem>().Content);
        Try(() => _ = new global::NuGet.Configuration.OwnersItem(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.OwnersItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.OwnersItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.OwnersItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.OwnersItem>().GetHashCode());
        Try(() => _ = global::NuGet.Configuration.OwnersItem.OwnersListSeparator);
    }

    private static void Exercise_NuGet_Configuration_PackagePatternItem()
    {
        _ = typeof(global::NuGet.Configuration.PackagePatternItem);
        Try(() => _ = new global::NuGet.Configuration.PackagePatternItem(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.PackagePatternItem>().Pattern);
        Try(() => _ = Any<NuGet.Configuration.PackagePatternItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.PackagePatternItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.PackagePatternItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.PackagePatternItem>().GetHashCode());
    }

    private static void Exercise_NuGet_Configuration_PackageSource()
    {
        _ = typeof(global::NuGet.Configuration.PackageSource);
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().AllowInsecureConnections);
        Try(() => Any<NuGet.Configuration.PackageSource>().AllowInsecureConnections = Any<bool>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().AsSourceItem());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().ClientCertificates);
        Try(() => Any<NuGet.Configuration.PackageSource>().ClientCertificates = Any<System.Collections.Generic.IReadOnlyList<System.Security.Cryptography.X509Certificates.X509Certificate>?>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().Clone());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().Credentials);
        Try(() => Any<NuGet.Configuration.PackageSource>().Credentials = Any<NuGet.Configuration.PackageSourceCredential?>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().Description);
        Try(() => Any<NuGet.Configuration.PackageSource>().Description = Any<string?>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().DisableTLSCertificateValidation);
        Try(() => Any<NuGet.Configuration.PackageSource>().DisableTLSCertificateValidation = Any<bool>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().Equals(Any<NuGet.Configuration.PackageSource?>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().IsEnabled);
        Try(() => Any<NuGet.Configuration.PackageSource>().IsEnabled = Any<bool>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().IsHttp);
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().IsHttps);
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().IsLocal);
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().IsMachineWide);
        Try(() => Any<NuGet.Configuration.PackageSource>().IsMachineWide = Any<bool>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().IsOfficial);
        Try(() => Any<NuGet.Configuration.PackageSource>().IsOfficial = Any<bool>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().IsPersistable);
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().MaxHttpRequestsPerSource);
        Try(() => Any<NuGet.Configuration.PackageSource>().MaxHttpRequestsPerSource = Any<int>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().Name);
        Try(() => _ = new global::NuGet.Configuration.PackageSource(Any<string>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSource(Any<string>(), Any<string>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSource(Any<string>(), Any<string>(), Any<bool>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSource(Any<string>(), Any<string>(), Any<bool>(), Any<bool>(), Any<bool>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().ProtocolVersion);
        Try(() => Any<NuGet.Configuration.PackageSource>().ProtocolVersion = Any<int>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().Source);
        Try(() => Any<NuGet.Configuration.PackageSource>().Source = Any<string>());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().SourceUri);
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().TrySourceAsUri);
        _ = global::NuGet.Configuration.PackageSource.DefaultProtocolVersion;
        _ = global::NuGet.Configuration.PackageSource.MaxProtocolVersion;
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().GetHashCode());
        Try(() => _ = Any<NuGet.Configuration.PackageSource>().ToString());
    }

    private static void Exercise_NuGet_Configuration_PackageSourceCredential()
    {
        _ = typeof(global::NuGet.Configuration.PackageSourceCredential);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().AsCredentialsItem());
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().Equals(Any<NuGet.Configuration.PackageSourceCredential?>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().IsPasswordClearText);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().IsValid());
        Try(() => _ = new global::NuGet.Configuration.PackageSourceCredential(Any<string>(), Any<string>(), Any<string>(), Any<bool>(), Any<string?>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().Password);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().PasswordText);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().Source);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().ToICredentials());
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().Username);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().ValidAuthenticationTypes);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().ValidAuthenticationTypesText);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceCredential>().GetHashCode());
        Try(() => _ = global::NuGet.Configuration.PackageSourceCredential.FromUserInput(Any<string>(), Any<string>(), Any<string>(), Any<bool>(), Any<string?>()));
    }

    private static void Exercise_NuGet_Configuration_PackageSourceMapping()
    {
        _ = typeof(global::NuGet.Configuration.PackageSourceMapping);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceMapping>().GetConfiguredPackageSources(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceMapping>().IsEnabled);
        Try(() => _ = new global::NuGet.Configuration.PackageSourceMapping(Any<System.Collections.Generic.IReadOnlyDictionary<string, System.Collections.Generic.IReadOnlyList<string>>>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceMapping>().SearchForPattern(Any<string>()));
        Try(() => _ = global::NuGet.Configuration.PackageSourceMapping.GetPackageSourceMapping(Any<NuGet.Configuration.ISettings>()));
    }

    private static void Exercise_NuGet_Configuration_PackageSourceMappingProvider()
    {
        _ = typeof(global::NuGet.Configuration.PackageSourceMappingProvider);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceMappingProvider>().GetPackageSourceMappingItems());
        Try(() => _ = new global::NuGet.Configuration.PackageSourceMappingProvider(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSourceMappingProvider(Any<NuGet.Configuration.ISettings>(), Any<bool>()));
        Try(() => Any<NuGet.Configuration.PackageSourceMappingProvider>().SavePackageSourceMappings(Any<System.Collections.Generic.IReadOnlyList<NuGet.Configuration.PackageSourceMappingSourceItem>>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceMappingProvider>().ShouldSkipSave);
    }

    private static void Exercise_NuGet_Configuration_PackageSourceMappingSourceItem()
    {
        _ = typeof(global::NuGet.Configuration.PackageSourceMappingSourceItem);
        Try(() => _ = new global::NuGet.Configuration.PackageSourceMappingSourceItem(Any<string>(), Any<System.Collections.Generic.IEnumerable<NuGet.Configuration.PackagePatternItem>>()));
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().Patterns);
        Try(() => new DerivedPackageSourceMappingSourceItem().SetKeyAccessor(Any<string>()));
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().CanHaveChildrenAccessor);
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().Clone());
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().ElementName);
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().Equals(Any<object?>()));
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().GetHashCode());
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().RequiredAttributesAccessor);
        Try(() => _ = new DerivedPackageSourceMappingSourceItem().Key);
    }

    private static void Exercise_NuGet_Configuration_PackageSourceProvider()
    {
        _ = typeof(global::NuGet.Configuration.PackageSourceProvider);
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().ActivePackageSourceName);
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().AddPackageSource(Any<NuGet.Configuration.PackageSource>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().DefaultPushSource);
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().DisablePackageSource(Any<string>()));
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().EnablePackageSource(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().GetPackageSourceByName(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().GetPackageSourceBySource(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().GetPackageSourceNamesMatchingNamePrefix(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().IsPackageSourceEnabled(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().LoadAuditSources());
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().LoadPackageSources());
        Try(() => _ = new global::NuGet.Configuration.PackageSourceProvider(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSourceProvider(Any<NuGet.Configuration.ISettings>(), Any<NuGet.Configuration.ConfigurationDefaults>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSourceProvider(Any<NuGet.Configuration.ISettings>(), Any<NuGet.Configuration.ConfigurationDefaults>(), Any<bool>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSourceProvider(Any<NuGet.Configuration.ISettings>(), Any<System.Collections.Generic.IEnumerable<NuGet.Configuration.PackageSource>>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSourceProvider(Any<NuGet.Configuration.ISettings>(), Any<System.Collections.Generic.IEnumerable<NuGet.Configuration.PackageSource>>(), Any<bool>()));
        Try(() => _ = new global::NuGet.Configuration.PackageSourceProvider(Any<NuGet.Configuration.ISettings>(), Any<bool>()));
        Try(() => { System.EventHandler? handler = static (_, _) => { }; Any<NuGet.Configuration.PackageSourceProvider>().PackageSourcesChanged += handler; Any<NuGet.Configuration.PackageSourceProvider>().PackageSourcesChanged -= handler; });
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().RemovePackageSource(Any<string>()));
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().SaveActivePackageSource(Any<NuGet.Configuration.PackageSource>()));
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().SaveAuditSources(Any<System.Collections.Generic.IEnumerable<NuGet.Configuration.PackageSource>>()));
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().SavePackageSources(Any<System.Collections.Generic.IEnumerable<NuGet.Configuration.PackageSource>>()));
        Try(() => _ = Any<NuGet.Configuration.PackageSourceProvider>().Settings);
        Try(() => Any<NuGet.Configuration.PackageSourceProvider>().UpdatePackageSource(Any<NuGet.Configuration.PackageSource>(), Any<bool>(), Any<bool>()));
        Try(() => _ = global::NuGet.Configuration.PackageSourceProvider.LoadPackageSources(Any<NuGet.Configuration.ISettings>()));
    }

    private static void Exercise_NuGet_Configuration_ProxyCache()
    {
        _ = typeof(global::NuGet.Configuration.ProxyCache);
        Try(() => _ = Any<NuGet.Configuration.ProxyCache>().GetCredential(Any<System.Uri>(), Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.ProxyCache>().GetProxy(Any<System.Uri>()));
        Try(() => _ = Any<NuGet.Configuration.ProxyCache>().GetUserConfiguredProxy());
        Try(() => _ = new global::NuGet.Configuration.ProxyCache(Any<NuGet.Configuration.ISettings>(), Any<NuGet.Common.IEnvironmentVariableReader>()));
        Try(() => Any<NuGet.Configuration.ProxyCache>().UpdateCredential(Any<System.Uri>(), Any<System.Net.NetworkCredential>()));
        Try(() => _ = Any<NuGet.Configuration.ProxyCache>().Version);
        Try(() => _ = global::NuGet.Configuration.ProxyCache.Instance);
    }

    private static void Exercise_NuGet_Configuration_RepositoryItem()
    {
        _ = typeof(global::NuGet.Configuration.RepositoryItem);
        Try(() => _ = Any<NuGet.Configuration.RepositoryItem>().Name);
        Try(() => Any<NuGet.Configuration.RepositoryItem>().Name = Any<string>());
        Try(() => _ = Any<NuGet.Configuration.RepositoryItem>().Owners);
        Try(() => _ = new global::NuGet.Configuration.RepositoryItem(Any<string>(), Any<string>(), Any<NuGet.Configuration.CertificateItem[]>()));
        Try(() => _ = new global::NuGet.Configuration.RepositoryItem(Any<string>(), Any<string>(), Any<string?>(), Any<NuGet.Configuration.CertificateItem[]>()));
        Try(() => _ = Any<NuGet.Configuration.RepositoryItem>().ServiceIndex);
        Try(() => _ = Any<NuGet.Configuration.RepositoryItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.RepositoryItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.RepositoryItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.RepositoryItem>().GetHashCode());
    }

    private static void Exercise_NuGet_Configuration_SettingBase()
    {
        _ = typeof(global::NuGet.Configuration.SettingBase);
        Try(() => _ = new DerivedSettingBase());
        Try(() => _ = new DerivedSettingBase().Clone());
        Try(() => _ = new DerivedSettingBase().IsEmpty());
    }

    private static void Exercise_NuGet_Configuration_SettingElement()
    {
        _ = typeof(global::NuGet.Configuration.SettingElement);
        Try(() => new DerivedSettingElement().ExposeAddAttribute(Any<string>(), Any<string>()));
        Try(() => new DerivedSettingElement().ExposeAddOrUpdateAttribute(Any<string>(), Any<string?>()));
        Try(() => _ = new DerivedSettingElement().ConfigPath);
        Try(() => _ = new DerivedSettingElement().MutableAttributesAccessor);
        Try(() => _ = new DerivedSettingElement());
        Try(() => _ = new DerivedSettingElement(Any<System.Collections.Generic.IReadOnlyDictionary<string, string>>()));
        Try(() => _ = new DerivedSettingElement().ElementName);
        Try(() => _ = new DerivedSettingElement().IsEmpty());
        Try(() => _ = new DerivedSettingElement().AllowedAttributesAccessor);
        Try(() => _ = new DerivedSettingElement().AllowedValuesAccessor);
        Try(() => _ = new DerivedSettingElement().DisallowedValuesAccessor);
        Try(() => _ = new DerivedSettingElement().RequiredAttributesAccessor);
    }

    private static void Exercise_NuGet_Configuration_SettingElementType()
    {
        _ = typeof(global::NuGet.Configuration.SettingElementType);
        _ = global::NuGet.Configuration.SettingElementType.ActivePackageSource;
        _ = global::NuGet.Configuration.SettingElementType.Add;
        _ = global::NuGet.Configuration.SettingElementType.AuditSources;
        _ = global::NuGet.Configuration.SettingElementType.Author;
        _ = global::NuGet.Configuration.SettingElementType.BindingRedirects;
        _ = global::NuGet.Configuration.SettingElementType.Certificate;
        _ = global::NuGet.Configuration.SettingElementType.Clear;
        _ = global::NuGet.Configuration.SettingElementType.Config;
        _ = global::NuGet.Configuration.SettingElementType.Configuration;
        _ = global::NuGet.Configuration.SettingElementType.FileCert;
        _ = global::NuGet.Configuration.SettingElementType.Owners;
        _ = global::NuGet.Configuration.SettingElementType.Package;
        _ = global::NuGet.Configuration.SettingElementType.PackageManagement;
        _ = global::NuGet.Configuration.SettingElementType.PackageRestore;
        _ = global::NuGet.Configuration.SettingElementType.PackageSource;
        _ = global::NuGet.Configuration.SettingElementType.PackageSourceCredentials;
        _ = global::NuGet.Configuration.SettingElementType.PackageSourceMapping;
        _ = global::NuGet.Configuration.SettingElementType.PackageSources;
        _ = global::NuGet.Configuration.SettingElementType.Repository;
        _ = global::NuGet.Configuration.SettingElementType.StoreCert;
        _ = global::NuGet.Configuration.SettingElementType.Unknown;
    }

    private static void Exercise_NuGet_Configuration_SettingItem()
    {
        _ = typeof(global::NuGet.Configuration.SettingItem);
        Try(() => _ = new DerivedSettingItem().GetAttributes());
        Try(() => _ = new DerivedSettingItem());
        Try(() => _ = new DerivedSettingItem(Any<System.Collections.Generic.IReadOnlyDictionary<string, string>>()));
        Try(() => _ = new DerivedSettingItem().CanHaveChildrenAccessor);
    }

    private static void Exercise_NuGet_Configuration_SettingSection()
    {
        _ = typeof(global::NuGet.Configuration.SettingSection);
        Try(() => _ = new DerivedSettingSection().GetFirstItemWithAttribute<global::NuGet.Configuration.SettingItem>(Any<string>(), Any<string>()));
        Try(() => _ = new DerivedSettingSection().Items);
        Try(() => _ = new DerivedSettingSection(Any<string>(), Any<System.Collections.Generic.IReadOnlyDictionary<string, string>>(), Any<System.Collections.Generic.IEnumerable<global::NuGet.Configuration.SettingItem>>()));
        Try(() => _ = new DerivedSettingSection().Equals(Any<object?>()));
        Try(() => _ = new DerivedSettingSection().GetHashCode());
    }

    private static void Exercise_NuGet_Configuration_SettingText()
    {
        _ = typeof(global::NuGet.Configuration.SettingText);
        Try(() => _ = new global::NuGet.Configuration.SettingText(Any<string>()));
        Try(() => _ = Any<NuGet.Configuration.SettingText>().Value);
        Try(() => Any<NuGet.Configuration.SettingText>().Value = Any<string>());
        Try(() => _ = Any<NuGet.Configuration.SettingText>().Clone());
        Try(() => _ = Any<NuGet.Configuration.SettingText>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.SettingText>().GetHashCode());
        Try(() => _ = Any<NuGet.Configuration.SettingText>().IsEmpty());
    }

    private static void Exercise_NuGet_Configuration_Settings()
    {
        _ = typeof(global::NuGet.Configuration.Settings);
        Try(() => Any<NuGet.Configuration.Settings>().AddOrUpdate(Any<string>(), Any<NuGet.Configuration.SettingItem>()));
        Try(() => _ = Any<NuGet.Configuration.Settings>().GetAllSettingSections());
        Try(() => _ = Any<NuGet.Configuration.Settings>().GetConfigFilePaths());
        Try(() => _ = Any<NuGet.Configuration.Settings>().GetConfigRoots());
        Try(() => _ = Any<NuGet.Configuration.Settings>().GetSection(Any<string>()));
        Try(() => Any<NuGet.Configuration.Settings>().Remove(Any<string>(), Any<NuGet.Configuration.SettingItem>()));
        Try(() => Any<NuGet.Configuration.Settings>().SaveToDisk());
        Try(() => _ = new global::NuGet.Configuration.Settings(Any<string>()));
        Try(() => _ = new global::NuGet.Configuration.Settings(Any<string>(), Any<string>()));
        Try(() => _ = new global::NuGet.Configuration.Settings(Any<string>(), Any<string>(), Any<bool>()));
        Try(() => { System.EventHandler? handler = static (_, _) => { }; Any<NuGet.Configuration.Settings>().SettingsChanged += handler; Any<NuGet.Configuration.Settings>().SettingsChanged -= handler; });
        Try(() => _ = global::NuGet.Configuration.Settings.ApplyEnvironmentTransform(Any<string>()));
        Try(() => _ = global::NuGet.Configuration.Settings.GetFileNameAndItsRoot(Any<string>(), Any<string>()));
        Try(() => _ = global::NuGet.Configuration.Settings.LoadDefaultSettings(Any<string?>()));
        Try(() => _ = global::NuGet.Configuration.Settings.LoadDefaultSettings(Any<string?>(), Any<string?>(), Any<NuGet.Configuration.IMachineWideSettings?>()));
        Try(() => _ = global::NuGet.Configuration.Settings.LoadDefaultSettings(Any<string?>(), Any<string?>(), Any<NuGet.Configuration.IMachineWideSettings?>(), Any<NuGet.Configuration.SettingsLoadingContext?>()));
        Try(() => _ = global::NuGet.Configuration.Settings.LoadImmutableSettingsGivenConfigPaths(Any<System.Collections.Generic.IList<string>?>(), Any<NuGet.Configuration.SettingsLoadingContext>()));
        Try(() => _ = global::NuGet.Configuration.Settings.LoadMachineWideSettings(Any<string>(), Any<string[]>()));
        Try(() => _ = global::NuGet.Configuration.Settings.LoadSettingsGivenConfigPaths(Any<System.Collections.Generic.IList<string>>()));
        Try(() => _ = global::NuGet.Configuration.Settings.LoadSpecificSettings(Any<string?>(), Any<string>()));
        Try(() => _ = global::NuGet.Configuration.Settings.DefaultSettingsFileName);
        Try(() => _ = global::NuGet.Configuration.Settings.OrderedSettingsFileNames);
        Try(() => _ = global::NuGet.Configuration.Settings.SupportedMachineWideConfigExtension);
    }

    private static void Exercise_NuGet_Configuration_SettingsGroup_T()
    {
        _ = typeof(global::NuGet.Configuration.SettingsGroup<global::NuGet.Configuration.SettingItem>);
        Try(() => _ = new DerivedSettingsGroup().ChildrenAccessor);
        Try(() => _ = new DerivedSettingsGroup(Any<string>()));
        Try(() => _ = new DerivedSettingsGroup(Any<string>(), Any<System.Collections.Generic.IReadOnlyDictionary<string, string>>(), Any<System.Collections.Generic.IEnumerable<global::NuGet.Configuration.SettingItem>>()));
        Try(() => _ = new DerivedSettingsGroup().TryGetChildAccessor(new DerivedSettingItem(), out global::NuGet.Configuration.SettingItem? currentChild));
        Try(() => _ = new DerivedSettingsGroup().ElementName);
        Try(() => _ = new DerivedSettingsGroup().IsEmpty());
        Try(() => _ = new DerivedSettingsGroup().CanBeClearedAccessor);
    }

    private static void Exercise_NuGet_Configuration_SettingsLoadingContext()
    {
        _ = typeof(global::NuGet.Configuration.SettingsLoadingContext);
        Try(() => Any<NuGet.Configuration.SettingsLoadingContext>().Dispose());
        Try(() => _ = new global::NuGet.Configuration.SettingsLoadingContext());
    }

    private static void Exercise_NuGet_Configuration_SettingsUtility()
    {
        _ = typeof(global::NuGet.Configuration.SettingsUtility);
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.DeleteConfigValue(Any<NuGet.Configuration.ISettings>(), Any<string>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.DeleteValue(Any<NuGet.Configuration.ISettings>(), Any<string>(), Any<string>(), Any<string>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetConfigValue(Any<NuGet.Configuration.ISettings>(), Any<string>(), Any<bool>(), Any<bool>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetDecryptedValueForAddItem(Any<NuGet.Configuration.ISettings>(), Any<string>(), Any<string>(), Any<bool>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetDefaultPushSource(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetEnabledSources(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetFallbackPackageFolders(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetGlobalPackagesFolder(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetHttpCacheFolder());
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetMaxHttpRequest(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetPluginsCacheFolder());
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetRepositoryPath(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetRevocationMode(Any<NuGet.Common.IEnvironmentVariableReader?>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetSignatureValidationMode(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetUpdatePackageLastAccessTimeEnabledStatus(Any<NuGet.Configuration.ISettings>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.GetValueForAddItem(Any<NuGet.Configuration.ISettings>(), Any<string>(), Any<string>(), Any<bool>()));
        Try(() => global::NuGet.Configuration.SettingsUtility.SetConfigValue(Any<NuGet.Configuration.ISettings>(), Any<string>(), Any<string?>(), Any<bool>()));
        Try(() => global::NuGet.Configuration.SettingsUtility.SetEncryptedValueForAddItem(Any<NuGet.Configuration.ISettings>(), Any<string>(), Any<string>(), Any<string?>()));
        Try(() => _ = global::NuGet.Configuration.SettingsUtility.DefaultGlobalPackagesFolderPath);
    }

    private static void Exercise_NuGet_Configuration_SourceItem()
    {
        _ = typeof(global::NuGet.Configuration.SourceItem);
        Try(() => _ = Any<NuGet.Configuration.SourceItem>().AllowInsecureConnections);
        Try(() => Any<NuGet.Configuration.SourceItem>().AllowInsecureConnections = Any<string?>());
        Try(() => _ = Any<NuGet.Configuration.SourceItem>().DisableTLSCertificateValidation);
        Try(() => Any<NuGet.Configuration.SourceItem>().DisableTLSCertificateValidation = Any<string?>());
        Try(() => _ = Any<NuGet.Configuration.SourceItem>().ProtocolVersion);
        Try(() => Any<NuGet.Configuration.SourceItem>().ProtocolVersion = Any<string?>());
        Try(() => _ = new global::NuGet.Configuration.SourceItem(Any<string>(), Any<string>()));
        Try(() => _ = new global::NuGet.Configuration.SourceItem(Any<string>(), Any<string>(), Any<string?>()));
        Try(() => _ = new global::NuGet.Configuration.SourceItem(Any<string>(), Any<string>(), Any<string?>(), Any<string?>()));
        Try(() => _ = new global::NuGet.Configuration.SourceItem(Any<string>(), Any<string>(), Any<string?>(), Any<string?>(), Any<string?>()));
        Try(() => _ = Any<NuGet.Configuration.SourceItem>().Clone());
    }

    private static void Exercise_NuGet_Configuration_StoreClientCertItem()
    {
        _ = typeof(global::NuGet.Configuration.StoreClientCertItem);
        Try(() => _ = Any<NuGet.Configuration.StoreClientCertItem>().FindType);
        Try(() => _ = Any<NuGet.Configuration.StoreClientCertItem>().FindValue);
        Try(() => _ = new global::NuGet.Configuration.StoreClientCertItem(Any<string>(), Any<string>(), Any<System.Security.Cryptography.X509Certificates.StoreLocation?>(), Any<System.Security.Cryptography.X509Certificates.StoreName?>(), Any<System.Security.Cryptography.X509Certificates.X509FindType?>()));
        Try(() => _ = Any<NuGet.Configuration.StoreClientCertItem>().StoreLocation);
        Try(() => _ = Any<NuGet.Configuration.StoreClientCertItem>().StoreName);
        Try(() => Any<NuGet.Configuration.StoreClientCertItem>().Update(Any<string?>(), Any<System.Security.Cryptography.X509Certificates.StoreLocation?>(), Any<System.Security.Cryptography.X509Certificates.StoreName?>(), Any<System.Security.Cryptography.X509Certificates.X509FindType?>()));
        Try(() => _ = Any<NuGet.Configuration.StoreClientCertItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.StoreClientCertItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.StoreClientCertItem>().Search());
        Try(() => _ = global::NuGet.Configuration.StoreClientCertItem.GetString(Any<System.Security.Cryptography.X509Certificates.StoreLocation>()));
        Try(() => _ = global::NuGet.Configuration.StoreClientCertItem.GetString(Any<System.Security.Cryptography.X509Certificates.StoreName>()));
        Try(() => _ = global::NuGet.Configuration.StoreClientCertItem.GetString(Any<System.Security.Cryptography.X509Certificates.X509FindType>()));
    }

    private static void Exercise_NuGet_Configuration_TrustedSignerItem()
    {
        _ = typeof(global::NuGet.Configuration.TrustedSignerItem);
        Try(() => _ = new DerivedTrustedSignerItem().Certificates);
        Try(() => new DerivedTrustedSignerItem().SetNameAccessor(Any<string>()));
        Try(() => _ = new DerivedTrustedSignerItem(Any<string>(), Any<System.Collections.Generic.IEnumerable<global::NuGet.Configuration.CertificateItem>>()));
        Try(() => _ = new DerivedTrustedSignerItem().CanHaveChildrenAccessor);
        Try(() => _ = new DerivedTrustedSignerItem().Name);
    }

    private static void Exercise_NuGet_Configuration_UnknownItem()
    {
        _ = typeof(global::NuGet.Configuration.UnknownItem);
        Try(() => _ = Any<NuGet.Configuration.UnknownItem>().Children);
        Try(() => _ = new global::NuGet.Configuration.UnknownItem(Any<string>(), Any<System.Collections.Generic.IReadOnlyDictionary<string, string>?>(), Any<System.Collections.Generic.IEnumerable<NuGet.Configuration.SettingBase>?>()));
        Try(() => _ = Any<NuGet.Configuration.UnknownItem>().Clone());
        Try(() => _ = Any<NuGet.Configuration.UnknownItem>().ElementName);
        Try(() => _ = Any<NuGet.Configuration.UnknownItem>().Equals(Any<object?>()));
        Try(() => _ = Any<NuGet.Configuration.UnknownItem>().GetHashCode());
        Try(() => _ = Any<NuGet.Configuration.UnknownItem>().IsEmpty());
    }

    private static void Exercise_NuGet_Configuration_VirtualSettingSection()
    {
        _ = typeof(global::NuGet.Configuration.VirtualSettingSection);
        Try(() => _ = CreateVirtualSettingSection().Clone());
    }

    private static void Exercise_NuGet_Configuration_WebProxy()
    {
        _ = typeof(global::NuGet.Configuration.WebProxy);
        Try(() => _ = Any<NuGet.Configuration.WebProxy>().BypassList);
        Try(() => Any<NuGet.Configuration.WebProxy>().BypassList = Any<System.Collections.Generic.IReadOnlyList<string>>());
        Try(() => _ = Any<NuGet.Configuration.WebProxy>().Credentials);
        Try(() => Any<NuGet.Configuration.WebProxy>().Credentials = Any<System.Net.ICredentials?>());
        Try(() => _ = Any<NuGet.Configuration.WebProxy>().GetProxy(Any<System.Uri>()));
        Try(() => _ = Any<NuGet.Configuration.WebProxy>().IsBypassed(Any<System.Uri>()));
        Try(() => _ = Any<NuGet.Configuration.WebProxy>().ProxyAddress);
        Try(() => _ = new global::NuGet.Configuration.WebProxy(Any<System.Uri>()));
        Try(() => _ = new global::NuGet.Configuration.WebProxy(Any<string>()));
    }

    private static void Exercise_NuGet_Configuration_XPlatMachineWideSetting()
    {
        _ = typeof(global::NuGet.Configuration.XPlatMachineWideSetting);
        Try(() => _ = Any<NuGet.Configuration.XPlatMachineWideSetting>().Settings);
        Try(() => _ = new global::NuGet.Configuration.XPlatMachineWideSetting());
    }

    private sealed class DerivedSettingBase : SettingBase
    {
        public override SettingBase Clone() => new DerivedSettingBase();

        public override bool IsEmpty() => false;
    }

    private sealed class DerivedSettingElement : SettingElement
    {
        public DerivedSettingElement()
        {
        }

        public DerivedSettingElement(IReadOnlyDictionary<string, string>? attributes)
            : base(attributes)
        {
        }

        public IReadOnlyCollection<string>? AllowedAttributesAccessor => AllowedAttributes;

        public IReadOnlyDictionary<string, IReadOnlyCollection<string>>? AllowedValuesAccessor => AllowedValues;

        public IReadOnlyDictionary<string, IReadOnlyCollection<string>>? DisallowedValuesAccessor => DisallowedValues;

        public Dictionary<string, string> MutableAttributesAccessor => MutableAttributes;

        public IReadOnlyCollection<string>? RequiredAttributesAccessor => RequiredAttributes;

        public override string ElementName => "derivedSettingElement";

        public override SettingBase Clone() => new DerivedSettingElement();

        public void ExposeAddAttribute(string attributeName, string value) => AddAttribute(attributeName, value);

        public void ExposeAddOrUpdateAttribute(string attributeName, string? value) => AddOrUpdateAttribute(attributeName, value);
    }

    private sealed class DerivedSettingItem : SettingItem
    {
        public DerivedSettingItem()
        {
        }

        public DerivedSettingItem(IReadOnlyDictionary<string, string>? attributes)
            : base(attributes)
        {
        }

        public bool CanHaveChildrenAccessor => CanHaveChildren;

        public override string ElementName => "derivedSettingItem";

        public override SettingBase Clone() => new DerivedSettingItem();
    }

    private sealed class DerivedClientCertItem : ClientCertItem
    {
        public DerivedClientCertItem()
            : base("source")
        {
        }

        public DerivedClientCertItem(string packageSource)
            : base(packageSource)
        {
        }

        public bool CanHaveChildrenAccessor => CanHaveChildren;

        public override string ElementName => "derivedClientCertItem";

        public override SettingBase Clone() => new DerivedClientCertItem();

        public override IEnumerable<X509Certificate> Search() => Array.Empty<X509Certificate>();

        public void SetPackageSourceAccessor(string value) => SetPackageSource(value);
    }

    private sealed class DerivedSettingsGroup : SettingsGroup<SettingItem>
    {
        public DerivedSettingsGroup()
            : base("derivedSettingsGroup", attributes: null, children: new SettingItem[] { new DerivedSettingItem() })
        {
        }

        public DerivedSettingsGroup(string name)
            : base(name)
        {
        }

        public DerivedSettingsGroup(string name, IReadOnlyDictionary<string, string>? attributes, IEnumerable<SettingItem>? children)
            : base(name, attributes, children)
        {
        }

        public bool CanBeClearedAccessor => CanBeCleared;

        public IList<SettingItem> ChildrenAccessor => Children;

        public override SettingBase Clone() => new DerivedSettingsGroup(ElementName, attributes: null, children: Children);

        public bool TryGetChildAccessor(SettingItem expectedChild, out SettingItem? currentChild) => TryGetChild(expectedChild, out currentChild);
    }

    private sealed class DerivedSettingSection : SettingSection
    {
        public DerivedSettingSection()
            : base("derivedSettingSection", attributes: null, children: new SettingItem[] { new DerivedSettingItem() })
        {
        }

        public DerivedSettingSection(string name, IReadOnlyDictionary<string, string>? attributes, IEnumerable<SettingItem>? children)
            : base(name, attributes, children)
        {
        }

        public override SettingBase Clone() => new DerivedSettingSection(ElementName, attributes: null, children: Items);
    }

    private sealed class DerivedTrustedSignerItem : TrustedSignerItem
    {
        public DerivedTrustedSignerItem()
            : base("derivedTrustedSigner", new[] { new CertificateItem("fingerprint", HashAlgorithmName.SHA256) })
        {
        }

        public DerivedTrustedSignerItem(string name, IEnumerable<CertificateItem> certificates)
            : base(name, certificates)
        {
        }

        public bool CanHaveChildrenAccessor => CanHaveChildren;

        public override string ElementName => "derivedTrustedSignerItem";

        public override SettingBase Clone() => new DerivedTrustedSignerItem();

        public void SetNameAccessor(string value) => SetName(value);
    }

    private sealed class DerivedNuGetConfigurationException : NuGetConfigurationException
    {
        public DerivedNuGetConfigurationException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    private sealed class DerivedAddItem : AddItem
    {
        public DerivedAddItem()
            : base("key", "value")
        {
        }

        public IReadOnlyDictionary<string, IReadOnlyCollection<string>> DisallowedValuesAccessor => DisallowedValues;

        public IReadOnlyCollection<string> RequiredAttributesAccessor => RequiredAttributes;
    }

    private sealed class DerivedPackageSourceMappingSourceItem : PackageSourceMappingSourceItem
    {
        public DerivedPackageSourceMappingSourceItem()
            : base("source", new[] { new PackagePatternItem("pattern") })
        {
        }

        public bool CanHaveChildrenAccessor => CanHaveChildren;

        public IReadOnlyCollection<string> RequiredAttributesAccessor => RequiredAttributes;

        public void SetKeyAccessor(string value) => SetKey(value);
    }
}
