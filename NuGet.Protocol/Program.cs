// This app exists solely to validate AOT compatibility of NuGet.Protocol.
// The TrimmerRootAssembly items in the .csproj force the linker to analyze all
// types and members in the assembly, surfacing any IL2xxx/IL3xxx warnings.
// Run: dotnet publish -c Release
#pragma warning disable

NuGetProtocolApiExerciser.ExerciseAll();

public static class NuGetProtocolApiExerciser
{
    public static void ExerciseAll() { ExerciseNuGetProtocol(); }

    private static void ExerciseNuGetProtocol()
    {
        ExerciseNamespace_NuGet_Protocol();
        ExerciseNamespace_NuGet_Protocol_Core_Types();
        ExerciseNamespace_NuGet_Protocol_Events();
        ExerciseNamespace_NuGet_Protocol_LocalRepositories();
        ExerciseNamespace_NuGet_Protocol_Model();
        ExerciseNamespace_NuGet_Protocol_Plugins();
        ExerciseNamespace_NuGet_Protocol_Providers();
        ExerciseNamespace_NuGet_Protocol_Resources();
        ExerciseNamespace_NuGet_Protocol_VisualStudio();
        ExerciseNamespace_NuGet_Repositories();
    }

    private static void ExerciseNamespace_NuGet_Protocol()
    {
        ExerciseType_0000_NuGet_Protocol_AlternatePackageMetadata();
        ExerciseType_0001_NuGet_Protocol_AmbientAuthenticationState();
        ExerciseType_0002_NuGet_Protocol_AutoCompleteResourceV2Feed();
        ExerciseType_0003_NuGet_Protocol_AutoCompleteResourceV2FeedProvider();
        ExerciseType_0004_NuGet_Protocol_AutoCompleteResourceV3();
        ExerciseType_0005_NuGet_Protocol_AutoCompleteResourceV3Provider();
        ExerciseType_0006_NuGet_Protocol_CachingSourceProvider();
        ExerciseType_0007_NuGet_Protocol_CachingUtility();
        ExerciseType_0061_NuGet_Protocol_DependencyInfoResourceV2Feed();
        ExerciseType_0062_NuGet_Protocol_DependencyInfoResourceV2FeedProvider();
        ExerciseType_0063_NuGet_Protocol_DependencyInfoResourceV3();
        ExerciseType_0064_NuGet_Protocol_DependencyInfoResourceV3Provider();
        ExerciseType_0065_NuGet_Protocol_DownloadResourcePlugin();
        ExerciseType_0066_NuGet_Protocol_DownloadResourcePluginProvider();
        ExerciseType_0067_NuGet_Protocol_DownloadResourceV2Feed();
        ExerciseType_0068_NuGet_Protocol_DownloadResourceV2FeedProvider();
        ExerciseType_0069_NuGet_Protocol_DownloadResourceV3();
        ExerciseType_0070_NuGet_Protocol_DownloadResourceV3Provider();
        ExerciseType_0071_NuGet_Protocol_DownloadTimeoutStream();
        ExerciseType_0072_NuGet_Protocol_DownloadTimeoutStreamContent();
        ExerciseType_0083_NuGet_Protocol_FactoryExtensionsV3();
        ExerciseType_0084_NuGet_Protocol_FeedType();
        ExerciseType_0085_NuGet_Protocol_FeedTypePackageSource();
        ExerciseType_0086_NuGet_Protocol_FeedTypeResource();
        ExerciseType_0087_NuGet_Protocol_FeedTypeResourceProvider();
        ExerciseType_0088_NuGet_Protocol_FeedTypeUtility();
        ExerciseType_0089_NuGet_Protocol_FindLocalPackagesResource();
        ExerciseType_0090_NuGet_Protocol_FindLocalPackagesResourcePackagesConfig();
        ExerciseType_0091_NuGet_Protocol_FindLocalPackagesResourcePackagesConfigProvider();
        ExerciseType_0092_NuGet_Protocol_FindLocalPackagesResourceUnzipped();
        ExerciseType_0093_NuGet_Protocol_FindLocalPackagesResourceUnzippedProvider();
        ExerciseType_0094_NuGet_Protocol_FindLocalPackagesResourceV2();
        ExerciseType_0095_NuGet_Protocol_FindLocalPackagesResourceV2Provider();
        ExerciseType_0096_NuGet_Protocol_FindLocalPackagesResourceV3();
        ExerciseType_0097_NuGet_Protocol_FindLocalPackagesResourceV3Provider();
        ExerciseType_0098_NuGet_Protocol_FindPackagesByIdNupkgDownloader();
        ExerciseType_0099_NuGet_Protocol_FingerprintsConverter();
        ExerciseType_0100_NuGet_Protocol_GetDownloadResultUtility();
        ExerciseType_0101_NuGet_Protocol_GlobalPackagesFolderUtility();
        ExerciseType_0102_NuGet_Protocol_HttpCacheResult();
        ExerciseType_0103_NuGet_Protocol_HttpCacheUtility();
        ExerciseType_0104_NuGet_Protocol_HttpFileSystemBasedFindPackageByIdResource();
        ExerciseType_0105_NuGet_Protocol_HttpFileSystemBasedFindPackageByIdResourceProvider();
        ExerciseType_0106_NuGet_Protocol_HttpHandlerResourceV3();
        ExerciseType_0107_NuGet_Protocol_HttpHandlerResourceV3Provider();
        ExerciseType_0108_NuGet_Protocol_HttpRequestMessageConfiguration();
        ExerciseType_0109_NuGet_Protocol_HttpRequestMessageExtensions();
        ExerciseType_0110_NuGet_Protocol_HttpRequestMessageFactory();
        ExerciseType_0111_NuGet_Protocol_HttpResponseMessageExtensions();
        ExerciseType_0112_NuGet_Protocol_HttpRetryHandler();
        ExerciseType_0113_NuGet_Protocol_HttpRetryHandlerRequest();
        ExerciseType_0114_NuGet_Protocol_HttpSource();
        ExerciseType_0115_NuGet_Protocol_HttpSourceAuthenticationHandler();
        ExerciseType_0116_NuGet_Protocol_HttpSourceCachedRequest();
        ExerciseType_0117_NuGet_Protocol_HttpSourceCredentials();
        ExerciseType_0118_NuGet_Protocol_HttpSourceException();
        ExerciseType_0119_NuGet_Protocol_HttpSourceRequest();
        ExerciseType_0120_NuGet_Protocol_HttpSourceResource();
        ExerciseType_0121_NuGet_Protocol_HttpSourceResourceProvider();
        ExerciseType_0122_NuGet_Protocol_HttpSourceResult();
        ExerciseType_0123_NuGet_Protocol_HttpSourceResultStatus();
        ExerciseType_0124_NuGet_Protocol_HttpStreamValidation();
        ExerciseType_0125_NuGet_Protocol_IHttpRetryHandler();
        ExerciseType_0126_NuGet_Protocol_IThrottle();
        ExerciseType_0127_NuGet_Protocol_IV2FeedParser();
        ExerciseType_0128_NuGet_Protocol_IVulnerabilityInfoResource();
        ExerciseType_0129_NuGet_Protocol_InvalidCacheProtocolException();
        ExerciseType_0130_NuGet_Protocol_JsonExtensions();
        ExerciseType_0131_NuGet_Protocol_JsonProperties();
        ExerciseType_0132_NuGet_Protocol_LegacyFeedCapabilityResourceV2Feed();
        ExerciseType_0133_NuGet_Protocol_LocalAutoCompleteResource();
        ExerciseType_0134_NuGet_Protocol_LocalAutoCompleteResourceProvider();
        ExerciseType_0135_NuGet_Protocol_LocalDependencyInfoResource();
        ExerciseType_0136_NuGet_Protocol_LocalDependencyInfoResourceProvider();
        ExerciseType_0137_NuGet_Protocol_LocalDownloadResource();
        ExerciseType_0138_NuGet_Protocol_LocalDownloadResourceProvider();
        ExerciseType_0139_NuGet_Protocol_LocalFolderUtility();
        ExerciseType_0140_NuGet_Protocol_LocalMetadataResource();
        ExerciseType_0141_NuGet_Protocol_LocalMetadataResourceProvider();
        ExerciseType_0142_NuGet_Protocol_LocalPackageArchiveDownloader();
        ExerciseType_0143_NuGet_Protocol_LocalPackageFileCache();
        ExerciseType_0144_NuGet_Protocol_LocalPackageInfo();
        ExerciseType_0145_NuGet_Protocol_LocalPackageListResource();
        ExerciseType_0146_NuGet_Protocol_LocalPackageMetadataResource();
        ExerciseType_0147_NuGet_Protocol_LocalPackageMetadataResourceProvider();
        ExerciseType_0148_NuGet_Protocol_LocalPackageSearchMetadata();
        ExerciseType_0149_NuGet_Protocol_LocalPackageSearchResource();
        ExerciseType_0150_NuGet_Protocol_LocalPackageSearchResourceProvider();
        ExerciseType_0152_NuGet_Protocol_LocalV2FindPackageByIdResource();
        ExerciseType_0153_NuGet_Protocol_LocalV2FindPackageByIdResourceProvider();
        ExerciseType_0154_NuGet_Protocol_LocalV3FindPackageByIdResource();
        ExerciseType_0155_NuGet_Protocol_LocalV3FindPackageByIdResourceProvider();
        ExerciseType_0156_NuGet_Protocol_MetadataFieldConverter();
        ExerciseType_0157_NuGet_Protocol_MetadataReferenceCache();
        ExerciseType_0158_NuGet_Protocol_MetadataResourceV2Feed();
        ExerciseType_0159_NuGet_Protocol_MetadataResourceV2FeedProvider();
        ExerciseType_0160_NuGet_Protocol_MetadataResourceV3();
        ExerciseType_0161_NuGet_Protocol_MetadataResourceV3Provider();
        ExerciseType_0165_NuGet_Protocol_NuGetVersionConverter();
        ExerciseType_0166_NuGet_Protocol_NullThrottle();
        ExerciseType_0167_NuGet_Protocol_ODataServiceDocumentResourceV2();
        ExerciseType_0168_NuGet_Protocol_ODataServiceDocumentResourceV2Provider();
        ExerciseType_0170_NuGet_Protocol_PackageDeprecationMetadata();
        ExerciseType_0171_NuGet_Protocol_PackageDetailsUriResourceV3();
        ExerciseType_0172_NuGet_Protocol_PackageDetailsUriResourceV3Provider();
        ExerciseType_0173_NuGet_Protocol_PackageMetadataResourceV2Feed();
        ExerciseType_0174_NuGet_Protocol_PackageMetadataResourceV2FeedProvider();
        ExerciseType_0175_NuGet_Protocol_PackageMetadataResourceV3();
        ExerciseType_0176_NuGet_Protocol_PackageMetadataResourceV3Provider();
        ExerciseType_0177_NuGet_Protocol_PackageNotFoundProtocolException();
        ExerciseType_0178_NuGet_Protocol_PackageSearchMetadata();
        ExerciseType_0179_NuGet_Protocol_PackageSearchMetadataRegistration();
        ExerciseType_0180_NuGet_Protocol_PackageSearchMetadataV2Feed();
        ExerciseType_0181_NuGet_Protocol_PackageSearchResourceV2Feed();
        ExerciseType_0182_NuGet_Protocol_PackageSearchResourceV2FeedProvider();
        ExerciseType_0183_NuGet_Protocol_PackageSearchResourceV3();
        ExerciseType_0184_NuGet_Protocol_PackageSearchResourceV3Provider();
        ExerciseType_0185_NuGet_Protocol_PackageUpdateResourceV2Provider();
        ExerciseType_0186_NuGet_Protocol_PackageUpdateResourceV3Provider();
        ExerciseType_0187_NuGet_Protocol_PackageVulnerabilityMetadata();
        ExerciseType_0188_NuGet_Protocol_PackageVulnerabilitySeverity();
        ExerciseType_0189_NuGet_Protocol_PluginFindPackageByIdResourceProvider();
        ExerciseType_0289_NuGet_Protocol_ProtocolConstants();
        ExerciseType_0292_NuGet_Protocol_ProxyAuthenticationHandler();
        ExerciseType_0293_NuGet_Protocol_RawSearchResourceV3();
        ExerciseType_0294_NuGet_Protocol_RawSearchResourceV3Provider();
        ExerciseType_0295_NuGet_Protocol_RegistrationResourceV3();
        ExerciseType_0296_NuGet_Protocol_RegistrationResourceV3Provider();
        ExerciseType_0297_NuGet_Protocol_RegistrationUtility();
        ExerciseType_0298_NuGet_Protocol_RemotePackageArchiveDownloader();
        ExerciseType_0299_NuGet_Protocol_RemoteV2FindPackageByIdResource();
        ExerciseType_0300_NuGet_Protocol_RemoteV2FindPackageByIdResourceProvider();
        ExerciseType_0301_NuGet_Protocol_RemoteV3FindPackageByIdResource();
        ExerciseType_0302_NuGet_Protocol_RemoteV3FindPackageByIdResourceProvider();
        ExerciseType_0303_NuGet_Protocol_ReportAbuseResourceV3();
        ExerciseType_0304_NuGet_Protocol_ReportAbuseResourceV3Provider();
        ExerciseType_0305_NuGet_Protocol_RepositoryCertificateInfo();
        ExerciseType_0306_NuGet_Protocol_RepositorySignatureResource();
        ExerciseType_0307_NuGet_Protocol_RepositorySignatureResourceProvider();
        ExerciseType_0310_NuGet_Protocol_SafeBoolConverter();
        ExerciseType_0311_NuGet_Protocol_SafeUriConverter();
        ExerciseType_0312_NuGet_Protocol_SemanticVersionConverter();
        ExerciseType_0313_NuGet_Protocol_SemaphoreSlimThrottle();
        ExerciseType_0314_NuGet_Protocol_ServerWarningLogHandler();
        ExerciseType_0315_NuGet_Protocol_ServiceIndexEntry();
        ExerciseType_0316_NuGet_Protocol_ServiceIndexResourceV3();
        ExerciseType_0317_NuGet_Protocol_ServiceIndexResourceV3Provider();
        ExerciseType_0319_NuGet_Protocol_ServiceTypes();
        ExerciseType_0320_NuGet_Protocol_StreamExtensions();
        ExerciseType_0321_NuGet_Protocol_SymbolPackageUpdateResourceV3Provider();
        ExerciseType_0322_NuGet_Protocol_TimeoutUtility();
        ExerciseType_0323_NuGet_Protocol_TokenStore();
        ExerciseType_0324_NuGet_Protocol_V2FeedListResource();
        ExerciseType_0325_NuGet_Protocol_V2FeedListResourceProvider();
        ExerciseType_0326_NuGet_Protocol_V2FeedPackageInfo();
        ExerciseType_0327_NuGet_Protocol_V2FeedPage();
        ExerciseType_0328_NuGet_Protocol_V2FeedParser();
        ExerciseType_0329_NuGet_Protocol_V2FeedQueryBuilder();
        ExerciseType_0330_NuGet_Protocol_V2FeedUtilities();
        ExerciseType_0331_NuGet_Protocol_V3FeedListResourceProvider();
        ExerciseType_0332_NuGet_Protocol_VersionInfoConverter();
        ExerciseType_0333_NuGet_Protocol_VersionRangeConverter();
    }

    private static void ExerciseNamespace_NuGet_Protocol_Core_Types()
    {
        ExerciseType_0008_NuGet_Protocol_Core_Types_AutoCompleteResource();
        ExerciseType_0009_NuGet_Protocol_Core_Types_DependencyInfoResource();
        ExerciseType_0010_NuGet_Protocol_Core_Types_DownloadResource();
        ExerciseType_0011_NuGet_Protocol_Core_Types_DownloadResourceResult();
        ExerciseType_0012_NuGet_Protocol_Core_Types_DownloadResourceResultStatus();
        ExerciseType_0013_NuGet_Protocol_Core_Types_FatalProtocolException();
        ExerciseType_0014_NuGet_Protocol_Core_Types_FindPackageByIdDependencyInfo();
        ExerciseType_0015_NuGet_Protocol_Core_Types_FindPackageByIdResource();
        ExerciseType_0016_NuGet_Protocol_Core_Types_HttpHandlerResource();
        ExerciseType_0017_NuGet_Protocol_Core_Types_HttpSourceCacheContext();
        ExerciseType_0018_NuGet_Protocol_Core_Types_ILegacyFeedCapabilityResource();
        ExerciseType_0019_NuGet_Protocol_Core_Types_INuGetResource();
        ExerciseType_0020_NuGet_Protocol_Core_Types_INuGetResourceProvider();
        ExerciseType_0021_NuGet_Protocol_Core_Types_IPackageSearchMetadata();
        ExerciseType_0022_NuGet_Protocol_Core_Types_ISourceRepositoryProvider();
        ExerciseType_0023_NuGet_Protocol_Core_Types_LegacyFeedCapabilityResource();
        ExerciseType_0024_NuGet_Protocol_Core_Types_ListResource();
        ExerciseType_0025_NuGet_Protocol_Core_Types_MetadataResource();
        ExerciseType_0026_NuGet_Protocol_Core_Types_NuGetProtocolException();
        ExerciseType_0027_NuGet_Protocol_Core_Types_NuGetResourceProviderPositions();
        ExerciseType_0028_NuGet_Protocol_Core_Types_NuGetTestMode();
        ExerciseType_0029_NuGet_Protocol_Core_Types_NullSourceCacheContext();
        ExerciseType_0030_NuGet_Protocol_Core_Types_OfflineFeedAddContext();
        ExerciseType_0031_NuGet_Protocol_Core_Types_OfflineFeedUtility();
        ExerciseType_0032_NuGet_Protocol_Core_Types_PackageDownloadContext();
        ExerciseType_0033_NuGet_Protocol_Core_Types_PackageMetadataResource();
        ExerciseType_0034_NuGet_Protocol_Core_Types_PackageProgressEventArgs();
        ExerciseType_0035_NuGet_Protocol_Core_Types_PackageSearchMetadataBuilder();
        ExerciseType_0036_NuGet_Protocol_Core_Types_PackageSearchMetadataBuilder_ClonedPackageSearchMetadata();
        ExerciseType_0037_NuGet_Protocol_Core_Types_PackageSearchMetadataExtensions();
        ExerciseType_0038_NuGet_Protocol_Core_Types_PackageSearchResource();
        ExerciseType_0039_NuGet_Protocol_Core_Types_PackageUpdateResource();
        ExerciseType_0040_NuGet_Protocol_Core_Types_PluginFindPackageByIdResource();
        ExerciseType_0041_NuGet_Protocol_Core_Types_PluginResource();
        ExerciseType_0042_NuGet_Protocol_Core_Types_PluginResource_GetPluginResult();
        ExerciseType_0043_NuGet_Protocol_Core_Types_PluginResourceProvider();
        ExerciseType_0044_NuGet_Protocol_Core_Types_RemoteSourceDependencyInfo();
        ExerciseType_0045_NuGet_Protocol_Core_Types_Repository();
        ExerciseType_0046_NuGet_Protocol_Core_Types_Repository_ProviderFactory();
        ExerciseType_0047_NuGet_Protocol_Core_Types_Repository_RepositoryFactory();
        ExerciseType_0048_NuGet_Protocol_Core_Types_ResourceProvider();
        ExerciseType_0049_NuGet_Protocol_Core_Types_RetriableProtocolException();
        ExerciseType_0050_NuGet_Protocol_Core_Types_SearchFilter();
        ExerciseType_0051_NuGet_Protocol_Core_Types_SearchFilterType();
        ExerciseType_0052_NuGet_Protocol_Core_Types_SearchOrderBy();
        ExerciseType_0053_NuGet_Protocol_Core_Types_SourceCacheContext();
        ExerciseType_0054_NuGet_Protocol_Core_Types_SourcePackageDependencyInfo();
        ExerciseType_0055_NuGet_Protocol_Core_Types_SourceRepository();
        ExerciseType_0056_NuGet_Protocol_Core_Types_SourceRepositoryProvider();
        ExerciseType_0057_NuGet_Protocol_Core_Types_SymbolPackageUpdateResourceV3();
        ExerciseType_0058_NuGet_Protocol_Core_Types_UserAgent();
        ExerciseType_0059_NuGet_Protocol_Core_Types_UserAgentStringBuilder();
        ExerciseType_0060_NuGet_Protocol_Core_Types_VersionInfo();
    }

    private static void ExerciseNamespace_NuGet_Protocol_Events()
    {
        ExerciseType_0073_NuGet_Protocol_Events_ProtocolDiagnosticHttpEvent();
        ExerciseType_0074_NuGet_Protocol_Events_ProtocolDiagnosticHttpEventBase();
        ExerciseType_0075_NuGet_Protocol_Events_ProtocolDiagnosticNupkgCopiedEvent();
        ExerciseType_0076_NuGet_Protocol_Events_ProtocolDiagnosticResourceEvent();
        ExerciseType_0077_NuGet_Protocol_Events_ProtocolDiagnosticServiceIndexEntryEvent();
        ExerciseType_0078_NuGet_Protocol_Events_ProtocolDiagnostics();
        ExerciseType_0079_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticHttpEventHandler();
        ExerciseType_0080_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticResourceEventHandler();
        ExerciseType_0081_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticServiceIndexEntryEventHandler();
        ExerciseType_0082_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticsNupkgCopiedEventHandler();
    }

    private static void ExerciseNamespace_NuGet_Protocol_LocalRepositories()
    {
        ExerciseType_0151_NuGet_Protocol_LocalRepositories_LocalPackageListResourceProvider();
    }

    private static void ExerciseNamespace_NuGet_Protocol_Model()
    {
        ExerciseType_0162_NuGet_Protocol_Model_GetVulnerabilityInfoResult();
        ExerciseType_0163_NuGet_Protocol_Model_PackageVulnerabilityInfo();
        ExerciseType_0164_NuGet_Protocol_Model_V3VulnerabilityIndexEntry();
    }

    private static void ExerciseNamespace_NuGet_Protocol_Plugins()
    {
        ExerciseType_0190_NuGet_Protocol_Plugins_AutomaticProgressReporter();
        ExerciseType_0191_NuGet_Protocol_Plugins_CloseRequestHandler();
        ExerciseType_0192_NuGet_Protocol_Plugins_Connection();
        ExerciseType_0193_NuGet_Protocol_Plugins_ConnectionOptions();
        ExerciseType_0194_NuGet_Protocol_Plugins_ConnectionState();
        ExerciseType_0195_NuGet_Protocol_Plugins_CopyFilesInPackageRequest();
        ExerciseType_0196_NuGet_Protocol_Plugins_CopyFilesInPackageResponse();
        ExerciseType_0197_NuGet_Protocol_Plugins_CopyNupkgFileRequest();
        ExerciseType_0198_NuGet_Protocol_Plugins_CopyNupkgFileResponse();
        ExerciseType_0199_NuGet_Protocol_Plugins_Fault();
        ExerciseType_0200_NuGet_Protocol_Plugins_FaultedPluginEventArgs();
        ExerciseType_0201_NuGet_Protocol_Plugins_GetAuthenticationCredentialsRequest();
        ExerciseType_0202_NuGet_Protocol_Plugins_GetAuthenticationCredentialsResponse();
        ExerciseType_0203_NuGet_Protocol_Plugins_GetCredentialsRequest();
        ExerciseType_0204_NuGet_Protocol_Plugins_GetCredentialsRequestHandler();
        ExerciseType_0205_NuGet_Protocol_Plugins_GetCredentialsResponse();
        ExerciseType_0206_NuGet_Protocol_Plugins_GetFilesInPackageRequest();
        ExerciseType_0207_NuGet_Protocol_Plugins_GetFilesInPackageResponse();
        ExerciseType_0208_NuGet_Protocol_Plugins_GetOperationClaimsRequest();
        ExerciseType_0209_NuGet_Protocol_Plugins_GetOperationClaimsResponse();
        ExerciseType_0210_NuGet_Protocol_Plugins_GetPackageHashRequest();
        ExerciseType_0211_NuGet_Protocol_Plugins_GetPackageHashResponse();
        ExerciseType_0212_NuGet_Protocol_Plugins_GetPackageVersionsRequest();
        ExerciseType_0213_NuGet_Protocol_Plugins_GetPackageVersionsResponse();
        ExerciseType_0214_NuGet_Protocol_Plugins_GetServiceIndexRequest();
        ExerciseType_0215_NuGet_Protocol_Plugins_GetServiceIndexRequestHandler();
        ExerciseType_0216_NuGet_Protocol_Plugins_GetServiceIndexResponse();
        ExerciseType_0217_NuGet_Protocol_Plugins_HandshakeRequest();
        ExerciseType_0218_NuGet_Protocol_Plugins_HandshakeResponse();
        ExerciseType_0219_NuGet_Protocol_Plugins_IConnection();
        ExerciseType_0220_NuGet_Protocol_Plugins_IIdGenerator();
        ExerciseType_0221_NuGet_Protocol_Plugins_IMessageDispatcher();
        ExerciseType_0222_NuGet_Protocol_Plugins_IPlugin();
        ExerciseType_0223_NuGet_Protocol_Plugins_IPluginDiscoverer();
        ExerciseType_0224_NuGet_Protocol_Plugins_IPluginManager();
        ExerciseType_0225_NuGet_Protocol_Plugins_IPluginMulticlientUtilities();
        ExerciseType_0226_NuGet_Protocol_Plugins_IPluginProcess();
        ExerciseType_0227_NuGet_Protocol_Plugins_IReceiver();
        ExerciseType_0228_NuGet_Protocol_Plugins_IRequestHandler();
        ExerciseType_0229_NuGet_Protocol_Plugins_IRequestHandlers();
        ExerciseType_0230_NuGet_Protocol_Plugins_IResponseHandler();
        ExerciseType_0231_NuGet_Protocol_Plugins_ISender();
        ExerciseType_0232_NuGet_Protocol_Plugins_InboundRequestContext();
        ExerciseType_0233_NuGet_Protocol_Plugins_InitializeRequest();
        ExerciseType_0234_NuGet_Protocol_Plugins_InitializeResponse();
        ExerciseType_0235_NuGet_Protocol_Plugins_JsonSerializationUtilities();
        ExerciseType_0236_NuGet_Protocol_Plugins_LineReadEventArgs();
        ExerciseType_0237_NuGet_Protocol_Plugins_LogRequest();
        ExerciseType_0238_NuGet_Protocol_Plugins_LogRequestHandler();
        ExerciseType_0239_NuGet_Protocol_Plugins_LogResponse();
        ExerciseType_0240_NuGet_Protocol_Plugins_Message();
        ExerciseType_0241_NuGet_Protocol_Plugins_MessageDispatcher();
        ExerciseType_0242_NuGet_Protocol_Plugins_MessageEventArgs();
        ExerciseType_0243_NuGet_Protocol_Plugins_MessageMethod();
        ExerciseType_0244_NuGet_Protocol_Plugins_MessageResponseCode();
        ExerciseType_0245_NuGet_Protocol_Plugins_MessageType();
        ExerciseType_0246_NuGet_Protocol_Plugins_MessageUtilities();
        ExerciseType_0247_NuGet_Protocol_Plugins_MonitorNuGetProcessExitRequest();
        ExerciseType_0248_NuGet_Protocol_Plugins_MonitorNuGetProcessExitRequestHandler();
        ExerciseType_0249_NuGet_Protocol_Plugins_MonitorNuGetProcessExitResponse();
        ExerciseType_0250_NuGet_Protocol_Plugins_NoOpDisposePlugin();
        ExerciseType_0251_NuGet_Protocol_Plugins_OperationClaim();
        ExerciseType_0252_NuGet_Protocol_Plugins_OutboundRequestContext();
        ExerciseType_0253_NuGet_Protocol_Plugins_OutboundRequestContext_TResult_();
        ExerciseType_0254_NuGet_Protocol_Plugins_Plugin();
        ExerciseType_0255_NuGet_Protocol_Plugins_PluginCacheEntry();
        ExerciseType_0256_NuGet_Protocol_Plugins_PluginConstants();
        ExerciseType_0257_NuGet_Protocol_Plugins_PluginCreationResult();
        ExerciseType_0258_NuGet_Protocol_Plugins_PluginDiscoverer();
        ExerciseType_0259_NuGet_Protocol_Plugins_PluginDiscoveryResult();
        ExerciseType_0260_NuGet_Protocol_Plugins_PluginDiscoveryUtility();
        ExerciseType_0261_NuGet_Protocol_Plugins_PluginEventArgs();
        ExerciseType_0262_NuGet_Protocol_Plugins_PluginException();
        ExerciseType_0263_NuGet_Protocol_Plugins_PluginFactory();
        ExerciseType_0264_NuGet_Protocol_Plugins_PluginFile();
        ExerciseType_0265_NuGet_Protocol_Plugins_PluginFileState();
        ExerciseType_0266_NuGet_Protocol_Plugins_PluginManager();
        ExerciseType_0267_NuGet_Protocol_Plugins_PluginMulticlientUtilities();
        ExerciseType_0268_NuGet_Protocol_Plugins_PluginPackageDownloader();
        ExerciseType_0269_NuGet_Protocol_Plugins_PluginPackageReader();
        ExerciseType_0270_NuGet_Protocol_Plugins_PluginProcess();
        ExerciseType_0271_NuGet_Protocol_Plugins_PrefetchPackageRequest();
        ExerciseType_0272_NuGet_Protocol_Plugins_PrefetchPackageResponse();
        ExerciseType_0273_NuGet_Protocol_Plugins_Progress();
        ExerciseType_0274_NuGet_Protocol_Plugins_ProtocolConstants();
        ExerciseType_0275_NuGet_Protocol_Plugins_ProtocolErrorEventArgs();
        ExerciseType_0276_NuGet_Protocol_Plugins_ProtocolException();
        ExerciseType_0277_NuGet_Protocol_Plugins_Receiver();
        ExerciseType_0278_NuGet_Protocol_Plugins_RequestHandlers();
        ExerciseType_0279_NuGet_Protocol_Plugins_RequestIdGenerator();
        ExerciseType_0280_NuGet_Protocol_Plugins_Sender();
        ExerciseType_0281_NuGet_Protocol_Plugins_SetCredentialsRequest();
        ExerciseType_0282_NuGet_Protocol_Plugins_SetCredentialsResponse();
        ExerciseType_0283_NuGet_Protocol_Plugins_SetLogLevelRequest();
        ExerciseType_0284_NuGet_Protocol_Plugins_SetLogLevelResponse();
        ExerciseType_0285_NuGet_Protocol_Plugins_StandardInputReceiver();
        ExerciseType_0286_NuGet_Protocol_Plugins_StandardOutputReceiver();
        ExerciseType_0287_NuGet_Protocol_Plugins_SymmetricHandshake();
        ExerciseType_0288_NuGet_Protocol_Plugins_TimeoutUtilities();
    }

    private static void ExerciseNamespace_NuGet_Protocol_Providers()
    {
        ExerciseType_0290_NuGet_Protocol_Providers_OwnerDetailsUriResourceV3Provider();
        ExerciseType_0291_NuGet_Protocol_Providers_VulnerabilityInfoResourceV3Provider();
    }

    private static void ExerciseNamespace_NuGet_Protocol_Resources()
    {
        ExerciseType_0308_NuGet_Protocol_Resources_OwnerDetailsUriTemplateResourceV3();
        ExerciseType_0309_NuGet_Protocol_Resources_VulnerabilityInfoResourceV3();
    }

    private static void ExerciseNamespace_NuGet_Protocol_VisualStudio()
    {
        ExerciseType_0334_NuGet_Protocol_VisualStudio_FactoryExtensionsVS();
    }

    private static void ExerciseNamespace_NuGet_Repositories()
    {
        ExerciseType_0335_NuGet_Repositories_LocalPackageInfo();
        ExerciseType_0336_NuGet_Repositories_LocalPackageSourceInfo();
        ExerciseType_0337_NuGet_Repositories_NuGetv3LocalRepository();
        ExerciseType_0338_NuGet_Repositories_NuGetv3LocalRepositoryUtility();
    }

    private static void ExerciseType_0000_NuGet_Protocol_AlternatePackageMetadata()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.AlternatePackageMetadata);
            _ = new global::NuGet.Protocol.AlternatePackageMetadata();
            _ = default(global::NuGet.Protocol.AlternatePackageMetadata)!.PackageId;
            _ = default(global::NuGet.Protocol.AlternatePackageMetadata)!.Range;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0001_NuGet_Protocol_AmbientAuthenticationState()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.AmbientAuthenticationState);
            _ = new global::NuGet.Protocol.AmbientAuthenticationState();
            _ = default(global::NuGet.Protocol.AmbientAuthenticationState)!.AuthenticationRetriesCount;
            _ = default(global::NuGet.Protocol.AmbientAuthenticationState)!.IsBlocked;
            default(global::NuGet.Protocol.AmbientAuthenticationState)!.Block();
            default(global::NuGet.Protocol.AmbientAuthenticationState)!.Increment();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0002_NuGet_Protocol_AutoCompleteResourceV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.AutoCompleteResourceV2Feed);
            _ = new global::NuGet.Protocol.AutoCompleteResourceV2Feed(default(global::NuGet.Protocol.HttpSourceResource)!, default(string)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.AutoCompleteResourceV2Feed)!.IdStartsWith(default(string)!, default(bool), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.AutoCompleteResourceV2Feed)!.VersionStartsWith(default(string)!, default(string)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0003_NuGet_Protocol_AutoCompleteResourceV2FeedProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.AutoCompleteResourceV2FeedProvider);
            _ = new global::NuGet.Protocol.AutoCompleteResourceV2FeedProvider();
            _ = default(global::NuGet.Protocol.AutoCompleteResourceV2FeedProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0004_NuGet_Protocol_AutoCompleteResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.AutoCompleteResourceV3);
            _ = new global::NuGet.Protocol.AutoCompleteResourceV3(default(global::NuGet.Protocol.HttpSource)!, default(global::NuGet.Protocol.ServiceIndexResourceV3)!, default(global::NuGet.Protocol.RegistrationResourceV3)!);
            _ = default(global::NuGet.Protocol.AutoCompleteResourceV3)!.IdStartsWith(default(string)!, default(bool), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.AutoCompleteResourceV3)!.VersionStartsWith(default(string)!, default(string)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0005_NuGet_Protocol_AutoCompleteResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.AutoCompleteResourceV3Provider);
            _ = new global::NuGet.Protocol.AutoCompleteResourceV3Provider();
            _ = default(global::NuGet.Protocol.AutoCompleteResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0006_NuGet_Protocol_CachingSourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.CachingSourceProvider);
            _ = new global::NuGet.Protocol.CachingSourceProvider(default(global::NuGet.Configuration.IPackageSourceProvider)!);
            _ = default(global::NuGet.Protocol.CachingSourceProvider)!.PackageSourceProvider;
            default(global::NuGet.Protocol.CachingSourceProvider)!.AddSourceRepository(default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = default(global::NuGet.Protocol.CachingSourceProvider)!.CreateRepository(default(string)!);
            _ = default(global::NuGet.Protocol.CachingSourceProvider)!.CreateRepository(default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.CachingSourceProvider)!.CreateRepository(default(global::NuGet.Configuration.PackageSource)!, default(global::NuGet.Protocol.FeedType));
            _ = default(global::NuGet.Protocol.CachingSourceProvider)!.GetRepositories();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0007_NuGet_Protocol_CachingUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.CachingUtility);
            _ = global::NuGet.Protocol.CachingUtility.BufferSize;
            _ = global::NuGet.Protocol.CachingUtility.ComputeHash(default(string)!, default(bool));
            _ = global::NuGet.Protocol.CachingUtility.IsFileAlreadyOpen(default(string)!);
            _ = global::NuGet.Protocol.CachingUtility.ReadCacheFile(default(global::System.TimeSpan), default(string)!);
            _ = global::NuGet.Protocol.CachingUtility.RemoveInvalidFileNameChars(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0008_NuGet_Protocol_Core_Types_AutoCompleteResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.AutoCompleteResource);
            _ = default(global::NuGet.Protocol.Core.Types.AutoCompleteResource)!.IdStartsWith(default(string)!, default(bool), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.AutoCompleteResource)!.VersionStartsWith(default(string)!, default(string)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0009_NuGet_Protocol_Core_Types_DependencyInfoResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.DependencyInfoResource);
            _ = default(global::NuGet.Protocol.Core.Types.DependencyInfoResource)!.ResolvePackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.DependencyInfoResource)!.ResolvePackages(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.DependencyInfoResource)!.ResolvePackages(default(string)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0010_NuGet_Protocol_Core_Types_DownloadResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.DownloadResource);
            _ = default(global::NuGet.Protocol.Core.Types.DownloadResource)!.GetDownloadResourceResultAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0011_NuGet_Protocol_Core_Types_DownloadResourceResult()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.DownloadResourceResult);
            _ = new global::NuGet.Protocol.Core.Types.DownloadResourceResult(default(global::NuGet.Protocol.Core.Types.DownloadResourceResultStatus));
            _ = new global::NuGet.Protocol.Core.Types.DownloadResourceResult(default(global::System.IO.Stream)!, default(string)!);
            _ = new global::NuGet.Protocol.Core.Types.DownloadResourceResult(default(global::System.IO.Stream)!, default(global::NuGet.Packaging.PackageReaderBase)!, default(string)!);
            _ = new global::NuGet.Protocol.Core.Types.DownloadResourceResult(default(global::NuGet.Packaging.PackageReaderBase)!, default(string)!);
            _ = default(global::NuGet.Protocol.Core.Types.DownloadResourceResult)!.PackageReader;
            _ = default(global::NuGet.Protocol.Core.Types.DownloadResourceResult)!.PackageSource;
            _ = default(global::NuGet.Protocol.Core.Types.DownloadResourceResult)!.PackageStream;
            _ = default(global::NuGet.Protocol.Core.Types.DownloadResourceResult)!.SignatureVerified;
            default(global::NuGet.Protocol.Core.Types.DownloadResourceResult)!.SignatureVerified = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.DownloadResourceResult)!.Status;
            default(global::NuGet.Protocol.Core.Types.DownloadResourceResult)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0012_NuGet_Protocol_Core_Types_DownloadResourceResultStatus()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.DownloadResourceResultStatus);
            _ = global::NuGet.Protocol.Core.Types.DownloadResourceResultStatus.Available;
            _ = global::NuGet.Protocol.Core.Types.DownloadResourceResultStatus.AvailableWithoutStream;
            _ = global::NuGet.Protocol.Core.Types.DownloadResourceResultStatus.NotFound;
            _ = global::NuGet.Protocol.Core.Types.DownloadResourceResultStatus.Cancelled;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0013_NuGet_Protocol_Core_Types_FatalProtocolException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.FatalProtocolException);
            _ = new global::NuGet.Protocol.Core.Types.FatalProtocolException(default(string)!);
            _ = new global::NuGet.Protocol.Core.Types.FatalProtocolException(default(string)!, default(global::System.Exception)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0014_NuGet_Protocol_Core_Types_FindPackageByIdDependencyInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.FindPackageByIdDependencyInfo);
            _ = new global::NuGet.Protocol.Core.Types.FindPackageByIdDependencyInfo(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageDependencyGroup>)!, default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.FrameworkSpecificGroup>)!);
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdDependencyInfo)!.DependencyGroups;
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdDependencyInfo)!.FrameworkReferenceGroups;
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdDependencyInfo)!.PackageIdentity;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0015_NuGet_Protocol_Core_Types_FindPackageByIdResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.FindPackageByIdResource);
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdResource)!.CopyNupkgToStreamAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdResource)!.DoesPackageExistAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdResource)!.GetAllVersionsAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdResource)!.GetDependencyInfoAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.FindPackageByIdResource)!.GetPackageDownloaderAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0016_NuGet_Protocol_Core_Types_HttpHandlerResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.HttpHandlerResource);
            _ = default(global::NuGet.Protocol.Core.Types.HttpHandlerResource)!.ClientHandler;
            _ = default(global::NuGet.Protocol.Core.Types.HttpHandlerResource)!.MessageHandler;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0017_NuGet_Protocol_Core_Types_HttpSourceCacheContext()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.HttpSourceCacheContext);
            _ = default(global::NuGet.Protocol.Core.Types.HttpSourceCacheContext)!.DirectDownload;
            _ = default(global::NuGet.Protocol.Core.Types.HttpSourceCacheContext)!.MaxAge;
            _ = default(global::NuGet.Protocol.Core.Types.HttpSourceCacheContext)!.RootTempFolder;
            _ = default(global::NuGet.Protocol.Core.Types.HttpSourceCacheContext)!.SourceCacheContext;
            _ = global::NuGet.Protocol.Core.Types.HttpSourceCacheContext.Create(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(int));
            _ = global::NuGet.Protocol.Core.Types.HttpSourceCacheContext.Create(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(bool));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0018_NuGet_Protocol_Core_Types_ILegacyFeedCapabilityResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.ILegacyFeedCapabilityResource);
            _ = default(global::NuGet.Protocol.Core.Types.ILegacyFeedCapabilityResource)!.SupportsIsAbsoluteLatestVersionAsync(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.ILegacyFeedCapabilityResource)!.SupportsSearchAsync(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0019_NuGet_Protocol_Core_Types_INuGetResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.INuGetResource);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0020_NuGet_Protocol_Core_Types_INuGetResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.INuGetResourceProvider);
            _ = default(global::NuGet.Protocol.Core.Types.INuGetResourceProvider)!.After;
            _ = default(global::NuGet.Protocol.Core.Types.INuGetResourceProvider)!.Before;
            _ = default(global::NuGet.Protocol.Core.Types.INuGetResourceProvider)!.Name;
            _ = default(global::NuGet.Protocol.Core.Types.INuGetResourceProvider)!.ResourceType;
            _ = default(global::NuGet.Protocol.Core.Types.INuGetResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0021_NuGet_Protocol_Core_Types_IPackageSearchMetadata()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata);
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Authors;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.DependencySets;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Description;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.DownloadCount;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.IconUrl;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Identity;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.IsListed;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.LicenseMetadata;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.LicenseUrl;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Owners;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.OwnersList;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.PackageDetailsUrl;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.PrefixReserved;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.ProjectUrl;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Published;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.ReadmeFileUrl;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.ReadmeUrl;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.ReportAbuseUrl;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.RequireLicenseAcceptance;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Summary;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Tags;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Title;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.Vulnerabilities;
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.GetDeprecationMetadataAsync();
            _ = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!.GetVersionsAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0022_NuGet_Protocol_Core_Types_ISourceRepositoryProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.ISourceRepositoryProvider);
            _ = default(global::NuGet.Protocol.Core.Types.ISourceRepositoryProvider)!.PackageSourceProvider;
            _ = default(global::NuGet.Protocol.Core.Types.ISourceRepositoryProvider)!.CreateRepository(default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.Core.Types.ISourceRepositoryProvider)!.CreateRepository(default(global::NuGet.Configuration.PackageSource)!, default(global::NuGet.Protocol.FeedType));
            _ = default(global::NuGet.Protocol.Core.Types.ISourceRepositoryProvider)!.GetRepositories();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0023_NuGet_Protocol_Core_Types_LegacyFeedCapabilityResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.LegacyFeedCapabilityResource);
            _ = default(global::NuGet.Protocol.Core.Types.LegacyFeedCapabilityResource)!.SupportsIsAbsoluteLatestVersionAsync(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.LegacyFeedCapabilityResource)!.SupportsSearchAsync(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0024_NuGet_Protocol_Core_Types_ListResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.ListResource);
            _ = default(global::NuGet.Protocol.Core.Types.ListResource)!.Source;
            _ = default(global::NuGet.Protocol.Core.Types.ListResource)!.ListAsync(default(string)!, default(bool), default(bool), default(bool), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0025_NuGet_Protocol_Core_Types_MetadataResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.MetadataResource);
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.Exists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.Exists(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.Exists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.Exists(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.GetLatestVersion(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.GetLatestVersions(default(global::System.Collections.Generic.IEnumerable<string>)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.GetVersions(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.MetadataResource)!.GetVersions(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0026_NuGet_Protocol_Core_Types_NuGetProtocolException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.NuGetProtocolException);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0027_NuGet_Protocol_Core_Types_NuGetResourceProviderPositions()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.NuGetResourceProviderPositions);
            _ = global::NuGet.Protocol.Core.Types.NuGetResourceProviderPositions.First;
            _ = global::NuGet.Protocol.Core.Types.NuGetResourceProviderPositions.Last;
            _ = new global::NuGet.Protocol.Core.Types.NuGetResourceProviderPositions();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0028_NuGet_Protocol_Core_Types_NuGetTestMode()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.NuGetTestMode);
            _ = global::NuGet.Protocol.Core.Types.NuGetTestMode.NuGetTestClientName;
            _ = global::NuGet.Protocol.Core.Types.NuGetTestMode.Enabled;
            _ = global::NuGet.Protocol.Core.Types.NuGetTestMode.InvokeTestFunctionAgainstTestMode<object>(default(global::System.Func<object>)!, default(bool));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0029_NuGet_Protocol_Core_Types_NullSourceCacheContext()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.NullSourceCacheContext);
            _ = new global::NuGet.Protocol.Core.Types.NullSourceCacheContext();
            _ = default(global::NuGet.Protocol.Core.Types.NullSourceCacheContext)!.GeneratedTempFolder;
            _ = global::NuGet.Protocol.Core.Types.NullSourceCacheContext.Instance;
            _ = default(global::NuGet.Protocol.Core.Types.NullSourceCacheContext)!.Clone();
            _ = default(global::NuGet.Protocol.Core.Types.NullSourceCacheContext)!.WithRefreshCacheTrue();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0030_NuGet_Protocol_Core_Types_OfflineFeedAddContext()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext);
            _ = new global::NuGet.Protocol.Core.Types.OfflineFeedAddContext(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(bool), default(bool), default(bool), default(global::NuGet.Packaging.PackageExtractionContext)!);
            _ = default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!.ExtractionContext;
            _ = default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!.Logger;
            _ = default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!.PackagePath;
            _ = default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!.Source;
            _ = default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!.ThrowIfPackageExists;
            _ = default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!.ThrowIfPackageExistsAndInvalid;
            _ = default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!.ThrowIfSourcePackageIsInvalid;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0031_NuGet_Protocol_Core_Types_OfflineFeedUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.OfflineFeedUtility);
            _ = global::NuGet.Protocol.Core.Types.OfflineFeedUtility.AddPackageToSource(default(global::NuGet.Protocol.Core.Types.OfflineFeedAddContext)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.Core.Types.OfflineFeedUtility.GetPackageDirectory(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!);
            bool argument2;
            _ = global::NuGet.Protocol.Core.Types.OfflineFeedUtility.PackageExists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!, out argument2);
            global::NuGet.Protocol.Core.Types.OfflineFeedUtility.ThrowIfInvalid(default(string)!);
            global::NuGet.Protocol.Core.Types.OfflineFeedUtility.ThrowIfInvalidOrNotFound(default(string)!, default(bool), default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0032_NuGet_Protocol_Core_Types_PackageDownloadContext()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageDownloadContext);
            _ = new global::NuGet.Protocol.Core.Types.PackageDownloadContext(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!);
            _ = new global::NuGet.Protocol.Core.Types.PackageDownloadContext(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(string)!, default(bool));
            _ = new global::NuGet.Protocol.Core.Types.PackageDownloadContext(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(string)!, default(bool), default(global::NuGet.Configuration.PackageSourceMapping)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.ClientPolicyContext;
            default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.ClientPolicyContext = default(global::NuGet.Packaging.Signing.ClientPolicyContext)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.DirectDownload;
            _ = default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.DirectDownloadDirectory;
            _ = default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.PackageSourceMapping;
            _ = default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.ParentId;
            default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.ParentId = default(global::System.Guid);
            _ = default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!.SourceCacheContext;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0033_NuGet_Protocol_Core_Types_PackageMetadataResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageMetadataResource);
            _ = default(global::NuGet.Protocol.Core.Types.PackageMetadataResource)!.GetMetadataAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.PackageMetadataResource)!.GetMetadataAsync(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0034_NuGet_Protocol_Core_Types_PackageProgressEventArgs()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageProgressEventArgs);
            _ = new global::NuGet.Protocol.Core.Types.PackageProgressEventArgs(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Configuration.PackageSource)!, default(double));
            _ = default(global::NuGet.Protocol.Core.Types.PackageProgressEventArgs)!.Complete;
            _ = default(global::NuGet.Protocol.Core.Types.PackageProgressEventArgs)!.HasPackageSource;
            _ = default(global::NuGet.Protocol.Core.Types.PackageProgressEventArgs)!.IsComplete;
            _ = default(global::NuGet.Protocol.Core.Types.PackageProgressEventArgs)!.PackageIdentity;
            _ = default(global::NuGet.Protocol.Core.Types.PackageProgressEventArgs)!.PackageSource;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0035_NuGet_Protocol_Core_Types_PackageSearchMetadataBuilder()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder)!.Build();
            _ = global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.FromIdentity(default(global::NuGet.Packaging.Core.PackageIdentity)!);
            _ = global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.FromMetadata(default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder)!.WithDeprecation(default(global::NuGet.Common.AsyncLazy<global::NuGet.Protocol.PackageDeprecationMetadata>)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder)!.WithVersions(default(global::NuGet.Common.AsyncLazy<global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Core.Types.VersionInfo>>)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0036_NuGet_Protocol_Core_Types_PackageSearchMetadataBuilder_ClonedPackageSearchMetadata()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata);
            _ = new global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata();
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Authors;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Authors = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.DependencySets;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.DependencySets = default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageDependencyGroup>)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Description;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Description = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.DownloadCount;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.DownloadCount = default(global::System.Nullable<long>);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.IconUrl;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.IconUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Identity;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Identity = default(global::NuGet.Packaging.Core.PackageIdentity)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.IsListed;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.IsListed = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.LicenseMetadata;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.LicenseMetadata = default(global::NuGet.Packaging.LicenseMetadata)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.LicenseUrl;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.LicenseUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Owners;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Owners = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.OwnersList;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.OwnersList = default(global::System.Collections.Generic.IReadOnlyList<string>)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PackageDetailsUrl;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PackageDetailsUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PackagePath;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PackagePath = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PackageReader;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PackageReader = default(global::System.Func<global::NuGet.Packaging.PackageReaderBase>)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PrefixReserved;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.PrefixReserved = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ProjectUrl;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ProjectUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Published;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Published = default(global::System.Nullable<global::System.DateTimeOffset>);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ReadmeFileUrl;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ReadmeFileUrl = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ReadmeUrl;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ReadmeUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ReportAbuseUrl;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.ReportAbuseUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.RequireLicenseAcceptance;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.RequireLicenseAcceptance = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Summary;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Summary = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Tags;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Tags = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Title;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Title = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Vulnerabilities;
            default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.Vulnerabilities = default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.PackageVulnerabilityMetadata>)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.GetDeprecationMetadataAsync();
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchMetadataBuilder.ClonedPackageSearchMetadata)!.GetVersionsAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0037_NuGet_Protocol_Core_Types_PackageSearchMetadataExtensions()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageSearchMetadataExtensions);
            _ = global::NuGet.Protocol.Core.Types.PackageSearchMetadataExtensions.WithVersions(default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!, default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Core.Types.VersionInfo>)!);
            _ = global::NuGet.Protocol.Core.Types.PackageSearchMetadataExtensions.WithVersions(default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!, default(global::System.Func<global::System.Threading.Tasks.Task<global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Core.Types.VersionInfo>>>)!);
            _ = global::NuGet.Protocol.Core.Types.PackageSearchMetadataExtensions.WithVersions(default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!, default(global::System.Func<global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Core.Types.VersionInfo>>)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0038_NuGet_Protocol_Core_Types_PackageSearchResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageSearchResource);
            _ = default(global::NuGet.Protocol.Core.Types.PackageSearchResource)!.SearchAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0039_NuGet_Protocol_Core_Types_PackageUpdateResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PackageUpdateResource);
            _ = new global::NuGet.Protocol.Core.Types.PackageUpdateResource(default(string)!, default(global::NuGet.Protocol.HttpSource)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.Settings;
            default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.Settings = default(global::NuGet.Configuration.ISettings)!;
            _ = default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.SourceUri;
            _ = default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.Delete(default(string)!, default(string)!, default(global::System.Func<string, string>)!, default(global::System.Func<string, bool>)!, default(bool), default(global::NuGet.Common.ILogger)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.Delete(default(string)!, default(string)!, default(global::System.Func<string, string>)!, default(global::System.Func<string, bool>)!, default(bool), default(bool), default(global::NuGet.Common.ILogger)!);
            global::NuGet.Protocol.Core.Types.PackageUpdateResource.ForceDeleteDirectory(default(string)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.Push(default(global::System.Collections.Generic.IList<string>)!, default(string)!, default(int), default(bool), default(global::System.Func<string, string>)!, default(global::System.Func<string, string>)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SymbolPackageUpdateResourceV3)!, default(global::NuGet.Common.ILogger)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.Push(default(global::System.Collections.Generic.IList<string>)!, default(string)!, default(int), default(bool), default(global::System.Func<string, string>)!, default(global::System.Func<string, string>)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SymbolPackageUpdateResourceV3)!, default(bool), default(global::NuGet.Common.ILogger)!);
            _ = default(global::NuGet.Protocol.Core.Types.PackageUpdateResource)!.PushAsync(default(global::System.Collections.Generic.IList<string>)!, default(string)!, default(int), default(bool), default(global::System.Func<string, string>)!, default(global::System.Func<string, string>)!, default(bool), default(bool), default(bool), default(bool), default(global::NuGet.Common.ILogger)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0040_NuGet_Protocol_Core_Types_PluginFindPackageByIdResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PluginFindPackageByIdResource);
            _ = new global::NuGet.Protocol.Core.Types.PluginFindPackageByIdResource(default(global::NuGet.Protocol.Plugins.IPlugin)!, default(global::NuGet.Protocol.Plugins.IPluginMulticlientUtilities)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.Core.Types.PluginFindPackageByIdResource)!.CopyNupkgToStreamAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.PluginFindPackageByIdResource)!.DoesPackageExistAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.PluginFindPackageByIdResource)!.GetAllVersionsAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.PluginFindPackageByIdResource)!.GetDependencyInfoAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.PluginFindPackageByIdResource)!.GetPackageDownloaderAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0041_NuGet_Protocol_Core_Types_PluginResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PluginResource);
            _ = new global::NuGet.Protocol.Core.Types.PluginResource(default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Plugins.PluginCreationResult>)!, default(global::NuGet.Configuration.PackageSource)!, default(global::NuGet.Configuration.ICredentialService)!);
            _ = default(global::NuGet.Protocol.Core.Types.PluginResource)!.GetPluginAsync(default(global::NuGet.Protocol.Plugins.OperationClaim), default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0042_NuGet_Protocol_Core_Types_PluginResource_GetPluginResult()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PluginResource.GetPluginResult);
            _ = default(global::NuGet.Protocol.Core.Types.PluginResource.GetPluginResult)!.Plugin;
            _ = default(global::NuGet.Protocol.Core.Types.PluginResource.GetPluginResult)!.PluginMulticlientUtilities;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0043_NuGet_Protocol_Core_Types_PluginResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.PluginResourceProvider);
            _ = new global::NuGet.Protocol.Core.Types.PluginResourceProvider();
            _ = new global::NuGet.Protocol.Core.Types.PluginResourceProvider(default(global::NuGet.Protocol.Plugins.IPluginManager)!);
            _ = default(global::NuGet.Protocol.Core.Types.PluginResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0044_NuGet_Protocol_Core_Types_RemoteSourceDependencyInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo);
            _ = new global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(bool), default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageDependencyGroup>)!, default(string)!);
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.ContentUri;
            default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.ContentUri = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.DependencyGroups;
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.Identity;
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.Listed;
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.Equals(default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!);
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.Equals(default(object)!);
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.GetHashCode();
            _ = default(global::NuGet.Protocol.Core.Types.RemoteSourceDependencyInfo)!.ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0045_NuGet_Protocol_Core_Types_Repository()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.Repository);
            _ = global::NuGet.Protocol.Core.Types.Repository.Factory;
            _ = global::NuGet.Protocol.Core.Types.Repository.Provider;
            global::NuGet.Protocol.Core.Types.Repository.Provider = default(global::NuGet.Protocol.Core.Types.Repository.ProviderFactory)!;
            _ = global::NuGet.Protocol.Core.Types.Repository.CreateProvider(default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>)!);
            _ = global::NuGet.Protocol.Core.Types.Repository.CreateProvider(default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>)!, default(string)!);
            _ = global::NuGet.Protocol.Core.Types.Repository.CreateSource(default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!, default(string)!);
            _ = global::NuGet.Protocol.Core.Types.Repository.CreateSource(default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = global::NuGet.Protocol.Core.Types.Repository.CreateSource(default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!, default(string)!, default(global::NuGet.Protocol.FeedType));
            _ = global::NuGet.Protocol.Core.Types.Repository.CreateSource(default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!, default(global::NuGet.Configuration.PackageSource)!, default(global::NuGet.Protocol.FeedType));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0046_NuGet_Protocol_Core_Types_Repository_ProviderFactory()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.Repository.ProviderFactory);
            _ = new global::NuGet.Protocol.Core.Types.Repository.ProviderFactory();
            _ = default(global::NuGet.Protocol.Core.Types.Repository.ProviderFactory)!.GetCoreV3();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0047_NuGet_Protocol_Core_Types_Repository_RepositoryFactory()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory);
            _ = new global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0048_NuGet_Protocol_Core_Types_ResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.ResourceProvider);
            _ = default(global::NuGet.Protocol.Core.Types.ResourceProvider)!.After;
            _ = default(global::NuGet.Protocol.Core.Types.ResourceProvider)!.Before;
            _ = default(global::NuGet.Protocol.Core.Types.ResourceProvider)!.Name;
            _ = default(global::NuGet.Protocol.Core.Types.ResourceProvider)!.ResourceType;
            _ = default(global::NuGet.Protocol.Core.Types.ResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0049_NuGet_Protocol_Core_Types_RetriableProtocolException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.RetriableProtocolException);
            _ = new global::NuGet.Protocol.Core.Types.RetriableProtocolException(default(string)!);
            _ = new global::NuGet.Protocol.Core.Types.RetriableProtocolException(default(string)!, default(global::System.Exception)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0050_NuGet_Protocol_Core_Types_SearchFilter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SearchFilter);
            _ = new global::NuGet.Protocol.Core.Types.SearchFilter(default(bool));
            _ = new global::NuGet.Protocol.Core.Types.SearchFilter(default(bool), default(global::System.Nullable<global::NuGet.Protocol.Core.Types.SearchFilterType>));
            _ = default(global::NuGet.Protocol.Core.Types.SearchFilter)!.Filter;
            _ = default(global::NuGet.Protocol.Core.Types.SearchFilter)!.IncludeDelisted;
            default(global::NuGet.Protocol.Core.Types.SearchFilter)!.IncludeDelisted = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.SearchFilter)!.IncludePrerelease;
            _ = default(global::NuGet.Protocol.Core.Types.SearchFilter)!.OrderBy;
            default(global::NuGet.Protocol.Core.Types.SearchFilter)!.OrderBy = default(global::System.Nullable<global::NuGet.Protocol.Core.Types.SearchOrderBy>);
            _ = default(global::NuGet.Protocol.Core.Types.SearchFilter)!.PackageTypes;
            default(global::NuGet.Protocol.Core.Types.SearchFilter)!.PackageTypes = default(global::System.Collections.Generic.IEnumerable<string>)!;
            _ = default(global::NuGet.Protocol.Core.Types.SearchFilter)!.SupportedFrameworks;
            default(global::NuGet.Protocol.Core.Types.SearchFilter)!.SupportedFrameworks = default(global::System.Collections.Generic.IEnumerable<string>)!;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0051_NuGet_Protocol_Core_Types_SearchFilterType()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SearchFilterType);
            _ = global::NuGet.Protocol.Core.Types.SearchFilterType.IsLatestVersion;
            _ = global::NuGet.Protocol.Core.Types.SearchFilterType.IsAbsoluteLatestVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0052_NuGet_Protocol_Core_Types_SearchOrderBy()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SearchOrderBy);
            _ = global::NuGet.Protocol.Core.Types.SearchOrderBy.Id;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0053_NuGet_Protocol_Core_Types_SourceCacheContext()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SourceCacheContext);
            _ = new global::NuGet.Protocol.Core.Types.SourceCacheContext();
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.DirectDownload;
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.DirectDownload = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.GeneratedTempFolder;
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.GeneratedTempFolder = default(string)!;
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.IgnoreFailedSources;
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.IgnoreFailedSources = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.MaxAge;
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.MaxAge = default(global::System.Nullable<global::System.DateTimeOffset>);
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.MaxAgeTimeSpan;
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.NoCache;
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.NoCache = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.RefreshMemoryCache;
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.RefreshMemoryCache = default(bool);
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.SessionId;
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.SessionId = default(global::System.Guid);
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.Clone();
            default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.Dispose();
            _ = default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!.WithRefreshCacheTrue();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0054_NuGet_Protocol_Core_Types_SourcePackageDependencyInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo);
            _ = new global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = new global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Uri)!, default(string)!);
            _ = new global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Uri)!, default(string)!);
            _ = default(global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo)!.DownloadUri;
            _ = default(global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo)!.Listed;
            _ = default(global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo)!.PackageHash;
            _ = default(global::NuGet.Protocol.Core.Types.SourcePackageDependencyInfo)!.Source;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0055_NuGet_Protocol_Core_Types_SourceRepository()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SourceRepository);
            _ = new global::NuGet.Protocol.Core.Types.SourceRepository(default(global::NuGet.Configuration.PackageSource)!, default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>)!);
            _ = new global::NuGet.Protocol.Core.Types.SourceRepository(default(global::NuGet.Configuration.PackageSource)!, default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!);
            _ = new global::NuGet.Protocol.Core.Types.SourceRepository(default(global::NuGet.Configuration.PackageSource)!, default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!, default(global::NuGet.Protocol.FeedType));
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.FeedTypeOverride;
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.PackageSource;
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.GetFeedType(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.GetResource<global::NuGet.Protocol.Core.Types.INuGetResource>();
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.GetResource<global::NuGet.Protocol.Core.Types.INuGetResource>(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.GetResourceAsync<global::NuGet.Protocol.Core.Types.INuGetResource>();
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.GetResourceAsync<global::NuGet.Protocol.Core.Types.INuGetResource>(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepository)!.ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0056_NuGet_Protocol_Core_Types_SourceRepositoryProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SourceRepositoryProvider);
            _ = new global::NuGet.Protocol.Core.Types.SourceRepositoryProvider(default(global::NuGet.Configuration.ISettings)!, default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!);
            _ = new global::NuGet.Protocol.Core.Types.SourceRepositoryProvider(default(global::NuGet.Configuration.IPackageSourceProvider)!, default(global::System.Collections.Generic.IEnumerable<global::System.Lazy<global::NuGet.Protocol.Core.Types.INuGetResourceProvider>>)!);
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepositoryProvider)!.PackageSourceProvider;
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepositoryProvider)!.CreateRepository(default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepositoryProvider)!.CreateRepository(default(global::NuGet.Configuration.PackageSource)!, default(global::NuGet.Protocol.FeedType));
            _ = default(global::NuGet.Protocol.Core.Types.SourceRepositoryProvider)!.GetRepositories();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0057_NuGet_Protocol_Core_Types_SymbolPackageUpdateResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.SymbolPackageUpdateResourceV3);
            _ = new global::NuGet.Protocol.Core.Types.SymbolPackageUpdateResourceV3(default(string)!, default(global::NuGet.Protocol.HttpSource)!);
            _ = default(global::NuGet.Protocol.Core.Types.SymbolPackageUpdateResourceV3)!.SourceUri;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0058_NuGet_Protocol_Core_Types_UserAgent()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.UserAgent);
            _ = global::NuGet.Protocol.Core.Types.UserAgent.UserAgentString;
            global::NuGet.Protocol.Core.Types.UserAgent.SetUserAgent(default(global::System.Net.Http.HttpClient)!);
            global::NuGet.Protocol.Core.Types.UserAgent.SetUserAgentString(default(global::NuGet.Protocol.Core.Types.UserAgentStringBuilder)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0059_NuGet_Protocol_Core_Types_UserAgentStringBuilder()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.UserAgentStringBuilder);
            _ = global::NuGet.Protocol.Core.Types.UserAgentStringBuilder.DefaultNuGetClientName;
            _ = new global::NuGet.Protocol.Core.Types.UserAgentStringBuilder();
            _ = new global::NuGet.Protocol.Core.Types.UserAgentStringBuilder(default(string)!);
            _ = default(global::NuGet.Protocol.Core.Types.UserAgentStringBuilder)!.NuGetClientVersion;
            _ = default(global::NuGet.Protocol.Core.Types.UserAgentStringBuilder)!.Build();
            _ = default(global::NuGet.Protocol.Core.Types.UserAgentStringBuilder)!.WithVisualStudioSKU(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0060_NuGet_Protocol_Core_Types_VersionInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Core.Types.VersionInfo);
            _ = new global::NuGet.Protocol.Core.Types.VersionInfo(default(global::NuGet.Versioning.NuGetVersion)!);
            _ = new global::NuGet.Protocol.Core.Types.VersionInfo(default(global::NuGet.Versioning.NuGetVersion)!, default(string)!);
            _ = new global::NuGet.Protocol.Core.Types.VersionInfo(default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.Nullable<long>));
            _ = default(global::NuGet.Protocol.Core.Types.VersionInfo)!.DownloadCount;
            _ = default(global::NuGet.Protocol.Core.Types.VersionInfo)!.PackageSearchMetadata;
            default(global::NuGet.Protocol.Core.Types.VersionInfo)!.PackageSearchMetadata = default(global::NuGet.Protocol.Core.Types.IPackageSearchMetadata)!;
            _ = default(global::NuGet.Protocol.Core.Types.VersionInfo)!.Version;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0061_NuGet_Protocol_DependencyInfoResourceV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DependencyInfoResourceV2Feed);
            _ = new global::NuGet.Protocol.DependencyInfoResourceV2Feed(default(global::NuGet.Protocol.V2FeedParser)!, default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = default(global::NuGet.Protocol.DependencyInfoResourceV2Feed)!.ResolvePackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.DependencyInfoResourceV2Feed)!.ResolvePackages(default(string)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0062_NuGet_Protocol_DependencyInfoResourceV2FeedProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DependencyInfoResourceV2FeedProvider);
            _ = new global::NuGet.Protocol.DependencyInfoResourceV2FeedProvider();
            _ = default(global::NuGet.Protocol.DependencyInfoResourceV2FeedProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0063_NuGet_Protocol_DependencyInfoResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DependencyInfoResourceV3);
            _ = new global::NuGet.Protocol.DependencyInfoResourceV3(default(global::NuGet.Protocol.HttpSource)!, default(global::NuGet.Protocol.RegistrationResourceV3)!, default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = default(global::NuGet.Protocol.DependencyInfoResourceV3)!.ResolvePackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.DependencyInfoResourceV3)!.ResolvePackages(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.DependencyInfoResourceV3)!.ResolvePackages(default(string)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0064_NuGet_Protocol_DependencyInfoResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DependencyInfoResourceV3Provider);
            _ = new global::NuGet.Protocol.DependencyInfoResourceV3Provider();
            _ = default(global::NuGet.Protocol.DependencyInfoResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0065_NuGet_Protocol_DownloadResourcePlugin()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadResourcePlugin);
            _ = new global::NuGet.Protocol.DownloadResourcePlugin(default(global::NuGet.Protocol.Plugins.IPlugin)!, default(global::NuGet.Protocol.Plugins.IPluginMulticlientUtilities)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.DownloadResourcePlugin)!.GetDownloadResourceResultAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0066_NuGet_Protocol_DownloadResourcePluginProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadResourcePluginProvider);
            _ = new global::NuGet.Protocol.DownloadResourcePluginProvider();
            _ = default(global::NuGet.Protocol.DownloadResourcePluginProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0067_NuGet_Protocol_DownloadResourceV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadResourceV2Feed);
            _ = new global::NuGet.Protocol.DownloadResourceV2Feed(default(global::NuGet.Protocol.V2FeedParser)!);
            _ = new global::NuGet.Protocol.DownloadResourceV2Feed(default(global::NuGet.Protocol.V2FeedParser)!, default(string)!);
            _ = default(global::NuGet.Protocol.DownloadResourceV2Feed)!.GetDownloadResourceResultAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0068_NuGet_Protocol_DownloadResourceV2FeedProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadResourceV2FeedProvider);
            _ = new global::NuGet.Protocol.DownloadResourceV2FeedProvider();
            _ = default(global::NuGet.Protocol.DownloadResourceV2FeedProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0069_NuGet_Protocol_DownloadResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadResourceV3);
            _ = new global::NuGet.Protocol.DownloadResourceV3(default(string)!, default(global::NuGet.Protocol.HttpSource)!, default(global::NuGet.Protocol.RegistrationResourceV3)!);
            _ = new global::NuGet.Protocol.DownloadResourceV3(default(string)!, default(global::NuGet.Protocol.HttpSource)!, default(string)!);
            _ = default(global::NuGet.Protocol.DownloadResourceV3)!.GetDownloadResourceResultAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0070_NuGet_Protocol_DownloadResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadResourceV3Provider);
            _ = new global::NuGet.Protocol.DownloadResourceV3Provider();
            _ = default(global::NuGet.Protocol.DownloadResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0071_NuGet_Protocol_DownloadTimeoutStream()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadTimeoutStream);
            _ = new global::NuGet.Protocol.DownloadTimeoutStream(default(string)!, default(global::System.IO.Stream)!, default(global::System.TimeSpan));
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.CanRead;
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.CanSeek;
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.CanWrite;
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.Length;
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.Position;
            default(global::NuGet.Protocol.DownloadTimeoutStream)!.Position = default(long);
            default(global::NuGet.Protocol.DownloadTimeoutStream)!.Flush();
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.Read(default(byte[])!, default(int), default(int));
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.ReadAsync(default(byte[])!, default(int), default(int), default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.DownloadTimeoutStream)!.Seek(default(long), default(global::System.IO.SeekOrigin));
            default(global::NuGet.Protocol.DownloadTimeoutStream)!.SetLength(default(long));
            default(global::NuGet.Protocol.DownloadTimeoutStream)!.Write(default(byte[])!, default(int), default(int));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0072_NuGet_Protocol_DownloadTimeoutStreamContent()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.DownloadTimeoutStreamContent);
            _ = new global::NuGet.Protocol.DownloadTimeoutStreamContent(default(string)!, default(global::System.IO.Stream)!, default(global::System.TimeSpan));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0073_NuGet_Protocol_Events_ProtocolDiagnosticHttpEvent()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEvent);
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEvent)!.Bytes;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEvent)!.EventDuration;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEvent)!.IsSuccess;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEvent)!.Timestamp;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0074_NuGet_Protocol_Events_ProtocolDiagnosticHttpEventBase()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase);
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase)!.HeaderDuration;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase)!.HttpStatusCode;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase)!.IsCancelled;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase)!.IsLastAttempt;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase)!.IsRetry;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase)!.Source;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticHttpEventBase)!.Url;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0075_NuGet_Protocol_Events_ProtocolDiagnosticNupkgCopiedEvent()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnosticNupkgCopiedEvent);
            _ = new global::NuGet.Protocol.Events.ProtocolDiagnosticNupkgCopiedEvent(default(string)!, default(long));
            _ = new global::NuGet.Protocol.Events.ProtocolDiagnosticNupkgCopiedEvent(default(string)!, default(long), default(string)!);
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticNupkgCopiedEvent)!.FileSize;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticNupkgCopiedEvent)!.PackageId;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticNupkgCopiedEvent)!.Source;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0076_NuGet_Protocol_Events_ProtocolDiagnosticResourceEvent()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnosticResourceEvent);
            _ = new global::NuGet.Protocol.Events.ProtocolDiagnosticResourceEvent(default(string)!, default(string)!, default(string)!, default(string)!, default(global::System.TimeSpan));
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticResourceEvent)!.Duration;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticResourceEvent)!.Method;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticResourceEvent)!.ResourceType;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticResourceEvent)!.Source;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticResourceEvent)!.Type;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0077_NuGet_Protocol_Events_ProtocolDiagnosticServiceIndexEntryEvent()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnosticServiceIndexEntryEvent);
            _ = new global::NuGet.Protocol.Events.ProtocolDiagnosticServiceIndexEntryEvent(default(string)!, default(bool));
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticServiceIndexEntryEvent)!.HttpsSourceHasHttpResource;
            _ = default(global::NuGet.Protocol.Events.ProtocolDiagnosticServiceIndexEntryEvent)!.Source;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0078_NuGet_Protocol_Events_ProtocolDiagnostics()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnostics);
            global::NuGet.Protocol.Events.ProtocolDiagnostics.HttpEvent += default!;
            global::NuGet.Protocol.Events.ProtocolDiagnostics.HttpEvent -= default!;
            global::NuGet.Protocol.Events.ProtocolDiagnostics.NupkgCopiedEvent += default!;
            global::NuGet.Protocol.Events.ProtocolDiagnostics.NupkgCopiedEvent -= default!;
            global::NuGet.Protocol.Events.ProtocolDiagnostics.ResourceEvent += default!;
            global::NuGet.Protocol.Events.ProtocolDiagnostics.ResourceEvent -= default!;
            global::NuGet.Protocol.Events.ProtocolDiagnostics.ServiceIndexEntryEvent += default!;
            global::NuGet.Protocol.Events.ProtocolDiagnostics.ServiceIndexEntryEvent -= default!;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0079_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticHttpEventHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnostics.ProtocolDiagnosticHttpEventHandler);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0080_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticResourceEventHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnostics.ProtocolDiagnosticResourceEventHandler);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0081_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticServiceIndexEntryEventHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnostics.ProtocolDiagnosticServiceIndexEntryEventHandler);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0082_NuGet_Protocol_Events_ProtocolDiagnostics_ProtocolDiagnosticsNupkgCopiedEventHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Events.ProtocolDiagnostics.ProtocolDiagnosticsNupkgCopiedEventHandler);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0083_NuGet_Protocol_FactoryExtensionsV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FactoryExtensionsV3);
            _ = global::NuGet.Protocol.FactoryExtensionsV3.GetCoreV2(default(global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = global::NuGet.Protocol.FactoryExtensionsV3.GetCoreV3(default(global::NuGet.Protocol.Core.Types.Repository.ProviderFactory)!);
            _ = global::NuGet.Protocol.FactoryExtensionsV3.GetCoreV3(default(global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory)!, default(string)!);
            _ = global::NuGet.Protocol.FactoryExtensionsV3.GetCoreV3(default(global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = global::NuGet.Protocol.FactoryExtensionsV3.GetCoreV3(default(global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory)!, default(string)!, default(global::NuGet.Protocol.FeedType));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0084_NuGet_Protocol_FeedType()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FeedType);
            _ = global::NuGet.Protocol.FeedType.Undefined;
            _ = global::NuGet.Protocol.FeedType.HttpV2;
            _ = global::NuGet.Protocol.FeedType.HttpV3;
            _ = global::NuGet.Protocol.FeedType.FileSystemV2;
            _ = global::NuGet.Protocol.FeedType.FileSystemV3;
            _ = global::NuGet.Protocol.FeedType.FileSystemUnzipped;
            _ = global::NuGet.Protocol.FeedType.FileSystemPackagesConfig;
            _ = global::NuGet.Protocol.FeedType.FileSystemUnknown;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0085_NuGet_Protocol_FeedTypePackageSource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FeedTypePackageSource);
            _ = new global::NuGet.Protocol.FeedTypePackageSource(default(string)!, default(global::NuGet.Protocol.FeedType));
            _ = default(global::NuGet.Protocol.FeedTypePackageSource)!.FeedType;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0086_NuGet_Protocol_FeedTypeResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FeedTypeResource);
            _ = new global::NuGet.Protocol.FeedTypeResource(default(global::NuGet.Protocol.FeedType));
            _ = default(global::NuGet.Protocol.FeedTypeResource)!.FeedType;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0087_NuGet_Protocol_FeedTypeResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FeedTypeResourceProvider);
            _ = new global::NuGet.Protocol.FeedTypeResourceProvider();
            _ = default(global::NuGet.Protocol.FeedTypeResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0088_NuGet_Protocol_FeedTypeUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FeedTypeUtility);
            _ = global::NuGet.Protocol.FeedTypeUtility.GetFeedType(default(global::NuGet.Configuration.PackageSource)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0089_NuGet_Protocol_FindLocalPackagesResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResource);
            _ = default(global::NuGet.Protocol.FindLocalPackagesResource)!.Root;
            _ = default(global::NuGet.Protocol.FindLocalPackagesResource)!.Exists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResource)!.Exists(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResource)!.FindPackagesById(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResource)!.GetPackage(default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResource)!.GetPackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResource)!.GetPackages(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0090_NuGet_Protocol_FindLocalPackagesResourcePackagesConfig()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfig);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfig(default(string)!);
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfig)!.FindPackagesById(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfig)!.GetPackage(default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfig)!.GetPackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfig)!.GetPackages(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0091_NuGet_Protocol_FindLocalPackagesResourcePackagesConfigProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfigProvider);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfigProvider();
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourcePackagesConfigProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0092_NuGet_Protocol_FindLocalPackagesResourceUnzipped()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourceUnzipped);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourceUnzipped(default(string)!);
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceUnzipped)!.Exists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceUnzipped)!.FindPackagesById(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceUnzipped)!.GetPackage(default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceUnzipped)!.GetPackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceUnzipped)!.GetPackages(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0093_NuGet_Protocol_FindLocalPackagesResourceUnzippedProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourceUnzippedProvider);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourceUnzippedProvider();
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceUnzippedProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0094_NuGet_Protocol_FindLocalPackagesResourceV2()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourceV2);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourceV2(default(string)!);
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV2)!.FindPackagesById(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV2)!.GetPackage(default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV2)!.GetPackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV2)!.GetPackages(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0095_NuGet_Protocol_FindLocalPackagesResourceV2Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourceV2Provider);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourceV2Provider();
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV2Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0096_NuGet_Protocol_FindLocalPackagesResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourceV3);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourceV3(default(string)!);
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV3)!.FindPackagesById(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV3)!.GetPackage(default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV3)!.GetPackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV3)!.GetPackages(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0097_NuGet_Protocol_FindLocalPackagesResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindLocalPackagesResourceV3Provider);
            _ = new global::NuGet.Protocol.FindLocalPackagesResourceV3Provider();
            _ = default(global::NuGet.Protocol.FindLocalPackagesResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0098_NuGet_Protocol_FindPackagesByIdNupkgDownloader()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FindPackagesByIdNupkgDownloader);
            _ = new global::NuGet.Protocol.FindPackagesByIdNupkgDownloader(default(global::NuGet.Protocol.HttpSource)!);
            _ = default(global::NuGet.Protocol.FindPackagesByIdNupkgDownloader)!.CopyNupkgToStreamAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.FindPackagesByIdNupkgDownloader)!.GetNuspecReaderFromNupkgAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0099_NuGet_Protocol_FingerprintsConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.FingerprintsConverter);
            _ = new global::NuGet.Protocol.FingerprintsConverter();
            _ = default(global::NuGet.Protocol.FingerprintsConverter)!.CanWrite;
            _ = default(global::NuGet.Protocol.FingerprintsConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.FingerprintsConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.FingerprintsConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0100_NuGet_Protocol_GetDownloadResultUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.GetDownloadResultUtility);
            global::NuGet.Protocol.GetDownloadResultUtility.CleanUpDirectDownloads(default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!);
            _ = global::NuGet.Protocol.GetDownloadResultUtility.GetDownloadResultAsync(default(global::NuGet.Protocol.HttpSource)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::System.Uri)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0101_NuGet_Protocol_GlobalPackagesFolderUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.GlobalPackagesFolderUtility);
            _ = global::NuGet.Protocol.GlobalPackagesFolderUtility.AddPackageAsync(default(string)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::System.IO.Stream)!, default(string)!, default(global::System.Guid), default(global::NuGet.Packaging.Signing.ClientPolicyContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.GlobalPackagesFolderUtility.GetPackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0102_NuGet_Protocol_HttpCacheResult()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpCacheResult);
            _ = new global::NuGet.Protocol.HttpCacheResult(default(global::System.TimeSpan), default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.HttpCacheResult)!.CacheFile;
            _ = default(global::NuGet.Protocol.HttpCacheResult)!.MaxAge;
            _ = default(global::NuGet.Protocol.HttpCacheResult)!.NewFile;
            _ = default(global::NuGet.Protocol.HttpCacheResult)!.Stream;
            default(global::NuGet.Protocol.HttpCacheResult)!.Stream = default(global::System.IO.Stream)!;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0103_NuGet_Protocol_HttpCacheUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpCacheUtility);
            _ = global::NuGet.Protocol.HttpCacheUtility.CreateCacheFileAsync(default(global::NuGet.Protocol.HttpCacheResult)!, default(global::System.Net.Http.HttpResponseMessage)!, default(global::System.Action<global::System.IO.Stream>)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.HttpCacheUtility.InitializeHttpCacheResult(default(string)!, default(global::System.Uri)!, default(string)!, default(global::NuGet.Protocol.Core.Types.HttpSourceCacheContext)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0104_NuGet_Protocol_HttpFileSystemBasedFindPackageByIdResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResource);
            _ = new global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResource(default(global::System.Collections.Generic.IReadOnlyList<global::System.Uri>)!, default(global::NuGet.Protocol.HttpSource)!);
            _ = default(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResource)!.CopyNupkgToStreamAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResource)!.DoesPackageExistAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResource)!.GetAllVersionsAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResource)!.GetDependencyInfoAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResource)!.GetPackageDownloaderAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0105_NuGet_Protocol_HttpFileSystemBasedFindPackageByIdResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResourceProvider);
            _ = new global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResourceProvider();
            _ = default(global::NuGet.Protocol.HttpFileSystemBasedFindPackageByIdResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0106_NuGet_Protocol_HttpHandlerResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpHandlerResourceV3);
            _ = new global::NuGet.Protocol.HttpHandlerResourceV3(default(global::System.Net.Http.HttpClientHandler)!, default(global::System.Net.Http.HttpMessageHandler)!);
            _ = default(global::NuGet.Protocol.HttpHandlerResourceV3)!.ClientHandler;
            _ = global::NuGet.Protocol.HttpHandlerResourceV3.CredentialService;
            global::NuGet.Protocol.HttpHandlerResourceV3.CredentialService = default(global::System.Lazy<global::NuGet.Configuration.ICredentialService>)!;
            _ = global::NuGet.Protocol.HttpHandlerResourceV3.CredentialsSuccessfullyUsed;
            global::NuGet.Protocol.HttpHandlerResourceV3.CredentialsSuccessfullyUsed = default(global::System.Action<global::System.Uri, global::System.Net.ICredentials>)!;
            _ = default(global::NuGet.Protocol.HttpHandlerResourceV3)!.MessageHandler;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0107_NuGet_Protocol_HttpHandlerResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpHandlerResourceV3Provider);
            _ = new global::NuGet.Protocol.HttpHandlerResourceV3Provider();
            _ = default(global::NuGet.Protocol.HttpHandlerResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0108_NuGet_Protocol_HttpRequestMessageConfiguration()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpRequestMessageConfiguration);
            _ = global::NuGet.Protocol.HttpRequestMessageConfiguration.Default;
            _ = new global::NuGet.Protocol.HttpRequestMessageConfiguration(default(global::NuGet.Common.ILogger)!, default(bool));
            _ = default(global::NuGet.Protocol.HttpRequestMessageConfiguration)!.Logger;
            _ = default(global::NuGet.Protocol.HttpRequestMessageConfiguration)!.PromptOn403;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0109_NuGet_Protocol_HttpRequestMessageExtensions()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpRequestMessageExtensions);
            _ = global::NuGet.Protocol.HttpRequestMessageExtensions.GetOrCreateConfiguration(default(global::System.Net.Http.HttpRequestMessage)!);
            global::NuGet.Protocol.HttpRequestMessageExtensions.SetConfiguration(default(global::System.Net.Http.HttpRequestMessage)!, default(global::NuGet.Protocol.HttpRequestMessageConfiguration)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0110_NuGet_Protocol_HttpRequestMessageFactory()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpRequestMessageFactory);
            _ = global::NuGet.Protocol.HttpRequestMessageFactory.Create(default(global::System.Net.Http.HttpMethod)!, default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.HttpRequestMessageFactory.Create(default(global::System.Net.Http.HttpMethod)!, default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.HttpRequestMessageFactory.Create(default(global::System.Net.Http.HttpMethod)!, default(string)!, default(global::NuGet.Protocol.HttpRequestMessageConfiguration)!);
            _ = global::NuGet.Protocol.HttpRequestMessageFactory.Create(default(global::System.Net.Http.HttpMethod)!, default(global::System.Uri)!, default(global::NuGet.Protocol.HttpRequestMessageConfiguration)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0111_NuGet_Protocol_HttpResponseMessageExtensions()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpResponseMessageExtensions);
            global::NuGet.Protocol.HttpResponseMessageExtensions.LogServerWarning(default(global::System.Net.Http.HttpResponseMessage)!, default(global::NuGet.Common.ILogger)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0112_NuGet_Protocol_HttpRetryHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpRetryHandler);
            _ = new global::NuGet.Protocol.HttpRetryHandler();
            _ = default(global::NuGet.Protocol.HttpRetryHandler)!.SendAsync(default(global::NuGet.Protocol.HttpRetryHandlerRequest)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpRetryHandler)!.SendAsync(default(global::NuGet.Protocol.HttpRetryHandlerRequest)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0113_NuGet_Protocol_HttpRetryHandlerRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpRetryHandlerRequest);
            _ = global::NuGet.Protocol.HttpRetryHandlerRequest.DefaultMaxTries;
            _ = global::NuGet.Protocol.HttpRetryHandlerRequest.DefaultDownloadTimeout;
            _ = new global::NuGet.Protocol.HttpRetryHandlerRequest(default(global::System.Net.Http.HttpClient)!, default(global::System.Func<global::System.Net.Http.HttpRequestMessage>)!);
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.AddHeaders;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.AddHeaders = default(global::System.Collections.Generic.IList<global::System.Collections.Generic.KeyValuePair<string, global::System.Collections.Generic.IEnumerable<string>>>)!;
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.CompletionOption;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.CompletionOption = default(global::System.Net.Http.HttpCompletionOption);
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.DownloadTimeout;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.DownloadTimeout = default(global::System.TimeSpan);
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.HttpClient;
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.IsLastAttempt;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.IsLastAttempt = default(bool);
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.IsRetry;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.IsRetry = default(bool);
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.MaxTries;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.MaxTries = default(int);
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.RequestFactory;
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.RequestTimeout;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.RequestTimeout = default(global::System.TimeSpan);
            _ = default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.RetryDelay;
            default(global::NuGet.Protocol.HttpRetryHandlerRequest)!.RetryDelay = default(global::System.TimeSpan);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0114_NuGet_Protocol_HttpSource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSource);
            _ = new global::NuGet.Protocol.HttpSource(default(global::NuGet.Configuration.PackageSource)!, default(global::System.Func<global::System.Threading.Tasks.Task<global::NuGet.Protocol.Core.Types.HttpHandlerResource>>)!, default(global::NuGet.Protocol.IThrottle)!);
            _ = default(global::NuGet.Protocol.HttpSource)!.HttpCacheDirectory;
            default(global::NuGet.Protocol.HttpSource)!.HttpCacheDirectory = default(string)!;
            _ = default(global::NuGet.Protocol.HttpSource)!.PackageSource;
            _ = default(global::NuGet.Protocol.HttpSource)!.RetryHandler;
            default(global::NuGet.Protocol.HttpSource)!.RetryHandler = default(global::NuGet.Protocol.IHttpRetryHandler)!;
            _ = global::NuGet.Protocol.HttpSource.Create(default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = global::NuGet.Protocol.HttpSource.Create(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::NuGet.Protocol.IThrottle)!);
            default(global::NuGet.Protocol.HttpSource)!.Dispose();
            _ = default(global::NuGet.Protocol.HttpSource)!.GetAsync<object>(default(global::NuGet.Protocol.HttpSourceCachedRequest)!, default(global::System.Func<global::NuGet.Protocol.HttpSourceResult, global::System.Threading.Tasks.Task<object>>)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpSource)!.GetJObjectAsync(default(global::NuGet.Protocol.HttpSourceRequest)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpSource)!.ProcessResponseAsync<object>(default(global::NuGet.Protocol.HttpSourceRequest)!, default(global::System.Func<global::System.Net.Http.HttpResponseMessage, global::System.Threading.Tasks.Task<object>>)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpSource)!.ProcessResponseAsync<object>(default(global::NuGet.Protocol.HttpSourceRequest)!, default(global::System.Func<global::System.Net.Http.HttpResponseMessage, global::System.Threading.Tasks.Task<object>>)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpSource)!.ProcessStreamAsync<object>(default(global::NuGet.Protocol.HttpSourceRequest)!, default(global::System.Func<global::System.IO.Stream, global::System.Threading.Tasks.Task<object>>)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.HttpSource)!.ProcessStreamAsync<object>(default(global::NuGet.Protocol.HttpSourceRequest)!, default(global::System.Func<global::System.IO.Stream, global::System.Threading.Tasks.Task<object>>)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0115_NuGet_Protocol_HttpSourceAuthenticationHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceAuthenticationHandler);
            _ = global::NuGet.Protocol.HttpSourceAuthenticationHandler.MaxAuthRetries;
            _ = new global::NuGet.Protocol.HttpSourceAuthenticationHandler(default(global::NuGet.Configuration.PackageSource)!, default(global::System.Net.Http.HttpClientHandler)!, default(global::NuGet.Configuration.ICredentialService)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0116_NuGet_Protocol_HttpSourceCachedRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceCachedRequest);
            _ = new global::NuGet.Protocol.HttpSourceCachedRequest(default(string)!, default(string)!, default(global::NuGet.Protocol.Core.Types.HttpSourceCacheContext)!);
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.AcceptHeaderValues;
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.CacheContext;
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.CacheKey;
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.DownloadTimeout;
            default(global::NuGet.Protocol.HttpSourceCachedRequest)!.DownloadTimeout = default(global::System.TimeSpan);
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.EnsureValidContents;
            default(global::NuGet.Protocol.HttpSourceCachedRequest)!.EnsureValidContents = default(global::System.Action<global::System.IO.Stream>)!;
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.IgnoreNotFounds;
            default(global::NuGet.Protocol.HttpSourceCachedRequest)!.IgnoreNotFounds = default(bool);
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.IsLastAttempt;
            default(global::NuGet.Protocol.HttpSourceCachedRequest)!.IsLastAttempt = default(bool);
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.IsRetry;
            default(global::NuGet.Protocol.HttpSourceCachedRequest)!.IsRetry = default(bool);
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.MaxTries;
            default(global::NuGet.Protocol.HttpSourceCachedRequest)!.MaxTries = default(int);
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.RequestTimeout;
            default(global::NuGet.Protocol.HttpSourceCachedRequest)!.RequestTimeout = default(global::System.TimeSpan);
            _ = default(global::NuGet.Protocol.HttpSourceCachedRequest)!.Uri;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0117_NuGet_Protocol_HttpSourceCredentials()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceCredentials);
            _ = new global::NuGet.Protocol.HttpSourceCredentials();
            _ = new global::NuGet.Protocol.HttpSourceCredentials(default(global::System.Net.ICredentials)!);
            _ = default(global::NuGet.Protocol.HttpSourceCredentials)!.Credentials;
            default(global::NuGet.Protocol.HttpSourceCredentials)!.Credentials = default(global::System.Net.ICredentials)!;
            _ = default(global::NuGet.Protocol.HttpSourceCredentials)!.Version;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0118_NuGet_Protocol_HttpSourceException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceException);
            _ = new global::NuGet.Protocol.HttpSourceException(default(string)!);
            _ = new global::NuGet.Protocol.HttpSourceException(default(string)!, default(global::System.Exception)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0119_NuGet_Protocol_HttpSourceRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceRequest);
            _ = global::NuGet.Protocol.HttpSourceRequest.DefaultRequestTimeout;
            _ = new global::NuGet.Protocol.HttpSourceRequest(default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = new global::NuGet.Protocol.HttpSourceRequest(default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!);
            _ = new global::NuGet.Protocol.HttpSourceRequest(default(global::System.Func<global::System.Net.Http.HttpRequestMessage>)!);
            _ = default(global::NuGet.Protocol.HttpSourceRequest)!.DownloadTimeout;
            default(global::NuGet.Protocol.HttpSourceRequest)!.DownloadTimeout = default(global::System.TimeSpan);
            _ = default(global::NuGet.Protocol.HttpSourceRequest)!.IgnoreNotFounds;
            default(global::NuGet.Protocol.HttpSourceRequest)!.IgnoreNotFounds = default(bool);
            _ = default(global::NuGet.Protocol.HttpSourceRequest)!.IsLastAttempt;
            default(global::NuGet.Protocol.HttpSourceRequest)!.IsLastAttempt = default(bool);
            _ = default(global::NuGet.Protocol.HttpSourceRequest)!.IsRetry;
            default(global::NuGet.Protocol.HttpSourceRequest)!.IsRetry = default(bool);
            _ = default(global::NuGet.Protocol.HttpSourceRequest)!.MaxTries;
            default(global::NuGet.Protocol.HttpSourceRequest)!.MaxTries = default(int);
            _ = default(global::NuGet.Protocol.HttpSourceRequest)!.RequestFactory;
            _ = default(global::NuGet.Protocol.HttpSourceRequest)!.RequestTimeout;
            default(global::NuGet.Protocol.HttpSourceRequest)!.RequestTimeout = default(global::System.TimeSpan);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0120_NuGet_Protocol_HttpSourceResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceResource);
            _ = new global::NuGet.Protocol.HttpSourceResource(default(global::NuGet.Protocol.HttpSource)!);
            _ = default(global::NuGet.Protocol.HttpSourceResource)!.HttpSource;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0121_NuGet_Protocol_HttpSourceResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceResourceProvider);
            _ = new global::NuGet.Protocol.HttpSourceResourceProvider();
            _ = global::NuGet.Protocol.HttpSourceResourceProvider.Throttle;
            global::NuGet.Protocol.HttpSourceResourceProvider.Throttle = default(global::NuGet.Protocol.IThrottle)!;
            _ = default(global::NuGet.Protocol.HttpSourceResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0122_NuGet_Protocol_HttpSourceResult()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceResult);
            _ = new global::NuGet.Protocol.HttpSourceResult(default(global::NuGet.Protocol.HttpSourceResultStatus));
            _ = new global::NuGet.Protocol.HttpSourceResult(default(global::NuGet.Protocol.HttpSourceResultStatus), default(string)!, default(global::System.IO.Stream)!);
            _ = default(global::NuGet.Protocol.HttpSourceResult)!.CacheFile;
            _ = default(global::NuGet.Protocol.HttpSourceResult)!.Status;
            _ = default(global::NuGet.Protocol.HttpSourceResult)!.Stream;
            default(global::NuGet.Protocol.HttpSourceResult)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0123_NuGet_Protocol_HttpSourceResultStatus()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpSourceResultStatus);
            _ = global::NuGet.Protocol.HttpSourceResultStatus.NotFound;
            _ = global::NuGet.Protocol.HttpSourceResultStatus.NoContent;
            _ = global::NuGet.Protocol.HttpSourceResultStatus.OpenedFromDisk;
            _ = global::NuGet.Protocol.HttpSourceResultStatus.OpenedFromNetwork;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0124_NuGet_Protocol_HttpStreamValidation()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.HttpStreamValidation);
            global::NuGet.Protocol.HttpStreamValidation.ValidateJObject(default(string)!, default(global::System.IO.Stream)!);
            global::NuGet.Protocol.HttpStreamValidation.ValidateNupkg(default(string)!, default(global::System.IO.Stream)!);
            global::NuGet.Protocol.HttpStreamValidation.ValidateXml(default(string)!, default(global::System.IO.Stream)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0125_NuGet_Protocol_IHttpRetryHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.IHttpRetryHandler);
            _ = default(global::NuGet.Protocol.IHttpRetryHandler)!.SendAsync(default(global::NuGet.Protocol.HttpRetryHandlerRequest)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.IHttpRetryHandler)!.SendAsync(default(global::NuGet.Protocol.HttpRetryHandlerRequest)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0126_NuGet_Protocol_IThrottle()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.IThrottle);
            default(global::NuGet.Protocol.IThrottle)!.Release();
            _ = default(global::NuGet.Protocol.IThrottle)!.WaitAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0127_NuGet_Protocol_IV2FeedParser()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.IV2FeedParser);
            _ = default(global::NuGet.Protocol.IV2FeedParser)!.GetPackagesPageAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.IV2FeedParser)!.GetSearchPageAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0128_NuGet_Protocol_IVulnerabilityInfoResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.IVulnerabilityInfoResource);
            _ = default(global::NuGet.Protocol.IVulnerabilityInfoResource)!.GetVulnerabilityInfoAsync(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0129_NuGet_Protocol_InvalidCacheProtocolException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.InvalidCacheProtocolException);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0130_NuGet_Protocol_JsonExtensions()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.JsonExtensions);
            _ = global::NuGet.Protocol.JsonExtensions.ObjectSerializationSettings;
            _ = global::NuGet.Protocol.JsonExtensions.JsonSerializationMaxDepth;
            // Excluded: APIs marked [RequiresUnreferencedCode]/[RequiresDynamicCode] (NSJ reflection-based)
            // _ = global::NuGet.Protocol.JsonExtensions.FromJToken<object>(default(global::Newtonsoft.Json.Linq.JToken)!);
            // _ = global::NuGet.Protocol.JsonExtensions.FromJToken(default(global::Newtonsoft.Json.Linq.JToken)!, default(global::System.Type)!);
            // _ = global::NuGet.Protocol.JsonExtensions.FromJson<object>(default(string)!);
            // _ = global::NuGet.Protocol.JsonExtensions.FromJson<object>(default(string)!, default(global::Newtonsoft.Json.JsonSerializerSettings)!);
            // _ = global::NuGet.Protocol.JsonExtensions.FromJson(default(string)!, default(global::System.Type)!);
            _ = global::NuGet.Protocol.JsonExtensions.GetBoolean(default(global::Newtonsoft.Json.Linq.JObject)!, default(string)!);
            // _ = global::NuGet.Protocol.JsonExtensions.GetJObjectProperty<object>(default(global::Newtonsoft.Json.Linq.JObject)!, default(string)!);
            // _ = global::NuGet.Protocol.JsonExtensions.ToJToken(default(object)!);
            // _ = global::NuGet.Protocol.JsonExtensions.ToJson(default(object)!, default(global::Newtonsoft.Json.Formatting));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0131_NuGet_Protocol_JsonProperties()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.JsonProperties);
            _ = global::NuGet.Protocol.JsonProperties.Data;
            _ = global::NuGet.Protocol.JsonProperties.SubjectId;
            _ = global::NuGet.Protocol.JsonProperties.Type;
            _ = global::NuGet.Protocol.JsonProperties.PackageId;
            _ = global::NuGet.Protocol.JsonProperties.Version;
            _ = global::NuGet.Protocol.JsonProperties.Title;
            _ = global::NuGet.Protocol.JsonProperties.Summary;
            _ = global::NuGet.Protocol.JsonProperties.Description;
            _ = global::NuGet.Protocol.JsonProperties.Authors;
            _ = global::NuGet.Protocol.JsonProperties.Owners;
            _ = global::NuGet.Protocol.JsonProperties.IconUrl;
            _ = global::NuGet.Protocol.JsonProperties.LicenseUrl;
            _ = global::NuGet.Protocol.JsonProperties.LicenseExpression;
            _ = global::NuGet.Protocol.JsonProperties.LicenseExpressionVersion;
            _ = global::NuGet.Protocol.JsonProperties.ProjectUrl;
            _ = global::NuGet.Protocol.JsonProperties.ReadmeUrl;
            _ = global::NuGet.Protocol.JsonProperties.ReadmeFileUrl;
            _ = global::NuGet.Protocol.JsonProperties.Tags;
            _ = global::NuGet.Protocol.JsonProperties.DownloadCount;
            _ = global::NuGet.Protocol.JsonProperties.Created;
            _ = global::NuGet.Protocol.JsonProperties.LastEdited;
            _ = global::NuGet.Protocol.JsonProperties.Published;
            _ = global::NuGet.Protocol.JsonProperties.RequireLicenseAcceptance;
            _ = global::NuGet.Protocol.JsonProperties.DependencyGroups;
            _ = global::NuGet.Protocol.JsonProperties.LatestVersion;
            _ = global::NuGet.Protocol.JsonProperties.TargetFramework;
            _ = global::NuGet.Protocol.JsonProperties.Dependencies;
            _ = global::NuGet.Protocol.JsonProperties.Range;
            _ = global::NuGet.Protocol.JsonProperties.MinimumClientVersion;
            _ = global::NuGet.Protocol.JsonProperties.Language;
            _ = global::NuGet.Protocol.JsonProperties.PackageContent;
            _ = global::NuGet.Protocol.JsonProperties.Versions;
            _ = global::NuGet.Protocol.JsonProperties.PrefixReserved;
            _ = global::NuGet.Protocol.JsonProperties.Listed;
            _ = global::NuGet.Protocol.JsonProperties.Subject;
            _ = global::NuGet.Protocol.JsonProperties.Issuer;
            _ = global::NuGet.Protocol.JsonProperties.NotBefore;
            _ = global::NuGet.Protocol.JsonProperties.NotAfter;
            _ = global::NuGet.Protocol.JsonProperties.ContentUrl;
            _ = global::NuGet.Protocol.JsonProperties.SigningCertificates;
            _ = global::NuGet.Protocol.JsonProperties.AllRepositorySigned;
            _ = global::NuGet.Protocol.JsonProperties.Fingerprints;
            _ = global::NuGet.Protocol.JsonProperties.Deprecation;
            _ = global::NuGet.Protocol.JsonProperties.DeprecationMessage;
            _ = global::NuGet.Protocol.JsonProperties.DeprecationReasons;
            _ = global::NuGet.Protocol.JsonProperties.AlternatePackage;
            _ = global::NuGet.Protocol.JsonProperties.Vulnerabilities;
            _ = global::NuGet.Protocol.JsonProperties.AdvisoryUrl;
            _ = global::NuGet.Protocol.JsonProperties.Severity;
            _ = global::NuGet.Protocol.JsonProperties.Url;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0132_NuGet_Protocol_LegacyFeedCapabilityResourceV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LegacyFeedCapabilityResourceV2Feed);
            _ = new global::NuGet.Protocol.LegacyFeedCapabilityResourceV2Feed(default(global::NuGet.Protocol.V2FeedParser)!, default(string)!);
            _ = default(global::NuGet.Protocol.LegacyFeedCapabilityResourceV2Feed)!.SupportsIsAbsoluteLatestVersionAsync(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LegacyFeedCapabilityResourceV2Feed)!.SupportsSearchAsync(default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0133_NuGet_Protocol_LocalAutoCompleteResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalAutoCompleteResource);
            _ = new global::NuGet.Protocol.LocalAutoCompleteResource(default(global::NuGet.Protocol.FindLocalPackagesResource)!);
            _ = default(global::NuGet.Protocol.LocalAutoCompleteResource)!.IdStartsWith(default(string)!, default(bool), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalAutoCompleteResource)!.VersionStartsWith(default(string)!, default(string)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0134_NuGet_Protocol_LocalAutoCompleteResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalAutoCompleteResourceProvider);
            _ = new global::NuGet.Protocol.LocalAutoCompleteResourceProvider();
            _ = default(global::NuGet.Protocol.LocalAutoCompleteResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0135_NuGet_Protocol_LocalDependencyInfoResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalDependencyInfoResource);
            _ = new global::NuGet.Protocol.LocalDependencyInfoResource(default(global::NuGet.Protocol.FindLocalPackagesResource)!, default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = default(global::NuGet.Protocol.LocalDependencyInfoResource)!.ResolvePackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalDependencyInfoResource)!.ResolvePackages(default(string)!, default(global::NuGet.Frameworks.NuGetFramework)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0136_NuGet_Protocol_LocalDependencyInfoResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalDependencyInfoResourceProvider);
            _ = new global::NuGet.Protocol.LocalDependencyInfoResourceProvider();
            _ = default(global::NuGet.Protocol.LocalDependencyInfoResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0137_NuGet_Protocol_LocalDownloadResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalDownloadResource);
            _ = new global::NuGet.Protocol.LocalDownloadResource(default(string)!, default(global::NuGet.Protocol.FindLocalPackagesResource)!);
            _ = default(global::NuGet.Protocol.LocalDownloadResource)!.GetDownloadResourceResultAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0138_NuGet_Protocol_LocalDownloadResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalDownloadResourceProvider);
            _ = new global::NuGet.Protocol.LocalDownloadResourceProvider();
            _ = default(global::NuGet.Protocol.LocalDownloadResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0139_NuGet_Protocol_LocalFolderUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalFolderUtility);
            global::NuGet.Protocol.LocalFolderUtility.EnsurePackageFileExists(default(string)!, default(global::System.Collections.Generic.IEnumerable<string>)!);
            global::NuGet.Protocol.LocalFolderUtility.GenerateNupkgMetadataFile(default(string)!, default(string)!, default(string)!, default(string)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetAndVerifyRootDirectory(default(string)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetDistinctPackages(default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.LocalPackageInfo>)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetIdentityFromNupkgPath(default(global::System.IO.FileInfo)!, default(string)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetLocalFeedType(default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetNupkgsFromFlatFolder(default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetNupkgsFromFlatFolder(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetNupkgsFromFlatFolder(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetNupkgsFromFlatFolder(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackage(default(global::System.Uri)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackageV2(default(string)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackageV2(default(string)!, default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackageV2(default(string)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackageV2(default(string)!, default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackageV3(default(string)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackageV3(default(string)!, default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesConfigFolderPackage(default(string)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesConfigFolderPackage(default(string)!, default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesConfigFolderPackages(default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesConfigFolderPackages(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesConfigFolderPackages(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV2(default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV2(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV2(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV2(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV3(default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV3(default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV3(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.GetPackagesV3(default(string)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.LocalFolderUtility.GetVersionFromFileName(default(string)!, default(string)!, default(string)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.IsPossiblePackageMatch(default(global::System.IO.FileInfo)!, default(global::NuGet.Packaging.Core.PackageIdentity)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.IsPossiblePackageMatch(default(global::System.IO.FileInfo)!, default(string)!);
            _ = global::NuGet.Protocol.LocalFolderUtility.ResolvePackageFromPath(default(string)!, default(bool));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0140_NuGet_Protocol_LocalMetadataResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalMetadataResource);
            _ = new global::NuGet.Protocol.LocalMetadataResource(default(global::NuGet.Protocol.FindLocalPackagesResource)!);
            _ = default(global::NuGet.Protocol.LocalMetadataResource)!.Exists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalMetadataResource)!.Exists(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalMetadataResource)!.GetLatestVersions(default(global::System.Collections.Generic.IEnumerable<string>)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalMetadataResource)!.GetVersions(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0141_NuGet_Protocol_LocalMetadataResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalMetadataResourceProvider);
            _ = new global::NuGet.Protocol.LocalMetadataResourceProvider();
            _ = default(global::NuGet.Protocol.LocalMetadataResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0142_NuGet_Protocol_LocalPackageArchiveDownloader()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageArchiveDownloader);
            _ = new global::NuGet.Protocol.LocalPackageArchiveDownloader(default(string)!, default(string)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Common.ILogger)!);
            _ = default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.ContentReader;
            _ = default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.CoreReader;
            _ = default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.SignedPackageReader;
            _ = default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.Source;
            _ = default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.CopyNupkgFileToAsync(default(string)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.Dispose();
            _ = default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.GetPackageHashAsync(default(string)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.SetExceptionHandler(default(global::System.Func<global::System.Exception, global::System.Threading.Tasks.Task<bool>>)!);
            default(global::NuGet.Protocol.LocalPackageArchiveDownloader)!.SetThrottle(default(global::System.Threading.SemaphoreSlim)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0143_NuGet_Protocol_LocalPackageFileCache()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageFileCache);
            _ = new global::NuGet.Protocol.LocalPackageFileCache();
            _ = default(global::NuGet.Protocol.LocalPackageFileCache)!.GetOrAddFiles(default(string)!);
            _ = default(global::NuGet.Protocol.LocalPackageFileCache)!.GetOrAddNuspec(default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.LocalPackageFileCache)!.GetOrAddRuntimeGraph(default(string)!);
            _ = default(global::NuGet.Protocol.LocalPackageFileCache)!.GetOrAddSha512(default(string)!);
            _ = default(global::NuGet.Protocol.LocalPackageFileCache)!.Sha512Exists(default(string)!);
            default(global::NuGet.Protocol.LocalPackageFileCache)!.UpdateLastAccessTime(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0144_NuGet_Protocol_LocalPackageInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageInfo);
            _ = new global::NuGet.Protocol.LocalPackageInfo(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!, default(global::System.DateTime), default(global::System.Lazy<global::NuGet.Packaging.NuspecReader>)!, default(bool));
            _ = default(global::NuGet.Protocol.LocalPackageInfo)!.Identity;
            _ = default(global::NuGet.Protocol.LocalPackageInfo)!.IsNupkg;
            _ = default(global::NuGet.Protocol.LocalPackageInfo)!.LastWriteTimeUtc;
            _ = default(global::NuGet.Protocol.LocalPackageInfo)!.Nuspec;
            _ = default(global::NuGet.Protocol.LocalPackageInfo)!.Path;
            _ = default(global::NuGet.Protocol.LocalPackageInfo)!.GetReader();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0145_NuGet_Protocol_LocalPackageListResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageListResource);
            _ = new global::NuGet.Protocol.LocalPackageListResource(default(global::NuGet.Protocol.Core.Types.PackageSearchResource)!, default(string)!);
            _ = default(global::NuGet.Protocol.LocalPackageListResource)!.Source;
            _ = default(global::NuGet.Protocol.LocalPackageListResource)!.ListAsync(default(string)!, default(bool), default(bool), default(bool), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0146_NuGet_Protocol_LocalPackageMetadataResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageMetadataResource);
            _ = new global::NuGet.Protocol.LocalPackageMetadataResource(default(global::NuGet.Protocol.FindLocalPackagesResource)!);
            _ = default(global::NuGet.Protocol.LocalPackageMetadataResource)!.GetMetadataAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalPackageMetadataResource)!.GetMetadataAsync(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0147_NuGet_Protocol_LocalPackageMetadataResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageMetadataResourceProvider);
            _ = new global::NuGet.Protocol.LocalPackageMetadataResourceProvider();
            _ = default(global::NuGet.Protocol.LocalPackageMetadataResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0148_NuGet_Protocol_LocalPackageSearchMetadata()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageSearchMetadata);
            _ = new global::NuGet.Protocol.LocalPackageSearchMetadata(default(global::NuGet.Protocol.LocalPackageInfo)!);
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Authors;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.DependencySets;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Description;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.DownloadCount;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.IconUrl;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Identity;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.IsListed;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.LicenseMetadata;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.LicenseUrl;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Owners;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.OwnersList;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.PackageDetailsUrl;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.PackagePath;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.PackageReader;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.PrefixReserved;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.ProjectUrl;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Published;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.ReadmeFileUrl;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.ReadmeUrl;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.ReportAbuseUrl;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.RequireLicenseAcceptance;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Summary;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Tags;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Title;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.Vulnerabilities;
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.GetDeprecationMetadataAsync();
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.GetVersionsAsync();
            _ = default(global::NuGet.Protocol.LocalPackageSearchMetadata)!.LoadFileAsText(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0149_NuGet_Protocol_LocalPackageSearchResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageSearchResource);
            _ = new global::NuGet.Protocol.LocalPackageSearchResource(default(global::NuGet.Protocol.FindLocalPackagesResource)!);
            _ = default(global::NuGet.Protocol.LocalPackageSearchResource)!.SearchAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0150_NuGet_Protocol_LocalPackageSearchResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalPackageSearchResourceProvider);
            _ = new global::NuGet.Protocol.LocalPackageSearchResourceProvider();
            _ = default(global::NuGet.Protocol.LocalPackageSearchResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0151_NuGet_Protocol_LocalRepositories_LocalPackageListResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalRepositories.LocalPackageListResourceProvider);
            _ = new global::NuGet.Protocol.LocalRepositories.LocalPackageListResourceProvider();
            _ = default(global::NuGet.Protocol.LocalRepositories.LocalPackageListResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0152_NuGet_Protocol_LocalV2FindPackageByIdResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalV2FindPackageByIdResource);
            _ = new global::NuGet.Protocol.LocalV2FindPackageByIdResource(default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.LocalV2FindPackageByIdResource)!.CopyNupkgToStreamAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV2FindPackageByIdResource)!.DoesPackageExistAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV2FindPackageByIdResource)!.GetAllVersionsAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV2FindPackageByIdResource)!.GetDependencyInfoAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV2FindPackageByIdResource)!.GetPackageDownloaderAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0153_NuGet_Protocol_LocalV2FindPackageByIdResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalV2FindPackageByIdResourceProvider);
            _ = new global::NuGet.Protocol.LocalV2FindPackageByIdResourceProvider();
            _ = default(global::NuGet.Protocol.LocalV2FindPackageByIdResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0154_NuGet_Protocol_LocalV3FindPackageByIdResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalV3FindPackageByIdResource);
            _ = new global::NuGet.Protocol.LocalV3FindPackageByIdResource(default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.IsFallbackFolder;
            default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.IsFallbackFolder = default(bool);
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.PackageFileCache;
            default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.PackageFileCache = default(global::NuGet.Protocol.LocalPackageFileCache)!;
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.CopyNupkgToStreamAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.DoesPackageExistAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.GetAllVersionsAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.GetDependencyInfoAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResource)!.GetPackageDownloaderAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0155_NuGet_Protocol_LocalV3FindPackageByIdResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.LocalV3FindPackageByIdResourceProvider);
            _ = new global::NuGet.Protocol.LocalV3FindPackageByIdResourceProvider();
            _ = default(global::NuGet.Protocol.LocalV3FindPackageByIdResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0156_NuGet_Protocol_MetadataFieldConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.MetadataFieldConverter);
            _ = new global::NuGet.Protocol.MetadataFieldConverter();
            _ = default(global::NuGet.Protocol.MetadataFieldConverter)!.CanWrite;
            _ = default(global::NuGet.Protocol.MetadataFieldConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.MetadataFieldConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.MetadataFieldConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0157_NuGet_Protocol_MetadataReferenceCache()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.MetadataReferenceCache);
            _ = new global::NuGet.Protocol.MetadataReferenceCache();
            _ = default(global::NuGet.Protocol.MetadataReferenceCache)!.GetObject<object>(default(object)!);
            _ = default(global::NuGet.Protocol.MetadataReferenceCache)!.GetString(default(string)!);
            _ = default(global::NuGet.Protocol.MetadataReferenceCache)!.GetVersion(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0158_NuGet_Protocol_MetadataResourceV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.MetadataResourceV2Feed);
            _ = new global::NuGet.Protocol.MetadataResourceV2Feed(default(global::NuGet.Protocol.V2FeedParser)!, default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = default(global::NuGet.Protocol.MetadataResourceV2Feed)!.Exists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.MetadataResourceV2Feed)!.Exists(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.MetadataResourceV2Feed)!.GetLatestVersions(default(global::System.Collections.Generic.IEnumerable<string>)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.MetadataResourceV2Feed)!.GetVersions(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0159_NuGet_Protocol_MetadataResourceV2FeedProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.MetadataResourceV2FeedProvider);
            _ = new global::NuGet.Protocol.MetadataResourceV2FeedProvider();
            _ = default(global::NuGet.Protocol.MetadataResourceV2FeedProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0160_NuGet_Protocol_MetadataResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.MetadataResourceV3);
            _ = new global::NuGet.Protocol.MetadataResourceV3(default(global::NuGet.Protocol.RegistrationResourceV3)!);
            _ = default(global::NuGet.Protocol.MetadataResourceV3)!.Exists(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.MetadataResourceV3)!.Exists(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.MetadataResourceV3)!.GetLatestVersions(default(global::System.Collections.Generic.IEnumerable<string>)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.MetadataResourceV3)!.GetVersions(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0161_NuGet_Protocol_MetadataResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.MetadataResourceV3Provider);
            _ = new global::NuGet.Protocol.MetadataResourceV3Provider();
            _ = default(global::NuGet.Protocol.MetadataResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0162_NuGet_Protocol_Model_GetVulnerabilityInfoResult()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Model.GetVulnerabilityInfoResult);
            _ = new global::NuGet.Protocol.Model.GetVulnerabilityInfoResult(default(global::System.Collections.Generic.IReadOnlyList<global::System.Collections.Generic.IReadOnlyDictionary<string, global::System.Collections.Generic.IReadOnlyList<global::NuGet.Protocol.Model.PackageVulnerabilityInfo>>>)!, default(global::System.AggregateException)!);
            _ = default(global::NuGet.Protocol.Model.GetVulnerabilityInfoResult)!.Exceptions;
            _ = default(global::NuGet.Protocol.Model.GetVulnerabilityInfoResult)!.KnownVulnerabilities;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0163_NuGet_Protocol_Model_PackageVulnerabilityInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Model.PackageVulnerabilityInfo);
            _ = new global::NuGet.Protocol.Model.PackageVulnerabilityInfo(default(global::System.Uri)!, default(global::NuGet.Protocol.PackageVulnerabilitySeverity), default(global::NuGet.Versioning.VersionRange)!);
            _ = default(global::NuGet.Protocol.Model.PackageVulnerabilityInfo)!.Severity;
            _ = default(global::NuGet.Protocol.Model.PackageVulnerabilityInfo)!.Url;
            _ = default(global::NuGet.Protocol.Model.PackageVulnerabilityInfo)!.Versions;
            _ = default(global::NuGet.Protocol.Model.PackageVulnerabilityInfo)!.Equals(default(global::NuGet.Protocol.Model.PackageVulnerabilityInfo)!);
            _ = default(global::NuGet.Protocol.Model.PackageVulnerabilityInfo)!.Equals(default(object)!);
            _ = default(global::NuGet.Protocol.Model.PackageVulnerabilityInfo)!.GetHashCode();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0164_NuGet_Protocol_Model_V3VulnerabilityIndexEntry()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Model.V3VulnerabilityIndexEntry);
            _ = new global::NuGet.Protocol.Model.V3VulnerabilityIndexEntry(default(string)!, default(global::System.Uri)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Model.V3VulnerabilityIndexEntry)!.Comment;
            _ = default(global::NuGet.Protocol.Model.V3VulnerabilityIndexEntry)!.Name;
            _ = default(global::NuGet.Protocol.Model.V3VulnerabilityIndexEntry)!.Updated;
            _ = default(global::NuGet.Protocol.Model.V3VulnerabilityIndexEntry)!.Url;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0165_NuGet_Protocol_NuGetVersionConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.NuGetVersionConverter);
            _ = new global::NuGet.Protocol.NuGetVersionConverter();
            _ = default(global::NuGet.Protocol.NuGetVersionConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.NuGetVersionConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.NuGetVersionConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0166_NuGet_Protocol_NullThrottle()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.NullThrottle);
            _ = new global::NuGet.Protocol.NullThrottle();
            _ = global::NuGet.Protocol.NullThrottle.Instance;
            default(global::NuGet.Protocol.NullThrottle)!.Release();
            _ = default(global::NuGet.Protocol.NullThrottle)!.WaitAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0167_NuGet_Protocol_ODataServiceDocumentResourceV2()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ODataServiceDocumentResourceV2);
            _ = new global::NuGet.Protocol.ODataServiceDocumentResourceV2(default(string)!, default(global::System.DateTime));
            _ = default(global::NuGet.Protocol.ODataServiceDocumentResourceV2)!.BaseAddress;
            _ = default(global::NuGet.Protocol.ODataServiceDocumentResourceV2)!.RequestTime;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0168_NuGet_Protocol_ODataServiceDocumentResourceV2Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ODataServiceDocumentResourceV2Provider);
            _ = new global::NuGet.Protocol.ODataServiceDocumentResourceV2Provider();
            _ = default(global::NuGet.Protocol.ODataServiceDocumentResourceV2Provider)!.MaxCacheDuration;
            _ = default(global::NuGet.Protocol.ODataServiceDocumentResourceV2Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0170_NuGet_Protocol_PackageDeprecationMetadata()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageDeprecationMetadata);
            _ = new global::NuGet.Protocol.PackageDeprecationMetadata();
            _ = default(global::NuGet.Protocol.PackageDeprecationMetadata)!.AlternatePackage;
            _ = default(global::NuGet.Protocol.PackageDeprecationMetadata)!.Message;
            _ = default(global::NuGet.Protocol.PackageDeprecationMetadata)!.Reasons;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0171_NuGet_Protocol_PackageDetailsUriResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageDetailsUriResourceV3);
            _ = global::NuGet.Protocol.PackageDetailsUriResourceV3.CreateOrNull(default(string)!);
            _ = default(global::NuGet.Protocol.PackageDetailsUriResourceV3)!.GetUri(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0172_NuGet_Protocol_PackageDetailsUriResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageDetailsUriResourceV3Provider);
            _ = new global::NuGet.Protocol.PackageDetailsUriResourceV3Provider();
            _ = default(global::NuGet.Protocol.PackageDetailsUriResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0173_NuGet_Protocol_PackageMetadataResourceV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageMetadataResourceV2Feed);
            _ = new global::NuGet.Protocol.PackageMetadataResourceV2Feed(default(global::NuGet.Protocol.HttpSourceResource)!, default(string)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.PackageMetadataResourceV2Feed)!.GetMetadataAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.PackageMetadataResourceV2Feed)!.GetMetadataAsync(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0174_NuGet_Protocol_PackageMetadataResourceV2FeedProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageMetadataResourceV2FeedProvider);
            _ = new global::NuGet.Protocol.PackageMetadataResourceV2FeedProvider();
            _ = default(global::NuGet.Protocol.PackageMetadataResourceV2FeedProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0175_NuGet_Protocol_PackageMetadataResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageMetadataResourceV3);
            _ = new global::NuGet.Protocol.PackageMetadataResourceV3(default(global::NuGet.Protocol.HttpSource)!, default(global::NuGet.Protocol.RegistrationResourceV3)!, default(global::NuGet.Protocol.ReportAbuseResourceV3)!, default(global::NuGet.Protocol.PackageDetailsUriResourceV3)!);
            _ = default(global::NuGet.Protocol.PackageMetadataResourceV3)!.GetMetadataAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.PackageMetadataResourceV3)!.GetMetadataAsync(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0176_NuGet_Protocol_PackageMetadataResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageMetadataResourceV3Provider);
            _ = new global::NuGet.Protocol.PackageMetadataResourceV3Provider();
            _ = default(global::NuGet.Protocol.PackageMetadataResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0177_NuGet_Protocol_PackageNotFoundProtocolException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageNotFoundProtocolException);
            _ = new global::NuGet.Protocol.PackageNotFoundProtocolException(default(global::NuGet.Packaging.Core.PackageIdentity)!);
            _ = new global::NuGet.Protocol.PackageNotFoundProtocolException(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::System.Exception)!);
            _ = default(global::NuGet.Protocol.PackageNotFoundProtocolException)!.PackageIdentity;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0178_NuGet_Protocol_PackageSearchMetadata()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageSearchMetadata);
            _ = new global::NuGet.Protocol.PackageSearchMetadata();
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Authors;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.DependencySets;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.DependencySetsInternal;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.DeprecationMetadata;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Description;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.DownloadCount;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.IconUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Identity;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.IsListed;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.LicenseExpression;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.LicenseExpressionVersion;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.LicenseMetadata;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.LicenseUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Owners;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.OwnersList;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.PackageDetailsUrl;
            default(global::NuGet.Protocol.PackageSearchMetadata)!.PackageDetailsUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.PackageId;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.ParsedVersions;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.PrefixReserved;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.ProjectUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Published;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.ReadmeFileUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.ReadmeUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.ReportAbuseUrl;
            default(global::NuGet.Protocol.PackageSearchMetadata)!.ReportAbuseUrl = default(global::System.Uri)!;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.RequireLicenseAcceptance;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Summary;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Tags;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Title;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Version;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.Vulnerabilities;
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.GetDeprecationMetadataAsync();
            _ = default(global::NuGet.Protocol.PackageSearchMetadata)!.GetVersionsAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0179_NuGet_Protocol_PackageSearchMetadataRegistration()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageSearchMetadataRegistration);
            _ = new global::NuGet.Protocol.PackageSearchMetadataRegistration();
            _ = default(global::NuGet.Protocol.PackageSearchMetadataRegistration)!.CatalogUri;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0180_NuGet_Protocol_PackageSearchMetadataV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageSearchMetadataV2Feed);
            _ = new global::NuGet.Protocol.PackageSearchMetadataV2Feed(default(global::NuGet.Protocol.V2FeedPackageInfo)!);
            _ = new global::NuGet.Protocol.PackageSearchMetadataV2Feed(default(global::NuGet.Protocol.V2FeedPackageInfo)!, default(global::NuGet.Protocol.MetadataReferenceCache)!);
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Authors;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Created;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.DependencySets;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.DeprecationMetadata;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Description;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.DownloadCount;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.IconUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Identity;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.IsListed;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.LastEdited;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.LicenseMetadata;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.LicenseUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Owners;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.OwnersList;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.PackageDetailsUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.PackageId;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.PrefixReserved;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.ProjectUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Published;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.ReadmeFileUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.ReadmeUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.ReportAbuseUrl;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.RequireLicenseAcceptance;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Summary;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Tags;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Title;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Version;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.Vulnerabilities;
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.GetDeprecationMetadataAsync();
            _ = default(global::NuGet.Protocol.PackageSearchMetadataV2Feed)!.GetVersionsAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0181_NuGet_Protocol_PackageSearchResourceV2Feed()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageSearchResourceV2Feed);
            _ = new global::NuGet.Protocol.PackageSearchResourceV2Feed(default(global::NuGet.Protocol.HttpSourceResource)!, default(string)!, default(global::NuGet.Configuration.PackageSource)!);
            _ = default(global::NuGet.Protocol.PackageSearchResourceV2Feed)!.SearchAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0182_NuGet_Protocol_PackageSearchResourceV2FeedProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageSearchResourceV2FeedProvider);
            _ = new global::NuGet.Protocol.PackageSearchResourceV2FeedProvider();
            _ = default(global::NuGet.Protocol.PackageSearchResourceV2FeedProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0183_NuGet_Protocol_PackageSearchResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageSearchResourceV3);
            _ = default(global::NuGet.Protocol.PackageSearchResourceV3)!.SearchAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0184_NuGet_Protocol_PackageSearchResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageSearchResourceV3Provider);
            _ = new global::NuGet.Protocol.PackageSearchResourceV3Provider();
            _ = default(global::NuGet.Protocol.PackageSearchResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0185_NuGet_Protocol_PackageUpdateResourceV2Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageUpdateResourceV2Provider);
            _ = new global::NuGet.Protocol.PackageUpdateResourceV2Provider();
            _ = default(global::NuGet.Protocol.PackageUpdateResourceV2Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0186_NuGet_Protocol_PackageUpdateResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageUpdateResourceV3Provider);
            _ = new global::NuGet.Protocol.PackageUpdateResourceV3Provider();
            _ = default(global::NuGet.Protocol.PackageUpdateResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0187_NuGet_Protocol_PackageVulnerabilityMetadata()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageVulnerabilityMetadata);
            _ = new global::NuGet.Protocol.PackageVulnerabilityMetadata(default(global::System.Uri)!, default(int));
            _ = new global::NuGet.Protocol.PackageVulnerabilityMetadata();
            _ = default(global::NuGet.Protocol.PackageVulnerabilityMetadata)!.AdvisoryUrl;
            _ = default(global::NuGet.Protocol.PackageVulnerabilityMetadata)!.Severity;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0188_NuGet_Protocol_PackageVulnerabilitySeverity()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PackageVulnerabilitySeverity);
            _ = global::NuGet.Protocol.PackageVulnerabilitySeverity.Low;
            _ = global::NuGet.Protocol.PackageVulnerabilitySeverity.Moderate;
            _ = global::NuGet.Protocol.PackageVulnerabilitySeverity.High;
            _ = global::NuGet.Protocol.PackageVulnerabilitySeverity.Critical;
            _ = global::NuGet.Protocol.PackageVulnerabilitySeverity.Unknown;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0189_NuGet_Protocol_PluginFindPackageByIdResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.PluginFindPackageByIdResourceProvider);
            _ = new global::NuGet.Protocol.PluginFindPackageByIdResourceProvider();
            _ = default(global::NuGet.Protocol.PluginFindPackageByIdResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0190_NuGet_Protocol_Plugins_AutomaticProgressReporter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.AutomaticProgressReporter);
            _ = global::NuGet.Protocol.Plugins.AutomaticProgressReporter.Create(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.TimeSpan), default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.AutomaticProgressReporter)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0191_NuGet_Protocol_Plugins_CloseRequestHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.CloseRequestHandler);
            _ = new global::NuGet.Protocol.Plugins.CloseRequestHandler(default(global::NuGet.Protocol.Plugins.IPlugin)!);
            _ = default(global::NuGet.Protocol.Plugins.CloseRequestHandler)!.CancellationToken;
            default(global::NuGet.Protocol.Plugins.CloseRequestHandler)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.CloseRequestHandler)!.HandleResponseAsync(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0192_NuGet_Protocol_Plugins_Connection()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.Connection);
            _ = new global::NuGet.Protocol.Plugins.Connection(default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!, default(global::NuGet.Protocol.Plugins.ISender)!, default(global::NuGet.Protocol.Plugins.IReceiver)!, default(global::NuGet.Protocol.Plugins.ConnectionOptions)!);
            _ = default(global::NuGet.Protocol.Plugins.Connection)!.MessageDispatcher;
            _ = default(global::NuGet.Protocol.Plugins.Connection)!.Options;
            _ = default(global::NuGet.Protocol.Plugins.Connection)!.ProtocolVersion;
            _ = default(global::NuGet.Protocol.Plugins.Connection)!.State;
            default(global::NuGet.Protocol.Plugins.Connection)!.Faulted += default!;
            default(global::NuGet.Protocol.Plugins.Connection)!.Faulted -= default!;
            default(global::NuGet.Protocol.Plugins.Connection)!.MessageReceived += default!;
            default(global::NuGet.Protocol.Plugins.Connection)!.MessageReceived -= default!;
            default(global::NuGet.Protocol.Plugins.Connection)!.Close();
            _ = default(global::NuGet.Protocol.Plugins.Connection)!.ConnectAsync(default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.Connection)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.Connection)!.SendAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.Connection)!.SendRequestAndReceiveResponseAsync<object, object>(default(global::NuGet.Protocol.Plugins.MessageMethod), default(object)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0193_NuGet_Protocol_Plugins_ConnectionOptions()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.ConnectionOptions);
            _ = new global::NuGet.Protocol.Plugins.ConnectionOptions(default(global::NuGet.Versioning.SemanticVersion)!, default(global::NuGet.Versioning.SemanticVersion)!, default(global::System.TimeSpan), default(global::System.TimeSpan));
            _ = default(global::NuGet.Protocol.Plugins.ConnectionOptions)!.HandshakeTimeout;
            _ = default(global::NuGet.Protocol.Plugins.ConnectionOptions)!.MinimumProtocolVersion;
            _ = default(global::NuGet.Protocol.Plugins.ConnectionOptions)!.ProtocolVersion;
            _ = default(global::NuGet.Protocol.Plugins.ConnectionOptions)!.RequestTimeout;
            _ = global::NuGet.Protocol.Plugins.ConnectionOptions.CreateDefault(default(global::NuGet.Common.IEnvironmentVariableReader)!);
            default(global::NuGet.Protocol.Plugins.ConnectionOptions)!.SetRequestTimeout(default(global::System.TimeSpan));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0194_NuGet_Protocol_Plugins_ConnectionState()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.ConnectionState);
            _ = global::NuGet.Protocol.Plugins.ConnectionState.FailedToHandshake;
            _ = global::NuGet.Protocol.Plugins.ConnectionState.Closing;
            _ = global::NuGet.Protocol.Plugins.ConnectionState.Closed;
            _ = global::NuGet.Protocol.Plugins.ConnectionState.ReadyToConnect;
            _ = global::NuGet.Protocol.Plugins.ConnectionState.Connecting;
            _ = global::NuGet.Protocol.Plugins.ConnectionState.Handshaking;
            _ = global::NuGet.Protocol.Plugins.ConnectionState.Connected;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0195_NuGet_Protocol_Plugins_CopyFilesInPackageRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.CopyFilesInPackageRequest);
            _ = new global::NuGet.Protocol.Plugins.CopyFilesInPackageRequest(default(string)!, default(string)!, default(string)!, default(global::System.Collections.Generic.IEnumerable<string>)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.CopyFilesInPackageRequest)!.DestinationFolderPath;
            _ = default(global::NuGet.Protocol.Plugins.CopyFilesInPackageRequest)!.FilesInPackage;
            _ = default(global::NuGet.Protocol.Plugins.CopyFilesInPackageRequest)!.PackageId;
            _ = default(global::NuGet.Protocol.Plugins.CopyFilesInPackageRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.CopyFilesInPackageRequest)!.PackageVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0196_NuGet_Protocol_Plugins_CopyFilesInPackageResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.CopyFilesInPackageResponse);
            _ = new global::NuGet.Protocol.Plugins.CopyFilesInPackageResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(global::System.Collections.Generic.IEnumerable<string>)!);
            _ = default(global::NuGet.Protocol.Plugins.CopyFilesInPackageResponse)!.CopiedFiles;
            _ = default(global::NuGet.Protocol.Plugins.CopyFilesInPackageResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0197_NuGet_Protocol_Plugins_CopyNupkgFileRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.CopyNupkgFileRequest);
            _ = new global::NuGet.Protocol.Plugins.CopyNupkgFileRequest(default(string)!, default(string)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.CopyNupkgFileRequest)!.DestinationFilePath;
            _ = default(global::NuGet.Protocol.Plugins.CopyNupkgFileRequest)!.PackageId;
            _ = default(global::NuGet.Protocol.Plugins.CopyNupkgFileRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.CopyNupkgFileRequest)!.PackageVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0198_NuGet_Protocol_Plugins_CopyNupkgFileResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.CopyNupkgFileResponse);
            _ = new global::NuGet.Protocol.Plugins.CopyNupkgFileResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.CopyNupkgFileResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0199_NuGet_Protocol_Plugins_Fault()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.Fault);
            _ = new global::NuGet.Protocol.Plugins.Fault(default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.Fault)!.Message;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0200_NuGet_Protocol_Plugins_FaultedPluginEventArgs()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.FaultedPluginEventArgs);
            _ = new global::NuGet.Protocol.Plugins.FaultedPluginEventArgs(default(global::NuGet.Protocol.Plugins.IPlugin)!, default(global::System.Exception)!);
            _ = default(global::NuGet.Protocol.Plugins.FaultedPluginEventArgs)!.Exception;
            _ = default(global::NuGet.Protocol.Plugins.FaultedPluginEventArgs)!.Plugin;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0201_NuGet_Protocol_Plugins_GetAuthenticationCredentialsRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsRequest);
            _ = new global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsRequest(default(global::System.Uri)!, default(bool), default(bool), default(bool));
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsRequest)!.CanShowDialog;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsRequest)!.IsNonInteractive;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsRequest)!.IsRetry;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsRequest)!.Uri;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0202_NuGet_Protocol_Plugins_GetAuthenticationCredentialsResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse);
            _ = new global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse(default(string)!, default(string)!, default(string)!, default(global::System.Collections.Generic.IList<string>)!, default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse)!.AuthenticationTypes;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse)!.Message;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse)!.Password;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse)!.ResponseCode;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse)!.Username;
            _ = default(global::NuGet.Protocol.Plugins.GetAuthenticationCredentialsResponse)!.IsValid();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0203_NuGet_Protocol_Plugins_GetCredentialsRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetCredentialsRequest);
            _ = new global::NuGet.Protocol.Plugins.GetCredentialsRequest(default(string)!, default(global::System.Net.HttpStatusCode));
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsRequest)!.StatusCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0204_NuGet_Protocol_Plugins_GetCredentialsRequestHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetCredentialsRequestHandler);
            _ = new global::NuGet.Protocol.Plugins.GetCredentialsRequestHandler(default(global::NuGet.Protocol.Plugins.IPlugin)!, default(global::System.Net.IWebProxy)!, default(global::NuGet.Configuration.ICredentialService)!);
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsRequestHandler)!.CancellationToken;
            default(global::NuGet.Protocol.Plugins.GetCredentialsRequestHandler)!.AddOrUpdateSourceRepository(default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            default(global::NuGet.Protocol.Plugins.GetCredentialsRequestHandler)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsRequestHandler)!.HandleResponseAsync(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0205_NuGet_Protocol_Plugins_GetCredentialsResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetCredentialsResponse);
            _ = new global::NuGet.Protocol.Plugins.GetCredentialsResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(string)!, default(string)!, default(global::System.Collections.Generic.IReadOnlyList<string>)!);
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsResponse)!.AuthenticationTypes;
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsResponse)!.Password;
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsResponse)!.ResponseCode;
            _ = default(global::NuGet.Protocol.Plugins.GetCredentialsResponse)!.Username;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0206_NuGet_Protocol_Plugins_GetFilesInPackageRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetFilesInPackageRequest);
            _ = new global::NuGet.Protocol.Plugins.GetFilesInPackageRequest(default(string)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.GetFilesInPackageRequest)!.PackageId;
            _ = default(global::NuGet.Protocol.Plugins.GetFilesInPackageRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.GetFilesInPackageRequest)!.PackageVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0207_NuGet_Protocol_Plugins_GetFilesInPackageResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetFilesInPackageResponse);
            _ = new global::NuGet.Protocol.Plugins.GetFilesInPackageResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(global::System.Collections.Generic.IEnumerable<string>)!);
            _ = default(global::NuGet.Protocol.Plugins.GetFilesInPackageResponse)!.Files;
            _ = default(global::NuGet.Protocol.Plugins.GetFilesInPackageResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0208_NuGet_Protocol_Plugins_GetOperationClaimsRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetOperationClaimsRequest);
            _ = new global::NuGet.Protocol.Plugins.GetOperationClaimsRequest(default(string)!, default(string)!);
            _ = new global::NuGet.Protocol.Plugins.GetOperationClaimsRequest(default(string)!, default(global::Newtonsoft.Json.Linq.JObject)!);
            _ = default(global::NuGet.Protocol.Plugins.GetOperationClaimsRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.GetOperationClaimsRequest)!.ServiceIndex;
            _ = default(global::NuGet.Protocol.Plugins.GetOperationClaimsRequest)!.ServiceIndexJson;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0209_NuGet_Protocol_Plugins_GetOperationClaimsResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetOperationClaimsResponse);
            _ = new global::NuGet.Protocol.Plugins.GetOperationClaimsResponse(default(global::System.Collections.Generic.IEnumerable<global::NuGet.Protocol.Plugins.OperationClaim>)!);
            _ = default(global::NuGet.Protocol.Plugins.GetOperationClaimsResponse)!.Claims;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0210_NuGet_Protocol_Plugins_GetPackageHashRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetPackageHashRequest);
            _ = new global::NuGet.Protocol.Plugins.GetPackageHashRequest(default(string)!, default(string)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.GetPackageHashRequest)!.HashAlgorithm;
            _ = default(global::NuGet.Protocol.Plugins.GetPackageHashRequest)!.PackageId;
            _ = default(global::NuGet.Protocol.Plugins.GetPackageHashRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.GetPackageHashRequest)!.PackageVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0211_NuGet_Protocol_Plugins_GetPackageHashResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetPackageHashResponse);
            _ = new global::NuGet.Protocol.Plugins.GetPackageHashResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.GetPackageHashResponse)!.Hash;
            _ = default(global::NuGet.Protocol.Plugins.GetPackageHashResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0212_NuGet_Protocol_Plugins_GetPackageVersionsRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetPackageVersionsRequest);
            _ = new global::NuGet.Protocol.Plugins.GetPackageVersionsRequest(default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.GetPackageVersionsRequest)!.PackageId;
            _ = default(global::NuGet.Protocol.Plugins.GetPackageVersionsRequest)!.PackageSourceRepository;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0213_NuGet_Protocol_Plugins_GetPackageVersionsResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetPackageVersionsResponse);
            _ = new global::NuGet.Protocol.Plugins.GetPackageVersionsResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(global::System.Collections.Generic.IEnumerable<string>)!);
            _ = default(global::NuGet.Protocol.Plugins.GetPackageVersionsResponse)!.ResponseCode;
            _ = default(global::NuGet.Protocol.Plugins.GetPackageVersionsResponse)!.Versions;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0214_NuGet_Protocol_Plugins_GetServiceIndexRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetServiceIndexRequest);
            _ = new global::NuGet.Protocol.Plugins.GetServiceIndexRequest(default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.GetServiceIndexRequest)!.PackageSourceRepository;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0215_NuGet_Protocol_Plugins_GetServiceIndexRequestHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetServiceIndexRequestHandler);
            _ = new global::NuGet.Protocol.Plugins.GetServiceIndexRequestHandler(default(global::NuGet.Protocol.Plugins.IPlugin)!);
            _ = default(global::NuGet.Protocol.Plugins.GetServiceIndexRequestHandler)!.CancellationToken;
            default(global::NuGet.Protocol.Plugins.GetServiceIndexRequestHandler)!.AddOrUpdateSourceRepository(default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            default(global::NuGet.Protocol.Plugins.GetServiceIndexRequestHandler)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.GetServiceIndexRequestHandler)!.HandleResponseAsync(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0216_NuGet_Protocol_Plugins_GetServiceIndexResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.GetServiceIndexResponse);
            _ = new global::NuGet.Protocol.Plugins.GetServiceIndexResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(string)!);
            _ = new global::NuGet.Protocol.Plugins.GetServiceIndexResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(global::Newtonsoft.Json.Linq.JObject)!);
            _ = default(global::NuGet.Protocol.Plugins.GetServiceIndexResponse)!.ResponseCode;
            _ = default(global::NuGet.Protocol.Plugins.GetServiceIndexResponse)!.ServiceIndex;
            _ = default(global::NuGet.Protocol.Plugins.GetServiceIndexResponse)!.ServiceIndexJson;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0217_NuGet_Protocol_Plugins_HandshakeRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.HandshakeRequest);
            _ = new global::NuGet.Protocol.Plugins.HandshakeRequest(default(global::NuGet.Versioning.SemanticVersion)!, default(global::NuGet.Versioning.SemanticVersion)!);
            _ = default(global::NuGet.Protocol.Plugins.HandshakeRequest)!.MinimumProtocolVersion;
            _ = default(global::NuGet.Protocol.Plugins.HandshakeRequest)!.ProtocolVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0218_NuGet_Protocol_Plugins_HandshakeResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.HandshakeResponse);
            _ = new global::NuGet.Protocol.Plugins.HandshakeResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode), default(global::NuGet.Versioning.SemanticVersion)!);
            _ = default(global::NuGet.Protocol.Plugins.HandshakeResponse)!.ProtocolVersion;
            _ = default(global::NuGet.Protocol.Plugins.HandshakeResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0219_NuGet_Protocol_Plugins_IConnection()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IConnection);
            _ = default(global::NuGet.Protocol.Plugins.IConnection)!.MessageDispatcher;
            _ = default(global::NuGet.Protocol.Plugins.IConnection)!.Options;
            _ = default(global::NuGet.Protocol.Plugins.IConnection)!.ProtocolVersion;
            default(global::NuGet.Protocol.Plugins.IConnection)!.Faulted += default!;
            default(global::NuGet.Protocol.Plugins.IConnection)!.Faulted -= default!;
            default(global::NuGet.Protocol.Plugins.IConnection)!.MessageReceived += default!;
            default(global::NuGet.Protocol.Plugins.IConnection)!.MessageReceived -= default!;
            default(global::NuGet.Protocol.Plugins.IConnection)!.Close();
            _ = default(global::NuGet.Protocol.Plugins.IConnection)!.SendAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.IConnection)!.SendRequestAndReceiveResponseAsync<object, object>(default(global::NuGet.Protocol.Plugins.MessageMethod), default(object)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0220_NuGet_Protocol_Plugins_IIdGenerator()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IIdGenerator);
            _ = default(global::NuGet.Protocol.Plugins.IIdGenerator)!.GenerateUniqueId();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0221_NuGet_Protocol_Plugins_IMessageDispatcher()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IMessageDispatcher);
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.RequestHandlers;
            default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.Close();
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.CreateMessage(default(global::NuGet.Protocol.Plugins.MessageType), default(global::NuGet.Protocol.Plugins.MessageMethod));
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.CreateMessage<object>(default(global::NuGet.Protocol.Plugins.MessageType), default(global::NuGet.Protocol.Plugins.MessageMethod), default(object)!);
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.DispatchCancelAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.DispatchFaultAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.Fault)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.DispatchProgressAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.Progress)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.DispatchRequestAsync<object, object>(default(global::NuGet.Protocol.Plugins.MessageMethod), default(object)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.DispatchResponseAsync<object>(default(global::NuGet.Protocol.Plugins.Message)!, default(object)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.IMessageDispatcher)!.SetConnection(default(global::NuGet.Protocol.Plugins.IConnection)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0222_NuGet_Protocol_Plugins_IPlugin()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IPlugin);
            _ = default(global::NuGet.Protocol.Plugins.IPlugin)!.Connection;
            _ = default(global::NuGet.Protocol.Plugins.IPlugin)!.FilePath;
            _ = default(global::NuGet.Protocol.Plugins.IPlugin)!.Id;
            _ = default(global::NuGet.Protocol.Plugins.IPlugin)!.Name;
            default(global::NuGet.Protocol.Plugins.IPlugin)!.BeforeClose += default!;
            default(global::NuGet.Protocol.Plugins.IPlugin)!.BeforeClose -= default!;
            default(global::NuGet.Protocol.Plugins.IPlugin)!.Closed += default!;
            default(global::NuGet.Protocol.Plugins.IPlugin)!.Closed -= default!;
            default(global::NuGet.Protocol.Plugins.IPlugin)!.Close();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0223_NuGet_Protocol_Plugins_IPluginDiscoverer()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IPluginDiscoverer);
            _ = default(global::NuGet.Protocol.Plugins.IPluginDiscoverer)!.DiscoverAsync(default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0224_NuGet_Protocol_Plugins_IPluginManager()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IPluginManager);
            _ = default(global::NuGet.Protocol.Plugins.IPluginManager)!.CreatePluginsAsync(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.IPluginManager)!.FindAvailablePluginsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.IPluginManager)!.TryGetSourceAgnosticPluginAsync(default(global::NuGet.Protocol.Plugins.PluginDiscoveryResult)!, default(global::NuGet.Protocol.Plugins.OperationClaim), default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0225_NuGet_Protocol_Plugins_IPluginMulticlientUtilities()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IPluginMulticlientUtilities);
            _ = default(global::NuGet.Protocol.Plugins.IPluginMulticlientUtilities)!.DoOncePerPluginLifetimeAsync(default(string)!, default(global::System.Func<global::System.Threading.Tasks.Task>)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0226_NuGet_Protocol_Plugins_IPluginProcess()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IPluginProcess);
            _ = default(global::NuGet.Protocol.Plugins.IPluginProcess)!.ExitCode;
            _ = default(global::NuGet.Protocol.Plugins.IPluginProcess)!.Id;
            default(global::NuGet.Protocol.Plugins.IPluginProcess)!.Exited += default!;
            default(global::NuGet.Protocol.Plugins.IPluginProcess)!.Exited -= default!;
            default(global::NuGet.Protocol.Plugins.IPluginProcess)!.LineRead += default!;
            default(global::NuGet.Protocol.Plugins.IPluginProcess)!.LineRead -= default!;
            default(global::NuGet.Protocol.Plugins.IPluginProcess)!.BeginReadLine();
            default(global::NuGet.Protocol.Plugins.IPluginProcess)!.CancelRead();
            default(global::NuGet.Protocol.Plugins.IPluginProcess)!.Kill();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0227_NuGet_Protocol_Plugins_IReceiver()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IReceiver);
            default(global::NuGet.Protocol.Plugins.IReceiver)!.Faulted += default!;
            default(global::NuGet.Protocol.Plugins.IReceiver)!.Faulted -= default!;
            default(global::NuGet.Protocol.Plugins.IReceiver)!.MessageReceived += default!;
            default(global::NuGet.Protocol.Plugins.IReceiver)!.MessageReceived -= default!;
            default(global::NuGet.Protocol.Plugins.IReceiver)!.Close();
            default(global::NuGet.Protocol.Plugins.IReceiver)!.Connect();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0228_NuGet_Protocol_Plugins_IRequestHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IRequestHandler);
            _ = default(global::NuGet.Protocol.Plugins.IRequestHandler)!.CancellationToken;
            _ = default(global::NuGet.Protocol.Plugins.IRequestHandler)!.HandleResponseAsync(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0229_NuGet_Protocol_Plugins_IRequestHandlers()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IRequestHandlers);
            default(global::NuGet.Protocol.Plugins.IRequestHandlers)!.AddOrUpdate(default(global::NuGet.Protocol.Plugins.MessageMethod), default(global::System.Func<global::NuGet.Protocol.Plugins.IRequestHandler>)!, default(global::System.Func<global::NuGet.Protocol.Plugins.IRequestHandler, global::NuGet.Protocol.Plugins.IRequestHandler>)!);
            _ = default(global::NuGet.Protocol.Plugins.IRequestHandlers)!.TryAdd(default(global::NuGet.Protocol.Plugins.MessageMethod), default(global::NuGet.Protocol.Plugins.IRequestHandler)!);
            global::NuGet.Protocol.Plugins.IRequestHandler argument1;
            _ = default(global::NuGet.Protocol.Plugins.IRequestHandlers)!.TryGet(default(global::NuGet.Protocol.Plugins.MessageMethod), out argument1);
            _ = default(global::NuGet.Protocol.Plugins.IRequestHandlers)!.TryRemove(default(global::NuGet.Protocol.Plugins.MessageMethod));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0230_NuGet_Protocol_Plugins_IResponseHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.IResponseHandler);
            _ = default(global::NuGet.Protocol.Plugins.IResponseHandler)!.SendResponseAsync<object>(default(global::NuGet.Protocol.Plugins.Message)!, default(object)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0231_NuGet_Protocol_Plugins_ISender()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.ISender);
            default(global::NuGet.Protocol.Plugins.ISender)!.Close();
            default(global::NuGet.Protocol.Plugins.ISender)!.Connect();
            _ = default(global::NuGet.Protocol.Plugins.ISender)!.SendAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0232_NuGet_Protocol_Plugins_InboundRequestContext()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.InboundRequestContext);
            _ = new global::NuGet.Protocol.Plugins.InboundRequestContext(default(global::NuGet.Protocol.Plugins.IConnection)!, default(string)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.InboundRequestContext)!.RequestId;
            default(global::NuGet.Protocol.Plugins.InboundRequestContext)!.BeginFaultAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Exception)!);
            default(global::NuGet.Protocol.Plugins.InboundRequestContext)!.BeginResponseAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IRequestHandler)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!);
            default(global::NuGet.Protocol.Plugins.InboundRequestContext)!.Cancel();
            default(global::NuGet.Protocol.Plugins.InboundRequestContext)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0233_NuGet_Protocol_Plugins_InitializeRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.InitializeRequest);
            _ = new global::NuGet.Protocol.Plugins.InitializeRequest(default(string)!, default(string)!, default(global::System.TimeSpan));
            _ = default(global::NuGet.Protocol.Plugins.InitializeRequest)!.ClientVersion;
            _ = default(global::NuGet.Protocol.Plugins.InitializeRequest)!.Culture;
            _ = default(global::NuGet.Protocol.Plugins.InitializeRequest)!.RequestTimeout;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0234_NuGet_Protocol_Plugins_InitializeResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.InitializeResponse);
            _ = new global::NuGet.Protocol.Plugins.InitializeResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.InitializeResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0235_NuGet_Protocol_Plugins_JsonSerializationUtilities()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.JsonSerializationUtilities);
            _ = global::NuGet.Protocol.Plugins.JsonSerializationUtilities.Serializer;
            // Excluded: APIs marked [RequiresUnreferencedCode]/[RequiresDynamicCode] (NSJ reflection-based)
            // _ = global::NuGet.Protocol.Plugins.JsonSerializationUtilities.Deserialize<object>(default(string)!);
            // _ = global::NuGet.Protocol.Plugins.JsonSerializationUtilities.FromObject(default(object)!);
            // global::NuGet.Protocol.Plugins.JsonSerializationUtilities.Serialize(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!);
            // _ = global::NuGet.Protocol.Plugins.JsonSerializationUtilities.ToObject<object>(default(global::Newtonsoft.Json.Linq.JObject)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0236_NuGet_Protocol_Plugins_LineReadEventArgs()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.LineReadEventArgs);
            _ = new global::NuGet.Protocol.Plugins.LineReadEventArgs(default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.LineReadEventArgs)!.Line;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0237_NuGet_Protocol_Plugins_LogRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.LogRequest);
            _ = new global::NuGet.Protocol.Plugins.LogRequest(default(global::NuGet.Common.LogLevel), default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.LogRequest)!.LogLevel;
            _ = default(global::NuGet.Protocol.Plugins.LogRequest)!.Message;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0238_NuGet_Protocol_Plugins_LogRequestHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.LogRequestHandler);
            _ = new global::NuGet.Protocol.Plugins.LogRequestHandler(default(global::NuGet.Common.ILogger)!);
            _ = default(global::NuGet.Protocol.Plugins.LogRequestHandler)!.CancellationToken;
            _ = global::NuGet.Protocol.Plugins.LogRequestHandler.GetLogLevel(default(global::NuGet.Common.ILogger)!);
            _ = default(global::NuGet.Protocol.Plugins.LogRequestHandler)!.HandleResponseAsync(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.LogRequestHandler)!.SetLogger(default(global::NuGet.Common.ILogger)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0239_NuGet_Protocol_Plugins_LogResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.LogResponse);
            _ = new global::NuGet.Protocol.Plugins.LogResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.LogResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0240_NuGet_Protocol_Plugins_Message()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.Message);
            _ = new global::NuGet.Protocol.Plugins.Message(default(string)!, default(global::NuGet.Protocol.Plugins.MessageType), default(global::NuGet.Protocol.Plugins.MessageMethod), default(global::Newtonsoft.Json.Linq.JObject)!);
            _ = default(global::NuGet.Protocol.Plugins.Message)!.Method;
            _ = default(global::NuGet.Protocol.Plugins.Message)!.Payload;
            _ = default(global::NuGet.Protocol.Plugins.Message)!.RequestId;
            _ = default(global::NuGet.Protocol.Plugins.Message)!.Type;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0241_NuGet_Protocol_Plugins_MessageDispatcher()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MessageDispatcher);
            _ = new global::NuGet.Protocol.Plugins.MessageDispatcher(default(global::NuGet.Protocol.Plugins.IRequestHandlers)!, default(global::NuGet.Protocol.Plugins.IIdGenerator)!);
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.RequestHandlers;
            default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.Close();
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.CreateMessage(default(global::NuGet.Protocol.Plugins.MessageType), default(global::NuGet.Protocol.Plugins.MessageMethod));
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.CreateMessage<object>(default(global::NuGet.Protocol.Plugins.MessageType), default(global::NuGet.Protocol.Plugins.MessageMethod), default(object)!);
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.DispatchCancelAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.DispatchFaultAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.Fault)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.DispatchProgressAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.Progress)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.DispatchRequestAsync<object, object>(default(global::NuGet.Protocol.Plugins.MessageMethod), default(object)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.DispatchResponseAsync<object>(default(global::NuGet.Protocol.Plugins.Message)!, default(object)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.Dispose();
            default(global::NuGet.Protocol.Plugins.MessageDispatcher)!.SetConnection(default(global::NuGet.Protocol.Plugins.IConnection)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0242_NuGet_Protocol_Plugins_MessageEventArgs()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MessageEventArgs);
            _ = new global::NuGet.Protocol.Plugins.MessageEventArgs(default(global::NuGet.Protocol.Plugins.Message)!);
            _ = default(global::NuGet.Protocol.Plugins.MessageEventArgs)!.Message;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0243_NuGet_Protocol_Plugins_MessageMethod()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MessageMethod);
            _ = global::NuGet.Protocol.Plugins.MessageMethod.None;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.Close;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.CopyFilesInPackage;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.CopyNupkgFile;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.GetCredentials;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.GetFilesInPackage;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.GetOperationClaims;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.GetPackageHash;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.GetPackageVersions;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.GetServiceIndex;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.Handshake;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.Initialize;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.Log;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.MonitorNuGetProcessExit;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.PrefetchPackage;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.SetCredentials;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.SetLogLevel;
            _ = global::NuGet.Protocol.Plugins.MessageMethod.GetAuthenticationCredentials;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0244_NuGet_Protocol_Plugins_MessageResponseCode()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MessageResponseCode);
            _ = global::NuGet.Protocol.Plugins.MessageResponseCode.Success;
            _ = global::NuGet.Protocol.Plugins.MessageResponseCode.Error;
            _ = global::NuGet.Protocol.Plugins.MessageResponseCode.NotFound;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0245_NuGet_Protocol_Plugins_MessageType()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MessageType);
            _ = global::NuGet.Protocol.Plugins.MessageType.Cancel;
            _ = global::NuGet.Protocol.Plugins.MessageType.Fault;
            _ = global::NuGet.Protocol.Plugins.MessageType.Progress;
            _ = global::NuGet.Protocol.Plugins.MessageType.Request;
            _ = global::NuGet.Protocol.Plugins.MessageType.Response;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0246_NuGet_Protocol_Plugins_MessageUtilities()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MessageUtilities);
            _ = global::NuGet.Protocol.Plugins.MessageUtilities.Create(default(string)!, default(global::NuGet.Protocol.Plugins.MessageType), default(global::NuGet.Protocol.Plugins.MessageMethod));
            _ = global::NuGet.Protocol.Plugins.MessageUtilities.Create<object>(default(string)!, default(global::NuGet.Protocol.Plugins.MessageType), default(global::NuGet.Protocol.Plugins.MessageMethod), default(object)!);
            // Commented out - these APIs are now annotated with [RequiresUnreferencedCode]/[RequiresDynamicCode]
            // _ = global::NuGet.Protocol.Plugins.MessageUtilities.DeserializePayload<object>(default(global::NuGet.Protocol.Plugins.Message)!);
            // _ = global::NuGet.Protocol.Plugins.MessageUtilities.SerializePayload(default(global::NuGet.Protocol.Plugins.Message)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0247_NuGet_Protocol_Plugins_MonitorNuGetProcessExitRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequest);
            _ = new global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequest(default(int));
            _ = default(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequest)!.ProcessId;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0248_NuGet_Protocol_Plugins_MonitorNuGetProcessExitRequestHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequestHandler);
            _ = new global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequestHandler(default(global::NuGet.Protocol.Plugins.IPlugin)!);
            _ = default(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequestHandler)!.CancellationToken;
            default(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequestHandler)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitRequestHandler)!.HandleResponseAsync(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0249_NuGet_Protocol_Plugins_MonitorNuGetProcessExitResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitResponse);
            _ = new global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.MonitorNuGetProcessExitResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0250_NuGet_Protocol_Plugins_NoOpDisposePlugin()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.NoOpDisposePlugin);
            _ = new global::NuGet.Protocol.Plugins.NoOpDisposePlugin(default(global::NuGet.Protocol.Plugins.IPlugin)!);
            _ = default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.Connection;
            _ = default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.FilePath;
            _ = default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.Id;
            _ = default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.Name;
            default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.BeforeClose += default!;
            default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.BeforeClose -= default!;
            default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.Closed += default!;
            default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.Closed -= default!;
            default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.Close();
            default(global::NuGet.Protocol.Plugins.NoOpDisposePlugin)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0251_NuGet_Protocol_Plugins_OperationClaim()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.OperationClaim);
            _ = global::NuGet.Protocol.Plugins.OperationClaim.DownloadPackage;
            _ = global::NuGet.Protocol.Plugins.OperationClaim.Authentication;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0252_NuGet_Protocol_Plugins_OutboundRequestContext()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.OutboundRequestContext);
            _ = default(global::NuGet.Protocol.Plugins.OutboundRequestContext)!.CancellationToken;
            _ = default(global::NuGet.Protocol.Plugins.OutboundRequestContext)!.RequestId;
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext)!.Dispose();
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext)!.HandleCancelResponse();
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext)!.HandleFault(default(global::NuGet.Protocol.Plugins.Message)!);
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext)!.HandleProgress(default(global::NuGet.Protocol.Plugins.Message)!);
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext)!.HandleResponse(default(global::NuGet.Protocol.Plugins.Message)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0253_NuGet_Protocol_Plugins_OutboundRequestContext_TResult_()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.OutboundRequestContext<>);
            _ = new global::NuGet.Protocol.Plugins.OutboundRequestContext<object>(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Nullable<global::System.TimeSpan>), default(bool), default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.OutboundRequestContext<object>)!.CompletionTask;
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext<object>)!.HandleCancelResponse();
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext<object>)!.HandleFault(default(global::NuGet.Protocol.Plugins.Message)!);
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext<object>)!.HandleProgress(default(global::NuGet.Protocol.Plugins.Message)!);
            default(global::NuGet.Protocol.Plugins.OutboundRequestContext<object>)!.HandleResponse(default(global::NuGet.Protocol.Plugins.Message)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0254_NuGet_Protocol_Plugins_Plugin()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.Plugin);
            _ = new global::NuGet.Protocol.Plugins.Plugin(default(string)!, default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.IPluginProcess)!, default(bool), default(global::System.TimeSpan));
            _ = default(global::NuGet.Protocol.Plugins.Plugin)!.Connection;
            _ = default(global::NuGet.Protocol.Plugins.Plugin)!.FilePath;
            _ = default(global::NuGet.Protocol.Plugins.Plugin)!.Id;
            _ = default(global::NuGet.Protocol.Plugins.Plugin)!.Name;
            default(global::NuGet.Protocol.Plugins.Plugin)!.BeforeClose += default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.BeforeClose -= default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Closed += default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Closed -= default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Exited += default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Exited -= default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Faulted += default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Faulted -= default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Idle += default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Idle -= default!;
            default(global::NuGet.Protocol.Plugins.Plugin)!.Close();
            default(global::NuGet.Protocol.Plugins.Plugin)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0255_NuGet_Protocol_Plugins_PluginCacheEntry()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginCacheEntry);
            _ = new global::NuGet.Protocol.Plugins.PluginCacheEntry(default(string)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginCacheEntry)!.OperationClaims;
            default(global::NuGet.Protocol.Plugins.PluginCacheEntry)!.OperationClaims = default(global::System.Collections.Generic.IReadOnlyList<global::NuGet.Protocol.Plugins.OperationClaim>)!;
            default(global::NuGet.Protocol.Plugins.PluginCacheEntry)!.LoadFromFile();
            _ = default(global::NuGet.Protocol.Plugins.PluginCacheEntry)!.UpdateCacheFileAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0256_NuGet_Protocol_Plugins_PluginConstants()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginConstants);
            _ = global::NuGet.Protocol.Plugins.PluginConstants.CloseTimeout;
            _ = global::NuGet.Protocol.Plugins.PluginConstants.IdleTimeout;
            _ = global::NuGet.Protocol.Plugins.PluginConstants.PluginArguments;
            _ = global::NuGet.Protocol.Plugins.PluginConstants.ProgressInterval;
            _ = global::NuGet.Protocol.Plugins.PluginConstants.RequestTimeout;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0257_NuGet_Protocol_Plugins_PluginCreationResult()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginCreationResult);
            _ = new global::NuGet.Protocol.Plugins.PluginCreationResult(default(global::NuGet.Protocol.Plugins.IPlugin)!, default(global::NuGet.Protocol.Plugins.IPluginMulticlientUtilities)!, default(global::System.Collections.Generic.IReadOnlyList<global::NuGet.Protocol.Plugins.OperationClaim>)!);
            _ = new global::NuGet.Protocol.Plugins.PluginCreationResult(default(string)!);
            _ = new global::NuGet.Protocol.Plugins.PluginCreationResult(default(string)!, default(global::System.Exception)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginCreationResult)!.Claims;
            _ = default(global::NuGet.Protocol.Plugins.PluginCreationResult)!.Exception;
            _ = default(global::NuGet.Protocol.Plugins.PluginCreationResult)!.Message;
            _ = default(global::NuGet.Protocol.Plugins.PluginCreationResult)!.Plugin;
            _ = default(global::NuGet.Protocol.Plugins.PluginCreationResult)!.PluginMulticlientUtilities;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0258_NuGet_Protocol_Plugins_PluginDiscoverer()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginDiscoverer);
            _ = new global::NuGet.Protocol.Plugins.PluginDiscoverer();
            _ = default(global::NuGet.Protocol.Plugins.PluginDiscoverer)!.DiscoverAsync(default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.PluginDiscoverer)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0259_NuGet_Protocol_Plugins_PluginDiscoveryResult()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginDiscoveryResult);
            _ = new global::NuGet.Protocol.Plugins.PluginDiscoveryResult(default(global::NuGet.Protocol.Plugins.PluginFile)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginDiscoveryResult)!.Message;
            _ = default(global::NuGet.Protocol.Plugins.PluginDiscoveryResult)!.PluginFile;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0260_NuGet_Protocol_Plugins_PluginDiscoveryUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginDiscoveryUtility);
            _ = global::NuGet.Protocol.Plugins.PluginDiscoveryUtility.InternalPluginDiscoveryRoot;
            global::NuGet.Protocol.Plugins.PluginDiscoveryUtility.InternalPluginDiscoveryRoot = default(global::System.Lazy<string>)!;
            _ = global::NuGet.Protocol.Plugins.PluginDiscoveryUtility.GetConventionBasedPlugins(default(global::System.Collections.Generic.IEnumerable<string>)!);
            _ = global::NuGet.Protocol.Plugins.PluginDiscoveryUtility.GetNuGetHomePluginsPath();
            _ = global::NuGet.Protocol.Plugins.PluginDiscoveryUtility.GetNuGetPluginsDirectoryRelativeToNuGetAssembly(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0261_NuGet_Protocol_Plugins_PluginEventArgs()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginEventArgs);
            _ = new global::NuGet.Protocol.Plugins.PluginEventArgs(default(global::NuGet.Protocol.Plugins.IPlugin)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginEventArgs)!.Plugin;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0262_NuGet_Protocol_Plugins_PluginException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginException);
            _ = new global::NuGet.Protocol.Plugins.PluginException(default(string)!);
            _ = new global::NuGet.Protocol.Plugins.PluginException(default(string)!, default(global::System.Exception)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0263_NuGet_Protocol_Plugins_PluginFactory()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginFactory);
            _ = new global::NuGet.Protocol.Plugins.PluginFactory(default(global::System.TimeSpan));
            _ = global::NuGet.Protocol.Plugins.PluginFactory.CreateFromCurrentProcessAsync(default(global::NuGet.Protocol.Plugins.IRequestHandlers)!, default(global::NuGet.Protocol.Plugins.ConnectionOptions)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.PluginFactory)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.PluginFactory)!.GetOrCreateAsync(default(global::NuGet.Protocol.Plugins.PluginFile)!, default(global::System.Collections.Generic.IEnumerable<string>)!, default(global::NuGet.Protocol.Plugins.IRequestHandlers)!, default(global::NuGet.Protocol.Plugins.ConnectionOptions)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0264_NuGet_Protocol_Plugins_PluginFile()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginFile);
            _ = new global::NuGet.Protocol.Plugins.PluginFile(default(string)!, default(global::System.Lazy<global::NuGet.Protocol.Plugins.PluginFileState>)!, default(bool));
            _ = new global::NuGet.Protocol.Plugins.PluginFile(default(string)!, default(global::System.Lazy<global::NuGet.Protocol.Plugins.PluginFileState>)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginFile)!.Path;
            _ = default(global::NuGet.Protocol.Plugins.PluginFile)!.State;
            _ = default(global::NuGet.Protocol.Plugins.PluginFile)!.ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0265_NuGet_Protocol_Plugins_PluginFileState()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginFileState);
            _ = global::NuGet.Protocol.Plugins.PluginFileState.Valid;
            _ = global::NuGet.Protocol.Plugins.PluginFileState.NotFound;
            _ = global::NuGet.Protocol.Plugins.PluginFileState.InvalidFilePath;
            _ = global::NuGet.Protocol.Plugins.PluginFileState.InvalidEmbeddedSignature;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0266_NuGet_Protocol_Plugins_PluginManager()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginManager);
            _ = new global::NuGet.Protocol.Plugins.PluginManager(default(global::NuGet.Common.IEnvironmentVariableReader)!, default(global::System.Lazy<global::NuGet.Protocol.Plugins.IPluginDiscoverer>)!, default(global::System.Func<global::System.TimeSpan, global::NuGet.Protocol.Plugins.PluginFactory>)!, default(global::System.Lazy<string>)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginManager)!.EnvironmentVariableReader;
            _ = global::NuGet.Protocol.Plugins.PluginManager.Instance;
            _ = default(global::NuGet.Protocol.Plugins.PluginManager)!.CreatePluginsAsync(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.PluginManager)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.PluginManager)!.FindAvailablePluginsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginManager)!.TryGetSourceAgnosticPluginAsync(default(global::NuGet.Protocol.Plugins.PluginDiscoveryResult)!, default(global::NuGet.Protocol.Plugins.OperationClaim), default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0267_NuGet_Protocol_Plugins_PluginMulticlientUtilities()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginMulticlientUtilities);
            _ = new global::NuGet.Protocol.Plugins.PluginMulticlientUtilities();
            _ = default(global::NuGet.Protocol.Plugins.PluginMulticlientUtilities)!.DoOncePerPluginLifetimeAsync(default(string)!, default(global::System.Func<global::System.Threading.Tasks.Task>)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0268_NuGet_Protocol_Plugins_PluginPackageDownloader()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginPackageDownloader);
            _ = new global::NuGet.Protocol.Plugins.PluginPackageDownloader(default(global::NuGet.Protocol.Plugins.IPlugin)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Plugins.PluginPackageReader)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.ContentReader;
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.CoreReader;
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.SignedPackageReader;
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.Source;
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.CopyNupkgFileToAsync(default(string)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.GetPackageHashAsync(default(string)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.SetExceptionHandler(default(global::System.Func<global::System.Exception, global::System.Threading.Tasks.Task<bool>>)!);
            default(global::NuGet.Protocol.Plugins.PluginPackageDownloader)!.SetThrottle(default(global::System.Threading.SemaphoreSlim)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0269_NuGet_Protocol_Plugins_PluginPackageReader()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginPackageReader);
            _ = new global::NuGet.Protocol.Plugins.PluginPackageReader(default(global::NuGet.Protocol.Plugins.IPlugin)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.NuspecReader;
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.CanVerifySignedPackages(default(global::NuGet.Packaging.Signing.SignedPackageVerifierSettings)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.CopyFiles(default(string)!, default(global::System.Collections.Generic.IEnumerable<string>)!, default(global::NuGet.Packaging.Core.ExtractPackageFileDelegate)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.CopyFilesAsync(default(string)!, default(global::System.Collections.Generic.IEnumerable<string>)!, default(global::NuGet.Packaging.Core.ExtractPackageFileDelegate)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.CopyNupkgAsync(default(string)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetArchiveHashAsync(default(global::NuGet.Common.HashAlgorithmName), default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetBuildItems();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetBuildItemsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetContentHash(default(global::System.Threading.CancellationToken), default(global::System.Func<string>)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetContentItems();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetContentItemsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetDevelopmentDependency();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetDevelopmentDependencyAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetFiles();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetFiles(default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetFilesAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetFilesAsync(default(string)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetFrameworkItems();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetFrameworkItemsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetIdentity();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetIdentityAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetItems(default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetItemsAsync(default(string)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetLibItems();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetLibItemsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetMinClientVersion();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetMinClientVersionAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetNuspec();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetNuspecAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetNuspecFile();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetNuspecFileAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetNuspecReaderAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetPackageDependencies();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetPackageDependenciesAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetPackageTypes();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetPackageTypesAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetPrimarySignatureAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetReferenceItems();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetReferenceItemsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetStream(default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetStreamAsync(default(string)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetSupportedFrameworks();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetSupportedFrameworksAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetToolItems();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.GetToolItemsAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.IsServiceable();
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.IsServiceableAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.IsSignedAsync(default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.PluginPackageReader)!.ValidateIntegrityAsync(default(global::NuGet.Packaging.Signing.SignatureContent)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0270_NuGet_Protocol_Plugins_PluginProcess()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PluginProcess);
            _ = new global::NuGet.Protocol.Plugins.PluginProcess();
            _ = new global::NuGet.Protocol.Plugins.PluginProcess(default(global::System.Diagnostics.ProcessStartInfo)!);
            _ = default(global::NuGet.Protocol.Plugins.PluginProcess)!.ExitCode;
            _ = default(global::NuGet.Protocol.Plugins.PluginProcess)!.Id;
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.Exited += default!;
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.Exited -= default!;
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.LineRead += default!;
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.LineRead -= default!;
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.BeginReadLine();
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.CancelRead();
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.Dispose();
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.Kill();
            default(global::NuGet.Protocol.Plugins.PluginProcess)!.Start();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0271_NuGet_Protocol_Plugins_PrefetchPackageRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PrefetchPackageRequest);
            _ = new global::NuGet.Protocol.Plugins.PrefetchPackageRequest(default(string)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.PrefetchPackageRequest)!.PackageId;
            _ = default(global::NuGet.Protocol.Plugins.PrefetchPackageRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.PrefetchPackageRequest)!.PackageVersion;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0272_NuGet_Protocol_Plugins_PrefetchPackageResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.PrefetchPackageResponse);
            _ = new global::NuGet.Protocol.Plugins.PrefetchPackageResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.PrefetchPackageResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0273_NuGet_Protocol_Plugins_Progress()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.Progress);
            _ = new global::NuGet.Protocol.Plugins.Progress(default(global::System.Nullable<double>));
            _ = default(global::NuGet.Protocol.Plugins.Progress)!.Percentage;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0274_NuGet_Protocol_Plugins_ProtocolConstants()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.ProtocolConstants);
            _ = global::NuGet.Protocol.Plugins.ProtocolConstants.CurrentVersion;
            _ = global::NuGet.Protocol.Plugins.ProtocolConstants.Version100;
            _ = global::NuGet.Protocol.Plugins.ProtocolConstants.HandshakeTimeout;
            _ = global::NuGet.Protocol.Plugins.ProtocolConstants.MaxTimeout;
            _ = global::NuGet.Protocol.Plugins.ProtocolConstants.MinTimeout;
            _ = global::NuGet.Protocol.Plugins.ProtocolConstants.RequestTimeout;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0275_NuGet_Protocol_Plugins_ProtocolErrorEventArgs()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.ProtocolErrorEventArgs);
            _ = new global::NuGet.Protocol.Plugins.ProtocolErrorEventArgs(default(global::System.Exception)!);
            _ = new global::NuGet.Protocol.Plugins.ProtocolErrorEventArgs(default(global::System.Exception)!, default(global::NuGet.Protocol.Plugins.Message)!);
            _ = default(global::NuGet.Protocol.Plugins.ProtocolErrorEventArgs)!.Exception;
            _ = default(global::NuGet.Protocol.Plugins.ProtocolErrorEventArgs)!.Message;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0276_NuGet_Protocol_Plugins_ProtocolException()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.ProtocolException);
            _ = new global::NuGet.Protocol.Plugins.ProtocolException(default(string)!);
            _ = new global::NuGet.Protocol.Plugins.ProtocolException(default(string)!, default(global::System.Exception)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0277_NuGet_Protocol_Plugins_Receiver()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.Receiver);
            default(global::NuGet.Protocol.Plugins.Receiver)!.Faulted += default!;
            default(global::NuGet.Protocol.Plugins.Receiver)!.Faulted -= default!;
            default(global::NuGet.Protocol.Plugins.Receiver)!.MessageReceived += default!;
            default(global::NuGet.Protocol.Plugins.Receiver)!.MessageReceived -= default!;
            default(global::NuGet.Protocol.Plugins.Receiver)!.Close();
            default(global::NuGet.Protocol.Plugins.Receiver)!.Connect();
            default(global::NuGet.Protocol.Plugins.Receiver)!.Dispose();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0278_NuGet_Protocol_Plugins_RequestHandlers()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.RequestHandlers);
            _ = new global::NuGet.Protocol.Plugins.RequestHandlers();
            default(global::NuGet.Protocol.Plugins.RequestHandlers)!.AddOrUpdate(default(global::NuGet.Protocol.Plugins.MessageMethod), default(global::System.Func<global::NuGet.Protocol.Plugins.IRequestHandler>)!, default(global::System.Func<global::NuGet.Protocol.Plugins.IRequestHandler, global::NuGet.Protocol.Plugins.IRequestHandler>)!);
            _ = default(global::NuGet.Protocol.Plugins.RequestHandlers)!.TryAdd(default(global::NuGet.Protocol.Plugins.MessageMethod), default(global::NuGet.Protocol.Plugins.IRequestHandler)!);
            global::NuGet.Protocol.Plugins.IRequestHandler argument1;
            _ = default(global::NuGet.Protocol.Plugins.RequestHandlers)!.TryGet(default(global::NuGet.Protocol.Plugins.MessageMethod), out argument1);
            _ = default(global::NuGet.Protocol.Plugins.RequestHandlers)!.TryRemove(default(global::NuGet.Protocol.Plugins.MessageMethod));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0279_NuGet_Protocol_Plugins_RequestIdGenerator()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.RequestIdGenerator);
            _ = new global::NuGet.Protocol.Plugins.RequestIdGenerator();
            _ = default(global::NuGet.Protocol.Plugins.RequestIdGenerator)!.GenerateUniqueId();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0280_NuGet_Protocol_Plugins_Sender()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.Sender);
            _ = new global::NuGet.Protocol.Plugins.Sender(default(global::System.IO.TextWriter)!);
            default(global::NuGet.Protocol.Plugins.Sender)!.Close();
            default(global::NuGet.Protocol.Plugins.Sender)!.Connect();
            default(global::NuGet.Protocol.Plugins.Sender)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.Sender)!.SendAsync(default(global::NuGet.Protocol.Plugins.Message)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0281_NuGet_Protocol_Plugins_SetCredentialsRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.SetCredentialsRequest);
            _ = new global::NuGet.Protocol.Plugins.SetCredentialsRequest(default(string)!, default(string)!, default(string)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.Plugins.SetCredentialsRequest)!.PackageSourceRepository;
            _ = default(global::NuGet.Protocol.Plugins.SetCredentialsRequest)!.Password;
            _ = default(global::NuGet.Protocol.Plugins.SetCredentialsRequest)!.ProxyPassword;
            _ = default(global::NuGet.Protocol.Plugins.SetCredentialsRequest)!.ProxyUsername;
            _ = default(global::NuGet.Protocol.Plugins.SetCredentialsRequest)!.Username;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0282_NuGet_Protocol_Plugins_SetCredentialsResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.SetCredentialsResponse);
            _ = new global::NuGet.Protocol.Plugins.SetCredentialsResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.SetCredentialsResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0283_NuGet_Protocol_Plugins_SetLogLevelRequest()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.SetLogLevelRequest);
            _ = new global::NuGet.Protocol.Plugins.SetLogLevelRequest(default(global::NuGet.Common.LogLevel));
            _ = default(global::NuGet.Protocol.Plugins.SetLogLevelRequest)!.LogLevel;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0284_NuGet_Protocol_Plugins_SetLogLevelResponse()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.SetLogLevelResponse);
            _ = new global::NuGet.Protocol.Plugins.SetLogLevelResponse(default(global::NuGet.Protocol.Plugins.MessageResponseCode));
            _ = default(global::NuGet.Protocol.Plugins.SetLogLevelResponse)!.ResponseCode;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0285_NuGet_Protocol_Plugins_StandardInputReceiver()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.StandardInputReceiver);
            _ = new global::NuGet.Protocol.Plugins.StandardInputReceiver(default(global::System.IO.TextReader)!);
            default(global::NuGet.Protocol.Plugins.StandardInputReceiver)!.Connect();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0286_NuGet_Protocol_Plugins_StandardOutputReceiver()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.StandardOutputReceiver);
            _ = new global::NuGet.Protocol.Plugins.StandardOutputReceiver(default(global::NuGet.Protocol.Plugins.IPluginProcess)!);
            default(global::NuGet.Protocol.Plugins.StandardOutputReceiver)!.Close();
            default(global::NuGet.Protocol.Plugins.StandardOutputReceiver)!.Connect();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0287_NuGet_Protocol_Plugins_SymmetricHandshake()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.SymmetricHandshake);
            _ = new global::NuGet.Protocol.Plugins.SymmetricHandshake(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::System.TimeSpan), default(global::NuGet.Versioning.SemanticVersion)!, default(global::NuGet.Versioning.SemanticVersion)!);
            _ = default(global::NuGet.Protocol.Plugins.SymmetricHandshake)!.CancellationToken;
            default(global::NuGet.Protocol.Plugins.SymmetricHandshake)!.Dispose();
            _ = default(global::NuGet.Protocol.Plugins.SymmetricHandshake)!.HandleResponseAsync(default(global::NuGet.Protocol.Plugins.IConnection)!, default(global::NuGet.Protocol.Plugins.Message)!, default(global::NuGet.Protocol.Plugins.IResponseHandler)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Plugins.SymmetricHandshake)!.HandshakeAsync(default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0288_NuGet_Protocol_Plugins_TimeoutUtilities()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Plugins.TimeoutUtilities);
            _ = global::NuGet.Protocol.Plugins.TimeoutUtilities.GetTimeout(default(string)!, default(global::System.TimeSpan));
            _ = global::NuGet.Protocol.Plugins.TimeoutUtilities.IsValid(default(global::System.TimeSpan));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0289_NuGet_Protocol_ProtocolConstants()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ProtocolConstants);
            _ = global::NuGet.Protocol.ProtocolConstants.ApiKeyHeader;
            _ = global::NuGet.Protocol.ProtocolConstants.ServerWarningHeader;
            _ = global::NuGet.Protocol.ProtocolConstants.SessionId;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0290_NuGet_Protocol_Providers_OwnerDetailsUriResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Providers.OwnerDetailsUriResourceV3Provider);
            _ = new global::NuGet.Protocol.Providers.OwnerDetailsUriResourceV3Provider();
            _ = default(global::NuGet.Protocol.Providers.OwnerDetailsUriResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0291_NuGet_Protocol_Providers_VulnerabilityInfoResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Providers.VulnerabilityInfoResourceV3Provider);
            _ = new global::NuGet.Protocol.Providers.VulnerabilityInfoResourceV3Provider();
            _ = default(global::NuGet.Protocol.Providers.VulnerabilityInfoResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0292_NuGet_Protocol_ProxyAuthenticationHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ProxyAuthenticationHandler);
            _ = global::NuGet.Protocol.ProxyAuthenticationHandler.MaxAuthRetries;
            _ = new global::NuGet.Protocol.ProxyAuthenticationHandler(default(global::System.Net.Http.HttpClientHandler)!, default(global::NuGet.Configuration.ICredentialService)!, default(global::NuGet.Configuration.IProxyCredentialCache)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0293_NuGet_Protocol_RawSearchResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RawSearchResourceV3);
            _ = new global::NuGet.Protocol.RawSearchResourceV3(default(global::NuGet.Protocol.HttpSource)!, default(global::System.Collections.Generic.IEnumerable<global::System.Uri>)!);
            _ = default(global::NuGet.Protocol.RawSearchResourceV3)!.Search(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RawSearchResourceV3)!.SearchPage(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0294_NuGet_Protocol_RawSearchResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RawSearchResourceV3Provider);
            _ = new global::NuGet.Protocol.RawSearchResourceV3Provider();
            _ = default(global::NuGet.Protocol.RawSearchResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0295_NuGet_Protocol_RegistrationResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RegistrationResourceV3);
            _ = new global::NuGet.Protocol.RegistrationResourceV3(default(global::NuGet.Protocol.HttpSource)!, default(global::System.Uri)!);
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.BaseUri;
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.GetPackageEntries(default(string)!, default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.GetPackageMetadata(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.GetPackageMetadata(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.GetPackageMetadata(default(string)!, default(global::NuGet.Versioning.VersionRange)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.GetUri(default(string)!);
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.GetUri(default(global::NuGet.Packaging.Core.PackageIdentity)!);
            _ = default(global::NuGet.Protocol.RegistrationResourceV3)!.GetUri(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0296_NuGet_Protocol_RegistrationResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RegistrationResourceV3Provider);
            _ = new global::NuGet.Protocol.RegistrationResourceV3Provider();
            _ = default(global::NuGet.Protocol.RegistrationResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0297_NuGet_Protocol_RegistrationUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RegistrationUtility);
            _ = global::NuGet.Protocol.RegistrationUtility.CreateVersionRange(default(string)!);
            _ = global::NuGet.Protocol.RegistrationUtility.LoadRanges(default(global::NuGet.Protocol.HttpSource)!, default(global::System.Uri)!, default(string)!, default(global::NuGet.Versioning.VersionRange)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0298_NuGet_Protocol_RemotePackageArchiveDownloader()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RemotePackageArchiveDownloader);
            _ = new global::NuGet.Protocol.RemotePackageArchiveDownloader(default(string)!, default(global::NuGet.Protocol.Core.Types.FindPackageByIdResource)!, default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!);
            _ = default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.ContentReader;
            _ = default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.CoreReader;
            _ = default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.SignedPackageReader;
            _ = default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.Source;
            _ = default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.CopyNupkgFileToAsync(default(string)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.Dispose();
            _ = default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.GetPackageHashAsync(default(string)!, default(global::System.Threading.CancellationToken));
            default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.SetExceptionHandler(default(global::System.Func<global::System.Exception, global::System.Threading.Tasks.Task<bool>>)!);
            default(global::NuGet.Protocol.RemotePackageArchiveDownloader)!.SetThrottle(default(global::System.Threading.SemaphoreSlim)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0299_NuGet_Protocol_RemoteV2FindPackageByIdResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RemoteV2FindPackageByIdResource);
            _ = new global::NuGet.Protocol.RemoteV2FindPackageByIdResource(default(global::NuGet.Configuration.PackageSource)!, default(global::NuGet.Protocol.HttpSource)!);
            _ = default(global::NuGet.Protocol.RemoteV2FindPackageByIdResource)!.PackageSource;
            _ = default(global::NuGet.Protocol.RemoteV2FindPackageByIdResource)!.CopyNupkgToStreamAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV2FindPackageByIdResource)!.DoesPackageExistAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV2FindPackageByIdResource)!.GetAllVersionsAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV2FindPackageByIdResource)!.GetDependencyInfoAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV2FindPackageByIdResource)!.GetPackageDownloaderAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0300_NuGet_Protocol_RemoteV2FindPackageByIdResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RemoteV2FindPackageByIdResourceProvider);
            _ = new global::NuGet.Protocol.RemoteV2FindPackageByIdResourceProvider();
            _ = default(global::NuGet.Protocol.RemoteV2FindPackageByIdResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0301_NuGet_Protocol_RemoteV3FindPackageByIdResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RemoteV3FindPackageByIdResource);
            _ = new global::NuGet.Protocol.RemoteV3FindPackageByIdResource(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::NuGet.Protocol.HttpSource)!);
            _ = default(global::NuGet.Protocol.RemoteV3FindPackageByIdResource)!.SourceRepository;
            _ = default(global::NuGet.Protocol.RemoteV3FindPackageByIdResource)!.CopyNupkgToStreamAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::System.IO.Stream)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV3FindPackageByIdResource)!.DoesPackageExistAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV3FindPackageByIdResource)!.GetAllVersionsAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV3FindPackageByIdResource)!.GetDependencyInfoAsync(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.RemoteV3FindPackageByIdResource)!.GetPackageDownloaderAsync(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0302_NuGet_Protocol_RemoteV3FindPackageByIdResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RemoteV3FindPackageByIdResourceProvider);
            _ = new global::NuGet.Protocol.RemoteV3FindPackageByIdResourceProvider();
            _ = default(global::NuGet.Protocol.RemoteV3FindPackageByIdResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0303_NuGet_Protocol_ReportAbuseResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ReportAbuseResourceV3);
            _ = new global::NuGet.Protocol.ReportAbuseResourceV3(default(string)!);
            _ = default(global::NuGet.Protocol.ReportAbuseResourceV3)!.GetReportAbuseUrl(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0304_NuGet_Protocol_ReportAbuseResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ReportAbuseResourceV3Provider);
            _ = new global::NuGet.Protocol.ReportAbuseResourceV3Provider();
            _ = default(global::NuGet.Protocol.ReportAbuseResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0305_NuGet_Protocol_RepositoryCertificateInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RepositoryCertificateInfo);
            _ = new global::NuGet.Protocol.RepositoryCertificateInfo();
            _ = default(global::NuGet.Protocol.RepositoryCertificateInfo)!.ContentUrl;
            _ = default(global::NuGet.Protocol.RepositoryCertificateInfo)!.Fingerprints;
            _ = default(global::NuGet.Protocol.RepositoryCertificateInfo)!.Issuer;
            _ = default(global::NuGet.Protocol.RepositoryCertificateInfo)!.NotAfter;
            _ = default(global::NuGet.Protocol.RepositoryCertificateInfo)!.NotBefore;
            _ = default(global::NuGet.Protocol.RepositoryCertificateInfo)!.Subject;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0306_NuGet_Protocol_RepositorySignatureResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RepositorySignatureResource);
            // Commented out - this constructor is now annotated with [RequiresUnreferencedCode]/[RequiresDynamicCode]
            // _ = new global::NuGet.Protocol.RepositorySignatureResource(default(global::Newtonsoft.Json.Linq.JObject)!, default(global::NuGet.Protocol.Core.Types.SourceRepository)!);
            _ = new global::NuGet.Protocol.RepositorySignatureResource(default(bool), default(global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.IRepositoryCertificateInfo>)!);
            _ = default(global::NuGet.Protocol.RepositorySignatureResource)!.AllRepositorySigned;
            _ = default(global::NuGet.Protocol.RepositorySignatureResource)!.RepositoryCertificateInfos;
            _ = default(global::NuGet.Protocol.RepositorySignatureResource)!.Source;
            default(global::NuGet.Protocol.RepositorySignatureResource)!.UpdateRepositorySignatureInfo();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0307_NuGet_Protocol_RepositorySignatureResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.RepositorySignatureResourceProvider);
            _ = new global::NuGet.Protocol.RepositorySignatureResourceProvider();
            _ = default(global::NuGet.Protocol.RepositorySignatureResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0308_NuGet_Protocol_Resources_OwnerDetailsUriTemplateResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Resources.OwnerDetailsUriTemplateResourceV3);
            _ = global::NuGet.Protocol.Resources.OwnerDetailsUriTemplateResourceV3.CreateOrNull(default(global::System.Uri)!);
            _ = default(global::NuGet.Protocol.Resources.OwnerDetailsUriTemplateResourceV3)!.GetUri(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0309_NuGet_Protocol_Resources_VulnerabilityInfoResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.Resources.VulnerabilityInfoResourceV3);
            _ = default(global::NuGet.Protocol.Resources.VulnerabilityInfoResourceV3)!.GetVulnerabilityDataAsync(default(global::NuGet.Protocol.Model.V3VulnerabilityIndexEntry)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Resources.VulnerabilityInfoResourceV3)!.GetVulnerabilityFilesAsync(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.Resources.VulnerabilityInfoResourceV3)!.GetVulnerabilityInfoAsync(default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0310_NuGet_Protocol_SafeBoolConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.SafeBoolConverter);
            _ = new global::NuGet.Protocol.SafeBoolConverter();
            _ = default(global::NuGet.Protocol.SafeBoolConverter)!.CanRead;
            _ = default(global::NuGet.Protocol.SafeBoolConverter)!.CanWrite;
            _ = default(global::NuGet.Protocol.SafeBoolConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.SafeBoolConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.SafeBoolConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0311_NuGet_Protocol_SafeUriConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.SafeUriConverter);
            _ = new global::NuGet.Protocol.SafeUriConverter();
            _ = default(global::NuGet.Protocol.SafeUriConverter)!.CanRead;
            _ = default(global::NuGet.Protocol.SafeUriConverter)!.CanWrite;
            _ = default(global::NuGet.Protocol.SafeUriConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.SafeUriConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.SafeUriConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0312_NuGet_Protocol_SemanticVersionConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.SemanticVersionConverter);
            _ = new global::NuGet.Protocol.SemanticVersionConverter();
            _ = default(global::NuGet.Protocol.SemanticVersionConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.SemanticVersionConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.SemanticVersionConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0313_NuGet_Protocol_SemaphoreSlimThrottle()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.SemaphoreSlimThrottle);
            _ = new global::NuGet.Protocol.SemaphoreSlimThrottle(default(global::System.Threading.SemaphoreSlim)!);
            _ = default(global::NuGet.Protocol.SemaphoreSlimThrottle)!.CurrentCount;
            _ = global::NuGet.Protocol.SemaphoreSlimThrottle.CreateBinarySemaphore();
            _ = global::NuGet.Protocol.SemaphoreSlimThrottle.CreateSemaphoreThrottle(default(int));
            default(global::NuGet.Protocol.SemaphoreSlimThrottle)!.Release();
            _ = default(global::NuGet.Protocol.SemaphoreSlimThrottle)!.WaitAsync();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0314_NuGet_Protocol_ServerWarningLogHandler()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ServerWarningLogHandler);
            _ = new global::NuGet.Protocol.ServerWarningLogHandler(default(global::System.Net.Http.HttpClientHandler)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0315_NuGet_Protocol_ServiceIndexEntry()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ServiceIndexEntry);
            _ = new global::NuGet.Protocol.ServiceIndexEntry(default(global::System.Uri)!, default(string)!, default(global::NuGet.Versioning.SemanticVersion)!);
            _ = default(global::NuGet.Protocol.ServiceIndexEntry)!.ClientVersion;
            _ = default(global::NuGet.Protocol.ServiceIndexEntry)!.Type;
            _ = default(global::NuGet.Protocol.ServiceIndexEntry)!.Uri;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0316_NuGet_Protocol_ServiceIndexResourceV3()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ServiceIndexResourceV3);
            // _ = new global::NuGet.Protocol.ServiceIndexResourceV3(default(global::Newtonsoft.Json.Linq.JObject)!, default(global::System.DateTime)); // RUC-annotated: uses Newtonsoft.Json reflection-based deserialization
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.Entries;
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.Json;
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.RequestTime;
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.GetServiceEntries(default(string[])!);
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.GetServiceEntries(default(global::NuGet.Versioning.NuGetVersion)!, default(string[])!);
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.GetServiceEntryUri(default(string[])!);
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.GetServiceEntryUris(default(string[])!);
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3)!.GetServiceEntryUris(default(global::NuGet.Versioning.NuGetVersion)!, default(string[])!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0317_NuGet_Protocol_ServiceIndexResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ServiceIndexResourceV3Provider);
            _ = new global::NuGet.Protocol.ServiceIndexResourceV3Provider();
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3Provider)!.MaxCacheDuration;
            _ = default(global::NuGet.Protocol.ServiceIndexResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0319_NuGet_Protocol_ServiceTypes()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.ServiceTypes);
            _ = global::NuGet.Protocol.ServiceTypes.Version200;
            _ = global::NuGet.Protocol.ServiceTypes.Version300beta;
            _ = global::NuGet.Protocol.ServiceTypes.Version300rc;
            _ = global::NuGet.Protocol.ServiceTypes.Version300;
            _ = global::NuGet.Protocol.ServiceTypes.Version340;
            _ = global::NuGet.Protocol.ServiceTypes.Version360;
            _ = global::NuGet.Protocol.ServiceTypes.Versioned;
            _ = global::NuGet.Protocol.ServiceTypes.Version470;
            _ = global::NuGet.Protocol.ServiceTypes.Version490;
            _ = global::NuGet.Protocol.ServiceTypes.Version500;
            _ = global::NuGet.Protocol.ServiceTypes.Version510;
            _ = global::NuGet.Protocol.ServiceTypes.SearchQueryService;
            _ = global::NuGet.Protocol.ServiceTypes.RegistrationsBaseUrl;
            _ = global::NuGet.Protocol.ServiceTypes.SearchAutocompleteService;
            _ = global::NuGet.Protocol.ServiceTypes.ReportAbuse;
            _ = global::NuGet.Protocol.ServiceTypes.PackageDetailsUriTemplate;
            _ = global::NuGet.Protocol.ServiceTypes.LegacyGallery;
            _ = global::NuGet.Protocol.ServiceTypes.PackagePublish;
            _ = global::NuGet.Protocol.ServiceTypes.PackageBaseAddress;
            _ = global::NuGet.Protocol.ServiceTypes.RepositorySignatures;
            _ = global::NuGet.Protocol.ServiceTypes.SymbolPackagePublish;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0320_NuGet_Protocol_StreamExtensions()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.StreamExtensions);
            _ = global::NuGet.Protocol.StreamExtensions.BufferSize;
            _ = global::NuGet.Protocol.StreamExtensions.CopyToAsync(default(global::System.IO.Stream)!, default(global::System.IO.Stream)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0321_NuGet_Protocol_SymbolPackageUpdateResourceV3Provider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.SymbolPackageUpdateResourceV3Provider);
            _ = new global::NuGet.Protocol.SymbolPackageUpdateResourceV3Provider();
            _ = default(global::NuGet.Protocol.SymbolPackageUpdateResourceV3Provider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0322_NuGet_Protocol_TimeoutUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.TimeoutUtility);
            _ = global::NuGet.Protocol.TimeoutUtility.StartWithTimeout<object>(default(global::System.Func<global::System.Threading.CancellationToken, global::System.Threading.Tasks.Task<object>>)!, default(global::System.TimeSpan), default(string)!, default(global::System.Threading.CancellationToken));
            _ = global::NuGet.Protocol.TimeoutUtility.StartWithTimeout(default(global::System.Func<global::System.Threading.CancellationToken, global::System.Threading.Tasks.Task>)!, default(global::System.TimeSpan), default(string)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0323_NuGet_Protocol_TokenStore()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.TokenStore);
            _ = new global::NuGet.Protocol.TokenStore();
            _ = global::NuGet.Protocol.TokenStore.Instance;
            _ = default(global::NuGet.Protocol.TokenStore)!.Version;
            default(global::NuGet.Protocol.TokenStore)!.AddToken(default(global::System.Uri)!, default(string)!);
            _ = default(global::NuGet.Protocol.TokenStore)!.GetToken(default(global::System.Uri)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0324_NuGet_Protocol_V2FeedListResource()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V2FeedListResource);
            _ = new global::NuGet.Protocol.V2FeedListResource(default(global::NuGet.Protocol.IV2FeedParser)!, default(global::NuGet.Protocol.Core.Types.ILegacyFeedCapabilityResource)!, default(string)!);
            _ = default(global::NuGet.Protocol.V2FeedListResource)!.Source;
            _ = default(global::NuGet.Protocol.V2FeedListResource)!.ListAsync(default(string)!, default(bool), default(bool), default(bool), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0325_NuGet_Protocol_V2FeedListResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V2FeedListResourceProvider);
            _ = new global::NuGet.Protocol.V2FeedListResourceProvider();
            _ = default(global::NuGet.Protocol.V2FeedListResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0326_NuGet_Protocol_V2FeedPackageInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V2FeedPackageInfo);
            _ = new global::NuGet.Protocol.V2FeedPackageInfo(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(string)!, default(string)!, default(string)!, default(global::System.Collections.Generic.IEnumerable<string>)!, default(global::System.Collections.Generic.IEnumerable<string>)!, default(string)!, default(string)!, default(string)!, default(string)!, default(string)!, default(string)!, default(global::System.Nullable<global::System.DateTimeOffset>), default(global::System.Nullable<global::System.DateTimeOffset>), default(global::System.Nullable<global::System.DateTimeOffset>), default(string)!, default(bool), default(string)!, default(string)!, default(string)!, default(string)!, default(global::NuGet.Versioning.NuGetVersion)!);
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Authors;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Created;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Dependencies;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.DependencySets;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Description;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.DownloadCount;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.DownloadCountAsInt;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.DownloadUrl;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.GalleryDetailsUrl;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.IconUrl;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.IsListed;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.LastEdited;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.LicenseUrl;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.MinClientVersion;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Owners;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.PackageHash;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.PackageHashAlgorithm;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.ProjectUrl;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Published;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.ReportAbuseUrl;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.RequireLicenseAcceptance;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Summary;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Tags;
            _ = default(global::NuGet.Protocol.V2FeedPackageInfo)!.Title;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0327_NuGet_Protocol_V2FeedPage()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V2FeedPage);
            _ = new global::NuGet.Protocol.V2FeedPage(default(global::System.Collections.Generic.List<global::NuGet.Protocol.V2FeedPackageInfo>)!, default(string)!);
            _ = default(global::NuGet.Protocol.V2FeedPage)!.Items;
            _ = default(global::NuGet.Protocol.V2FeedPage)!.NextUri;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0328_NuGet_Protocol_V2FeedParser()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V2FeedParser);
            _ = new global::NuGet.Protocol.V2FeedParser(default(global::NuGet.Protocol.HttpSource)!, default(string)!);
            _ = new global::NuGet.Protocol.V2FeedParser(default(global::NuGet.Protocol.HttpSource)!, default(string)!, default(string)!);
            _ = default(global::NuGet.Protocol.V2FeedParser)!.Source;
            _ = default(global::NuGet.Protocol.V2FeedParser)!.DownloadFromIdentity(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.DownloadFromUrl(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::System.Uri)!, default(global::NuGet.Protocol.Core.Types.PackageDownloadContext)!, default(string)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.FindPackagesByIdAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.FindPackagesByIdAsync(default(string)!, default(bool), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.GetPackage(default(global::NuGet.Packaging.Core.PackageIdentity)!, default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.GetPackagesPageAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.GetSearchPageAsync(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.QueryV2FeedAsync(default(string)!, default(string)!, default(int), default(bool), default(global::NuGet.Protocol.Core.Types.SourceCacheContext)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
            _ = default(global::NuGet.Protocol.V2FeedParser)!.Search(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int), default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0329_NuGet_Protocol_V2FeedQueryBuilder()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V2FeedQueryBuilder);
            _ = new global::NuGet.Protocol.V2FeedQueryBuilder();
            _ = default(global::NuGet.Protocol.V2FeedQueryBuilder)!.BuildFindPackagesByIdUri(default(string)!);
            _ = default(global::NuGet.Protocol.V2FeedQueryBuilder)!.BuildGetPackageUri(default(global::NuGet.Packaging.Core.PackageIdentity)!);
            _ = default(global::NuGet.Protocol.V2FeedQueryBuilder)!.BuildGetPackagesUri(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(global::System.Nullable<int>), default(global::System.Nullable<int>));
            _ = default(global::NuGet.Protocol.V2FeedQueryBuilder)!.BuildSearchUri(default(string)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(int), default(int));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0330_NuGet_Protocol_V2FeedUtilities()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V2FeedUtilities);
            _ = global::NuGet.Protocol.V2FeedUtilities.CreatePackageSearchResult(default(global::NuGet.Protocol.V2FeedPackageInfo)!, default(global::NuGet.Protocol.MetadataReferenceCache)!, default(global::NuGet.Protocol.Core.Types.SearchFilter)!, default(global::NuGet.Protocol.V2FeedParser)!, default(global::NuGet.Common.ILogger)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0331_NuGet_Protocol_V3FeedListResourceProvider()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.V3FeedListResourceProvider);
            _ = new global::NuGet.Protocol.V3FeedListResourceProvider();
            _ = default(global::NuGet.Protocol.V3FeedListResourceProvider)!.TryCreate(default(global::NuGet.Protocol.Core.Types.SourceRepository)!, default(global::System.Threading.CancellationToken));
        }
        catch
        {
        }
    }

    private static void ExerciseType_0332_NuGet_Protocol_VersionInfoConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.VersionInfoConverter);
            _ = new global::NuGet.Protocol.VersionInfoConverter();
            _ = default(global::NuGet.Protocol.VersionInfoConverter)!.CanWrite;
            _ = default(global::NuGet.Protocol.VersionInfoConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.VersionInfoConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.VersionInfoConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0333_NuGet_Protocol_VersionRangeConverter()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.VersionRangeConverter);
            _ = new global::NuGet.Protocol.VersionRangeConverter();
            _ = default(global::NuGet.Protocol.VersionRangeConverter)!.CanConvert(default(global::System.Type)!);
            _ = default(global::NuGet.Protocol.VersionRangeConverter)!.ReadJson(default(global::Newtonsoft.Json.JsonReader)!, default(global::System.Type)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
            default(global::NuGet.Protocol.VersionRangeConverter)!.WriteJson(default(global::Newtonsoft.Json.JsonWriter)!, default(object)!, default(global::Newtonsoft.Json.JsonSerializer)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0334_NuGet_Protocol_VisualStudio_FactoryExtensionsVS()
    {
        try
        {
            _ = typeof(global::NuGet.Protocol.VisualStudio.FactoryExtensionsVS);
            _ = global::NuGet.Protocol.VisualStudio.FactoryExtensionsVS.GetVisualStudio(default(global::NuGet.Protocol.Core.Types.Repository.ProviderFactory)!);
            _ = global::NuGet.Protocol.VisualStudio.FactoryExtensionsVS.GetVisualStudio(default(global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory)!, default(string)!);
            _ = global::NuGet.Protocol.VisualStudio.FactoryExtensionsVS.GetVisualStudio(default(global::NuGet.Protocol.Core.Types.Repository.RepositoryFactory)!, default(global::NuGet.Configuration.PackageSource)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0335_NuGet_Repositories_LocalPackageInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Repositories.LocalPackageInfo);
            _ = new global::NuGet.Repositories.LocalPackageInfo(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!, default(string)!, default(string)!, default(string)!, default(string)!, default(global::System.Lazy<global::NuGet.Packaging.NuspecReader>)!, default(global::System.Lazy<global::System.Collections.Generic.IReadOnlyList<string>>)!, default(global::System.Lazy<string>)!, default(global::System.Lazy<global::NuGet.RuntimeModel.RuntimeGraph>)!);
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.ExpandedPath;
            default(global::NuGet.Repositories.LocalPackageInfo)!.ExpandedPath = default(string)!;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.Files;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.Id;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.ManifestPath;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.Nuspec;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.RuntimeGraph;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.Sha512;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.Sha512Path;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.Version;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.ZipPath;
            _ = default(global::NuGet.Repositories.LocalPackageInfo)!.ToString();
        }
        catch
        {
        }
    }

    private static void ExerciseType_0336_NuGet_Repositories_LocalPackageSourceInfo()
    {
        try
        {
            _ = typeof(global::NuGet.Repositories.LocalPackageSourceInfo);
            _ = new global::NuGet.Repositories.LocalPackageSourceInfo(default(global::NuGet.Repositories.NuGetv3LocalRepository)!, default(global::NuGet.Repositories.LocalPackageInfo)!);
            _ = default(global::NuGet.Repositories.LocalPackageSourceInfo)!.Package;
            _ = default(global::NuGet.Repositories.LocalPackageSourceInfo)!.Repository;
        }
        catch
        {
        }
    }

    private static void ExerciseType_0337_NuGet_Repositories_NuGetv3LocalRepository()
    {
        try
        {
            _ = typeof(global::NuGet.Repositories.NuGetv3LocalRepository);
            _ = new global::NuGet.Repositories.NuGetv3LocalRepository(default(string)!);
            _ = new global::NuGet.Repositories.NuGetv3LocalRepository(default(string)!, default(global::NuGet.Protocol.LocalPackageFileCache)!, default(bool));
            _ = new global::NuGet.Repositories.NuGetv3LocalRepository(default(string)!, default(global::NuGet.Protocol.LocalPackageFileCache)!, default(bool), default(bool));
            _ = default(global::NuGet.Repositories.NuGetv3LocalRepository)!.PathResolver;
            _ = default(global::NuGet.Repositories.NuGetv3LocalRepository)!.RepositoryRoot;
            default(global::NuGet.Repositories.NuGetv3LocalRepository)!.ClearCacheForIds(default(global::System.Collections.Generic.IEnumerable<string>)!);
            _ = default(global::NuGet.Repositories.NuGetv3LocalRepository)!.Exists(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!);
            _ = default(global::NuGet.Repositories.NuGetv3LocalRepository)!.FindPackage(default(string)!, default(global::NuGet.Versioning.NuGetVersion)!);
            _ = default(global::NuGet.Repositories.NuGetv3LocalRepository)!.FindPackagesById(default(string)!);
        }
        catch
        {
        }
    }

    private static void ExerciseType_0338_NuGet_Repositories_NuGetv3LocalRepositoryUtility()
    {
        try
        {
            _ = typeof(global::NuGet.Repositories.NuGetv3LocalRepositoryUtility);
            _ = global::NuGet.Repositories.NuGetv3LocalRepositoryUtility.GetPackage(default(global::System.Collections.Generic.IReadOnlyList<global::NuGet.Repositories.NuGetv3LocalRepository>)!, default(string)!, default(global::NuGet.Versioning.NuGetVersion)!);
        }
        catch
        {
        }
    }

}
