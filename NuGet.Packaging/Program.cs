#pragma warning disable

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using NuGet.Client;
using NuGet.Common;
using NuGet.Configuration;
using NuGet.Frameworks;
using NuGet.Packaging;
using NuGet.Packaging.Core;
using NuGet.Packaging.Licenses;
using NuGet.Packaging.Rules;
using NuGet.Packaging.Signing;
using NuGet.RuntimeModel;
using NuGet.Versioning;

AotExerciser.Run();

internal static class AotExerciser
{
    public static void Run()
    {
        Exercise_NuGet_Client_ManagedCodeConventions();
        Exercise_NuGet_Client_ManagedCodeConventions_ManagedCodeCriteria();
        Exercise_NuGet_Client_ManagedCodeConventions_ManagedCodePatterns();
        Exercise_NuGet_Client_ManagedCodeConventions_PropertyNames();
        Exercise_NuGet_ContentModel_Asset();
        Exercise_NuGet_ContentModel_ContentItem();
        Exercise_NuGet_ContentModel_ContentItemCollection();
        Exercise_NuGet_ContentModel_ContentItemGroup();
        Exercise_NuGet_ContentModel_ContentPropertyDefinition();
        Exercise_NuGet_ContentModel_Infrastructure_PatternExpression();
        Exercise_NuGet_ContentModel_PatternDefinition();
        Exercise_NuGet_ContentModel_PatternSet();
        Exercise_NuGet_ContentModel_PatternTable();
        Exercise_NuGet_ContentModel_PatternTableEntry();
        Exercise_NuGet_ContentModel_SelectionCriteria();
        Exercise_NuGet_ContentModel_SelectionCriteriaBuilder();
        Exercise_NuGet_ContentModel_SelectionCriteriaEntry();
        Exercise_NuGet_ContentModel_SelectionCriteriaEntryBuilder();
        Exercise_NuGet_Packaging_CollectionExtensions();
        Exercise_NuGet_Packaging_Core_ContentFilesEntry();
        Exercise_NuGet_Packaging_Core_ExtractPackageFileDelegate();
        Exercise_NuGet_Packaging_Core_Fingerprints();
        Exercise_NuGet_Packaging_Core_IAsyncPackageCoreReader();
        Exercise_NuGet_Packaging_Core_INuspecCoreReader();
        Exercise_NuGet_Packaging_Core_IPackageCoreReader();
        Exercise_NuGet_Packaging_Core_IPackageIdentityComparer();
        Exercise_NuGet_Packaging_Core_IRepositoryCertificateInfo();
        Exercise_NuGet_Packaging_Core_NuspecCoreReader();
        Exercise_NuGet_Packaging_Core_NuspecCoreReaderBase();
        Exercise_NuGet_Packaging_Core_NuspecUtility();
        Exercise_NuGet_Packaging_Core_PackageDependency();
        Exercise_NuGet_Packaging_Core_PackageDependencyComparer();
        Exercise_NuGet_Packaging_Core_PackageDependencyInfo();
        Exercise_NuGet_Packaging_Core_PackageDependencyInfoComparer();
        Exercise_NuGet_Packaging_Core_PackageIdentity();
        Exercise_NuGet_Packaging_Core_PackageIdentityComparer();
        Exercise_NuGet_Packaging_Core_PackageType();
        Exercise_NuGet_Packaging_Core_PackagingCoreConstants();
        Exercise_NuGet_Packaging_Core_PackagingException();
        Exercise_NuGet_Packaging_Core_RepositoryMetadata();
        Exercise_NuGet_Packaging_ExtractionSource();
        Exercise_NuGet_Packaging_FallbackPackagePathInfo();
        Exercise_NuGet_Packaging_FallbackPackagePathResolver();
        Exercise_NuGet_Packaging_FrameworkAssemblyReference();
        Exercise_NuGet_Packaging_FrameworkNameUtility();
        Exercise_NuGet_Packaging_FrameworkReference();
        Exercise_NuGet_Packaging_FrameworkReferenceGroup();
        Exercise_NuGet_Packaging_FrameworksExtensions();
        Exercise_NuGet_Packaging_FrameworkSpecificGroup();
        Exercise_NuGet_Packaging_IAsyncPackageContentReader();
        Exercise_NuGet_Packaging_IHashFunction();
        Exercise_NuGet_Packaging_INuspecReader();
        Exercise_NuGet_Packaging_InvalidPackageIdException();
        Exercise_NuGet_Packaging_IPackageContentReader();
        Exercise_NuGet_Packaging_IPackageDownloader();
        Exercise_NuGet_Packaging_IPackageFile();
        Exercise_NuGet_Packaging_IPackageMetadata();
        Exercise_NuGet_Packaging_IPackageResolver();
        Exercise_NuGet_Packaging_LicenseMetadata();
        Exercise_NuGet_Packaging_Licenses_ExceptionData();
        Exercise_NuGet_Packaging_Licenses_LicenseData();
        Exercise_NuGet_Packaging_Licenses_LicenseExpressionType();
        Exercise_NuGet_Packaging_Licenses_LicenseOperator();
        Exercise_NuGet_Packaging_Licenses_LicenseOperatorType();
        Exercise_NuGet_Packaging_Licenses_LogicalOperator();
        Exercise_NuGet_Packaging_Licenses_LogicalOperatorType();
        Exercise_NuGet_Packaging_Licenses_NuGetLicense();
        Exercise_NuGet_Packaging_Licenses_NuGetLicenseData();
        Exercise_NuGet_Packaging_Licenses_NuGetLicenseException();
        Exercise_NuGet_Packaging_Licenses_NuGetLicenseExpression();
        Exercise_NuGet_Packaging_Licenses_NuGetLicenseExpressionExtensions();
        Exercise_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException();
        Exercise_NuGet_Packaging_Licenses_WithOperator();
        Exercise_NuGet_Packaging_LicenseType();
        Exercise_NuGet_Packaging_Manifest();
        Exercise_NuGet_Packaging_ManifestContentFiles();
        Exercise_NuGet_Packaging_ManifestFile();
        Exercise_NuGet_Packaging_ManifestMetadata();
        Exercise_NuGet_Packaging_ManifestSchemaUtility();
        Exercise_NuGet_Packaging_ManifestVersionUtility();
        Exercise_NuGet_Packaging_MinClientVersionException();
        Exercise_NuGet_Packaging_MinClientVersionUtility();
        Exercise_NuGet_Packaging_NupkgMetadataFile();
        Exercise_NuGet_Packaging_NupkgMetadataFileFormat();
        Exercise_NuGet_Packaging_NuspecReader();
        Exercise_NuGet_Packaging_PackageArchiveReader();
        Exercise_NuGet_Packaging_PackageBuilder();
        Exercise_NuGet_Packaging_PackageDependencyGroup();
        Exercise_NuGet_Packaging_PackageExtraction_PackageExtractionBehavior();
        Exercise_NuGet_Packaging_PackageExtractionContext();
        Exercise_NuGet_Packaging_PackageExtractionResult();
        Exercise_NuGet_Packaging_PackageExtractionTelemetryEvent();
        Exercise_NuGet_Packaging_PackageExtractor();
        Exercise_NuGet_Packaging_PackageFileExtractor();
        Exercise_NuGet_Packaging_PackageFolderReader();
        Exercise_NuGet_Packaging_PackageHelper();
        Exercise_NuGet_Packaging_PackageIdValidator();
        Exercise_NuGet_Packaging_PackagePathHelper();
        Exercise_NuGet_Packaging_PackagePathResolver();
        Exercise_NuGet_Packaging_PackageReaderBase();
        Exercise_NuGet_Packaging_PackageReaderExtensions();
        Exercise_NuGet_Packaging_PackageReference();
        Exercise_NuGet_Packaging_PackageReferenceSet();
        Exercise_NuGet_Packaging_PackageSaveMode();
        Exercise_NuGet_Packaging_PackagesConfig();
        Exercise_NuGet_Packaging_PackagesConfigReader();
        Exercise_NuGet_Packaging_PackagesConfigReaderException();
        Exercise_NuGet_Packaging_PackagesConfigWriter();
        Exercise_NuGet_Packaging_PackagesConfigWriterException();
        Exercise_NuGet_Packaging_PackageSigningTelemetryEvent();
        Exercise_NuGet_Packaging_PackageSignType();
        Exercise_NuGet_Packaging_PackagingConstants();
        Exercise_NuGet_Packaging_PackagingConstants_Folders();
        Exercise_NuGet_Packaging_PhysicalPackageFile();
        Exercise_NuGet_Packaging_RepositorySignatureInfo();
        Exercise_NuGet_Packaging_RepositorySignatureInfoProvider();
        Exercise_NuGet_Packaging_Rules_AnalysisResources();
        Exercise_NuGet_Packaging_Rules_DefaultManifestValuesRule();
        Exercise_NuGet_Packaging_Rules_IconUrlDeprecationWarning();
        Exercise_NuGet_Packaging_Rules_IPackageRule();
        Exercise_NuGet_Packaging_Rules_LicenseUrlDeprecationWarning();
        Exercise_NuGet_Packaging_Rules_PathTooLongRule();
        Exercise_NuGet_Packaging_Rules_RuleSet();
        Exercise_NuGet_Packaging_Rules_UnspecifiedDependencyVersionRule();
        Exercise_NuGet_Packaging_Sha512HashFunction();
        Exercise_NuGet_Packaging_Signing_Accuracy();
        Exercise_NuGet_Packaging_Signing_AlgorithmIdentifier();
        Exercise_NuGet_Packaging_Signing_AllowListVerificationProvider();
        Exercise_NuGet_Packaging_Signing_AttributeUtility();
        Exercise_NuGet_Packaging_Signing_AuthorPrimarySignature();
        Exercise_NuGet_Packaging_Signing_AuthorSignPackageRequest();
        Exercise_NuGet_Packaging_Signing_CentralDirectoryHeaderMetadata();
        Exercise_NuGet_Packaging_Signing_CertificateChainUtility();
        Exercise_NuGet_Packaging_Signing_CertificateHashAllowListEntry();
        Exercise_NuGet_Packaging_Signing_CertificateType();
        Exercise_NuGet_Packaging_Signing_CertificateUtility();
        Exercise_NuGet_Packaging_Signing_ClientPolicyContext();
        Exercise_NuGet_Packaging_Signing_CommitmentTypeIndication();
        Exercise_NuGet_Packaging_Signing_CommitmentTypeQualifier();
        Exercise_NuGet_Packaging_Signing_Crc32();
        Exercise_NuGet_Packaging_Signing_DerEncoding_DerGeneralizedTime();
        Exercise_NuGet_Packaging_Signing_EssCertId();
        Exercise_NuGet_Packaging_Signing_EssCertIdV2();
        Exercise_NuGet_Packaging_Signing_Extension();
        Exercise_NuGet_Packaging_Signing_Extensions();
        Exercise_NuGet_Packaging_Signing_GeneralName();
        Exercise_NuGet_Packaging_Signing_IntegrityVerificationProvider();
        Exercise_NuGet_Packaging_Signing_InvalidSignaturePackageVerificationResult();
        Exercise_NuGet_Packaging_Signing_IPackageSignatureVerifier();
        Exercise_NuGet_Packaging_Signing_IRepositorySignature();
        Exercise_NuGet_Packaging_Signing_ISignature();
        Exercise_NuGet_Packaging_Signing_ISignatureProvider();
        Exercise_NuGet_Packaging_Signing_ISignatureVerificationProvider();
        Exercise_NuGet_Packaging_Signing_ISignedPackage();
        Exercise_NuGet_Packaging_Signing_ISignedPackageReader();
        Exercise_NuGet_Packaging_Signing_ISignedPackageWriter();
        Exercise_NuGet_Packaging_Signing_IssuerSerial();
        Exercise_NuGet_Packaging_Signing_ITimestampProvider();
        Exercise_NuGet_Packaging_Signing_ITrustedSignersProvider();
        Exercise_NuGet_Packaging_Signing_IX509CertificateChain();
        Exercise_NuGet_Packaging_Signing_KeyPairFileReader();
        Exercise_NuGet_Packaging_Signing_KeyPairFileUtility();
        Exercise_NuGet_Packaging_Signing_KeyPairFileWriter();
        Exercise_NuGet_Packaging_Signing_MessageImprint();
        Exercise_NuGet_Packaging_Signing_NuGetPackageOwners();
        Exercise_NuGet_Packaging_Signing_NuGetV3ServiceIndexUrl();
        Exercise_NuGet_Packaging_Signing_Oids();
        Exercise_NuGet_Packaging_Signing_PackageSignatureVerifier();
        Exercise_NuGet_Packaging_Signing_PackageVerificationResult();
        Exercise_NuGet_Packaging_Signing_PolicyInformation();
        Exercise_NuGet_Packaging_Signing_PolicyQualifierInfo();
        Exercise_NuGet_Packaging_Signing_PrimarySignature();
        Exercise_NuGet_Packaging_Signing_PrimarySignatureFactory();
        Exercise_NuGet_Packaging_Signing_ReadOnlyBufferedStream();
        Exercise_NuGet_Packaging_Signing_RepositoryCountersignature();
        Exercise_NuGet_Packaging_Signing_RepositoryPrimarySignature();
        Exercise_NuGet_Packaging_Signing_RepositorySignatureInfoUtility();
        Exercise_NuGet_Packaging_Signing_RepositorySignPackageRequest();
        Exercise_NuGet_Packaging_Signing_Rfc3161TimestampProvider();
        Exercise_NuGet_Packaging_Signing_Rfc3161TimestampTokenInfo();
        Exercise_NuGet_Packaging_Signing_Signature();
        Exercise_NuGet_Packaging_Signing_SignatureContent();
        Exercise_NuGet_Packaging_Signing_SignatureException();
        Exercise_NuGet_Packaging_Signing_SignatureLog();
        Exercise_NuGet_Packaging_Signing_SignaturePlacement();
        Exercise_NuGet_Packaging_Signing_SignatureTrustAndValidityVerificationProvider();
        Exercise_NuGet_Packaging_Signing_SignatureType();
        Exercise_NuGet_Packaging_Signing_SignatureUtility();
        Exercise_NuGet_Packaging_Signing_SignatureVerificationBehavior();
        Exercise_NuGet_Packaging_Signing_SignatureVerificationStatus();
        Exercise_NuGet_Packaging_Signing_SignatureVerificationStatusFlags();
        Exercise_NuGet_Packaging_Signing_SignatureVerificationSummary();
        Exercise_NuGet_Packaging_Signing_SignatureVerifySettings();
        Exercise_NuGet_Packaging_Signing_SignedPackageArchive();
        Exercise_NuGet_Packaging_Signing_SignedPackageArchiveIOUtility();
        Exercise_NuGet_Packaging_Signing_SignedPackageArchiveMetadata();
        Exercise_NuGet_Packaging_Signing_SignedPackageArchiveUtility();
        Exercise_NuGet_Packaging_Signing_SignedPackageVerificationResult();
        Exercise_NuGet_Packaging_Signing_SignedPackageVerifierSettings();
        Exercise_NuGet_Packaging_Signing_SigningCertificate();
        Exercise_NuGet_Packaging_Signing_SigningCertificateV2();
        Exercise_NuGet_Packaging_Signing_SigningOptions();
        Exercise_NuGet_Packaging_Signing_SigningSpecifications();
        Exercise_NuGet_Packaging_Signing_SigningSpecificationsV1();
        Exercise_NuGet_Packaging_Signing_SigningUtility();
        Exercise_NuGet_Packaging_Signing_SignPackageRequest();
        Exercise_NuGet_Packaging_Signing_Timestamp();
        Exercise_NuGet_Packaging_Signing_TimestampException();
        Exercise_NuGet_Packaging_Signing_TimestampRequest();
        Exercise_NuGet_Packaging_Signing_TrustedSignerAllowListEntry();
        Exercise_NuGet_Packaging_Signing_TrustedSignersProvider();
        Exercise_NuGet_Packaging_Signing_TstInfo();
        Exercise_NuGet_Packaging_Signing_UnknownPrimarySignature();
        Exercise_NuGet_Packaging_Signing_UnsignedPackageVerificationResult();
        Exercise_NuGet_Packaging_Signing_VerificationAllowListEntry();
        Exercise_NuGet_Packaging_Signing_VerificationTarget();
        Exercise_NuGet_Packaging_Signing_VerificationUtility();
        Exercise_NuGet_Packaging_Signing_VerifySignaturesResult();
        Exercise_NuGet_Packaging_Signing_X509CertificateChain();
        Exercise_NuGet_Packaging_Signing_X509ChainHolder();
        Exercise_NuGet_Packaging_Signing_X509SignatureProvider();
        Exercise_NuGet_Packaging_Signing_X509TrustStore();
        Exercise_NuGet_Packaging_StreamExtensions();
        Exercise_NuGet_Packaging_TopologicalSortUtility();
        Exercise_NuGet_Packaging_UnsafePackageEntryException();
        Exercise_NuGet_Packaging_VersionFolderPathResolver();
        Exercise_NuGet_Packaging_XElementExtensions();
        Exercise_NuGet_Packaging_XmlDocFileSaveMode();
        Exercise_NuGet_Packaging_ZipArchiveExtensions();
        Exercise_NuGet_Packaging_ZipFilePair();
        Exercise_NuGet_RuntimeModel_CompatibilityProfile();
        Exercise_NuGet_RuntimeModel_IObjectWriter();
        Exercise_NuGet_RuntimeModel_JsonObjectWriter();
        Exercise_NuGet_RuntimeModel_JsonRuntimeFormat();
        Exercise_NuGet_RuntimeModel_RuntimeDependencySet();
        Exercise_NuGet_RuntimeModel_RuntimeDescription();
        Exercise_NuGet_RuntimeModel_RuntimeGraph();
        Exercise_NuGet_RuntimeModel_RuntimePackageDependency();
    }

    private static T Get<T>()
    {
        return default!;
    }

    private static void Touch(object? value)
    {
        _ = value;
    }

    private static void CallProtectedViaReflection(object? instance, string methodName, params object?[]? arguments)
    {
        if (instance is null)
        {
            return;
        }
        var method = instance.GetType().GetMethod(methodName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        method?.Invoke(instance, arguments);
    }

    private sealed class Stub_NuGet_Packaging_Core_NuspecCoreReaderBase : global::NuGet.Packaging.Core.NuspecCoreReaderBase
    {
        public Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(global::System.IO.Stream stream)
            : base(stream)
        {
        }
    
        public Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(string path)
            : base(path)
        {
        }
    
        public Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(global::System.Xml.Linq.XDocument xml)
            : base(xml)
        {
        }
    
        public Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(global::System.IO.Stream stream, bool leaveStreamOpen)
            : base(stream, leaveStreamOpen)
        {
        }
    
        public global::System.Xml.Linq.XElement ExposeGet_0()
        {
            return MetadataNode;
        }
    
        public global::System.Collections.Generic.Dictionary<string, string> ExposeGet_1()
        {
            return MetadataValues;
        }
    
        public string ExposeFieldGet_0()
        {
            return DevelopmentDependency;
        }
    
        public string ExposeFieldGet_1()
        {
            return Id;
        }
    
        public string ExposeFieldGet_2()
        {
            return Metadata;
        }
    
        public string ExposeFieldGet_3()
        {
            return MinClientVersion;
        }
    
        public string ExposeFieldGet_4()
        {
            return Version;
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Licenses_LicenseOperator : global::NuGet.Packaging.Licenses.LicenseOperator
    {
        public Stub_NuGet_Packaging_Licenses_LicenseOperator(global::NuGet.Packaging.Licenses.LicenseOperatorType operatorType)
            : base(operatorType)
        {
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Licenses_NuGetLicenseExpression : global::NuGet.Packaging.Licenses.NuGetLicenseExpression
    {
        public Stub_NuGet_Packaging_Licenses_NuGetLicenseExpression()
            : base()
        {
        }
    
        public void ExposeSet_0(global::NuGet.Packaging.Licenses.LicenseExpressionType value)
        {
            Type = value;
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException : global::NuGet.Packaging.Licenses.NuGetLicenseExpressionParsingException
    {
        public Stub_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException(string message)
            : base(message)
        {
        }
    
        public Stub_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException(global::System.Runtime.Serialization.SerializationInfo info, global::System.Runtime.Serialization.StreamingContext context)
            : base(info, context)
        {
        }
    
        public Stub_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException(string message, global::System.Exception innerException)
            : base(message, innerException)
        {
        }
    
    }

    private sealed class Stub_NuGet_Packaging_PackageArchiveReader : global::NuGet.Packaging.PackageArchiveReader
    {
        public Stub_NuGet_Packaging_PackageArchiveReader(global::System.IO.Compression.ZipArchive zipArchive)
            : base(zipArchive)
        {
        }
    
        public Stub_NuGet_Packaging_PackageArchiveReader(global::System.IO.Stream stream)
            : base(stream)
        {
        }
    
        public Stub_NuGet_Packaging_PackageArchiveReader(global::System.IO.Stream stream, bool leaveStreamOpen)
            : base(stream, leaveStreamOpen)
        {
        }
    
        public Stub_NuGet_Packaging_PackageArchiveReader(global::System.IO.Compression.ZipArchive zipArchive, global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider, global::NuGet.Frameworks.IFrameworkCompatibilityProvider compatibilityProvider)
            : base(zipArchive, frameworkProvider, compatibilityProvider)
        {
        }
    
        public Stub_NuGet_Packaging_PackageArchiveReader(global::System.IO.Stream stream, global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider, global::NuGet.Frameworks.IFrameworkCompatibilityProvider compatibilityProvider)
            : base(stream, frameworkProvider, compatibilityProvider)
        {
        }
    
        public Stub_NuGet_Packaging_PackageArchiveReader(string filePath, global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider, global::NuGet.Frameworks.IFrameworkCompatibilityProvider compatibilityProvider)
            : base(filePath, frameworkProvider, compatibilityProvider)
        {
        }
    
        public Stub_NuGet_Packaging_PackageArchiveReader(global::System.IO.Stream stream, bool leaveStreamOpen, global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider, global::NuGet.Frameworks.IFrameworkCompatibilityProvider compatibilityProvider)
            : base(stream, leaveStreamOpen, frameworkProvider, compatibilityProvider)
        {
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
        public void ExposeMethod_1()
        {
            ThrowIfZipReadStreamIsNull();
        }
    
        public global::NuGet.Packaging.Signing.SigningSpecifications ExposeGet_0()
        {
            return SigningSpecifications;
        }
    
        public global::System.IO.Stream ExposeGet_1()
        {
            return ZipReadStream;
        }
    
        public void ExposeSet_2(global::System.IO.Stream value)
        {
            ZipReadStream = value;
        }
    
    }

    private sealed class Stub_NuGet_Packaging_PackageFolderReader : global::NuGet.Packaging.PackageFolderReader
    {
        public Stub_NuGet_Packaging_PackageFolderReader(global::System.IO.DirectoryInfo folder)
            : base(folder)
        {
        }
    
        public Stub_NuGet_Packaging_PackageFolderReader(string folderPath)
            : base(folderPath)
        {
        }
    
        public Stub_NuGet_Packaging_PackageFolderReader(global::System.IO.DirectoryInfo folder, global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider, global::NuGet.Frameworks.IFrameworkCompatibilityProvider compatibilityProvider)
            : base(folder, frameworkProvider, compatibilityProvider)
        {
        }
    
        public Stub_NuGet_Packaging_PackageFolderReader(string folderPath, global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider, global::NuGet.Frameworks.IFrameworkCompatibilityProvider compatibilityProvider)
            : base(folderPath, frameworkProvider, compatibilityProvider)
        {
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
    }

    private sealed class Stub_NuGet_Packaging_PackagePathResolver : global::NuGet.Packaging.PackagePathResolver
    {
        public Stub_NuGet_Packaging_PackagePathResolver(string rootDirectory, bool useSideBySidePaths)
            : base(rootDirectory, useSideBySidePaths)
        {
        }
    
        public string ExposeGet_0()
        {
            return Root;
        }
    
    }

    private sealed class Stub_NuGet_Packaging_PackageReaderBase : global::NuGet.Packaging.PackageReaderBase
    {
        public Stub_NuGet_Packaging_PackageReaderBase(global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider)
            : base(frameworkProvider)
        {
        }
    
        public Stub_NuGet_Packaging_PackageReaderBase(global::NuGet.Frameworks.IFrameworkNameProvider frameworkProvider, global::NuGet.Frameworks.IFrameworkCompatibilityProvider compatibilityProvider)
            : base(frameworkProvider, compatibilityProvider)
        {
        }
    
        public override bool CanVerifySignedPackages(global::NuGet.Packaging.Signing.SignedPackageVerifierSettings verifierSettings)
        {
            return Get<bool>();
        }
    
        public override global::System.Collections.Generic.IEnumerable<string> CopyFiles(string destination, global::System.Collections.Generic.IEnumerable<string> packageFiles, global::NuGet.Packaging.Core.ExtractPackageFileDelegate extractFile, global::NuGet.Common.ILogger logger, global::System.Threading.CancellationToken token)
        {
            return Get<global::System.Collections.Generic.IEnumerable<string>>();
        }
    
        protected override void Dispose(bool disposing)
        {
        }
    
        public override global::System.Threading.Tasks.Task<byte[]> GetArchiveHashAsync(global::NuGet.Common.HashAlgorithmName hashAlgorithm, global::System.Threading.CancellationToken token)
        {
            return Get<global::System.Threading.Tasks.Task<byte[]>>();
        }
    
        public override string GetContentHash(global::System.Threading.CancellationToken token, global::System.Func<string> GetUnsignedPackageHash)
        {
            return Get<string>();
        }
    
        public override global::System.Collections.Generic.IEnumerable<string> GetFiles()
        {
            return Get<global::System.Collections.Generic.IEnumerable<string>>();
        }
    
        public override global::System.Collections.Generic.IEnumerable<string> GetFiles(string folder)
        {
            return Get<global::System.Collections.Generic.IEnumerable<string>>();
        }
    
        public override global::System.Threading.Tasks.Task<global::NuGet.Packaging.Signing.PrimarySignature> GetPrimarySignatureAsync(global::System.Threading.CancellationToken token)
        {
            return Get<global::System.Threading.Tasks.Task<global::NuGet.Packaging.Signing.PrimarySignature>>();
        }
    
        public override global::System.IO.Stream GetStream(string path)
        {
            return Get<global::System.IO.Stream>();
        }
    
        public override global::System.Threading.Tasks.Task<bool> IsSignedAsync(global::System.Threading.CancellationToken token)
        {
            return Get<global::System.Threading.Tasks.Task<bool>>();
        }
    
        public override global::System.Threading.Tasks.Task ValidateIntegrityAsync(global::NuGet.Packaging.Signing.SignatureContent signatureContent, global::System.Threading.CancellationToken token)
        {
            return Get<global::System.Threading.Tasks.Task>();
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
        public global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.FrameworkSpecificGroup> ExposeMethod_1(string folder)
        {
            return GetFileGroups(folder);
        }
    
        public global::NuGet.Frameworks.NuGetFramework ExposeMethod_2(string path, bool allowSubFolders)
        {
            return GetFrameworkFromPath(path, allowSubFolders);
        }
    
        public static string ExposeMethod_3(global::System.Collections.Generic.IEnumerable<string> files)
        {
            return GetNuspecFile(files);
        }
    
        public static bool ExposeMethod_4(string packageId, string path)
        {
            return IsAllowedBuildFile(packageId, path);
        }
    
        public static bool ExposeMethod_5(string path)
        {
            return IsReferenceAssembly(path);
        }
    
        public string ExposeMethod_6(string path)
        {
            return NormalizeDirectoryPath(path);
        }
    
        public static void ExposeMethod_7(string normalizedDestination, global::System.Collections.Generic.IEnumerable<string> packageFiles, global::NuGet.Packaging.Core.PackageIdentity packageIdentity)
        {
            ValidatePackageEntries(normalizedDestination, packageFiles, packageIdentity);
        }
    
        public static void ExposeMethod_8(string normalizedDestination, string normalizedFilePath, global::NuGet.Packaging.Core.PackageIdentity packageIdentity)
        {
            ValidatePackageEntry(normalizedDestination, normalizedFilePath, packageIdentity);
        }
    
        public global::NuGet.Frameworks.IFrameworkCompatibilityProvider ExposeGet_0()
        {
            return CompatibilityProvider;
        }
    
        public void ExposeSet_1(global::NuGet.Frameworks.IFrameworkCompatibilityProvider value)
        {
            CompatibilityProvider = value;
        }
    
        public global::NuGet.Frameworks.IFrameworkNameProvider ExposeGet_2()
        {
            return FrameworkProvider;
        }
    
        public void ExposeSet_3(global::NuGet.Frameworks.IFrameworkNameProvider value)
        {
            FrameworkProvider = value;
        }
    
    }

    private sealed class Stub_NuGet_Packaging_PackagesConfigWriter : global::NuGet.Packaging.PackagesConfigWriter
    {
        public Stub_NuGet_Packaging_PackagesConfigWriter(global::System.IO.Stream stream, bool createNew)
            : base(stream, createNew)
        {
        }
    
        public Stub_NuGet_Packaging_PackagesConfigWriter(string fullPath, bool createNew)
            : base(fullPath, createNew)
        {
        }
    
        public Stub_NuGet_Packaging_PackagesConfigWriter(global::System.IO.Stream stream, bool createNew, global::NuGet.Frameworks.IFrameworkNameProvider frameworkMappings)
            : base(stream, createNew, frameworkMappings)
        {
        }
    
        public Stub_NuGet_Packaging_PackagesConfigWriter(string fullPath, bool createNew, global::NuGet.Frameworks.IFrameworkNameProvider frameworkMappings)
            : base(fullPath, createNew, frameworkMappings)
        {
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_KeyPairFileReader : global::NuGet.Packaging.Signing.KeyPairFileReader
    {
        public Stub_NuGet_Packaging_Signing_KeyPairFileReader(global::System.IO.Stream stream, global::System.Text.Encoding encoding)
            : base(stream, encoding)
        {
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_KeyPairFileWriter : global::NuGet.Packaging.Signing.KeyPairFileWriter
    {
        public Stub_NuGet_Packaging_Signing_KeyPairFileWriter(global::System.IO.Stream stream, global::System.Text.Encoding encoding, bool leaveOpen)
            : base(stream, encoding, leaveOpen)
        {
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_PackageVerificationResult : global::NuGet.Packaging.Signing.PackageVerificationResult
    {
        public Stub_NuGet_Packaging_Signing_PackageVerificationResult(global::NuGet.Packaging.Signing.SignatureVerificationStatus trust, global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog> issues)
            : base(trust, issues)
        {
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_PrimarySignature : global::NuGet.Packaging.Signing.PrimarySignature
    {
        public Stub_NuGet_Packaging_Signing_PrimarySignature(global::System.Security.Cryptography.Pkcs.SignedCms signedCms, global::NuGet.Packaging.Signing.SignatureType signatureType)
            : base(signedCms, signatureType)
        {
        }
    
        public static void ExposeMethod_0()
        {
            ThrowForInvalidPrimarySignature();
        }
    
        public void ExposeMethod_1()
        {
            ThrowForInvalidSignature();
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_Signature : global::NuGet.Packaging.Signing.Signature
    {
        public Stub_NuGet_Packaging_Signing_Signature(global::System.Security.Cryptography.Pkcs.SignerInfo signerInfo, global::NuGet.Packaging.Signing.SignatureType type)
            : base(signerInfo, type)
        {
        }
    
        public override byte[] GetSignatureValue()
        {
            return Get<byte[]>();
        }
    
        protected override void ThrowForInvalidSignature()
        {
        }
    
        public void ExposeMethod_0()
        {
            ThrowForInvalidSignature();
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_SignedPackageArchive : global::NuGet.Packaging.Signing.SignedPackageArchive
    {
        public Stub_NuGet_Packaging_Signing_SignedPackageArchive(global::System.IO.Stream packageReadStream, global::System.IO.Stream packageWriteStream)
            : base(packageReadStream, packageWriteStream)
        {
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_SigningSpecifications : global::NuGet.Packaging.Signing.SigningSpecifications
    {
        public Stub_NuGet_Packaging_Signing_SigningSpecifications()
            : base()
        {
        }
    
        public override string[] AllowedHashAlgorithmOids
        {
            get => Get<string[]>();
        }
    
        public override global::NuGet.Common.HashAlgorithmName[] AllowedHashAlgorithms
        {
            get => Get<global::NuGet.Common.HashAlgorithmName[]>();
        }
    
        public override string[] AllowedSignatureAlgorithmOids
        {
            get => Get<string[]>();
        }
    
        public override global::NuGet.Common.SignatureAlgorithmName[] AllowedSignatureAlgorithms
        {
            get => Get<global::NuGet.Common.SignatureAlgorithmName[]>();
        }
    
        public override global::System.Text.Encoding Encoding
        {
            get => Get<global::System.Text.Encoding>();
        }
    
        public override int RSAPublicKeyMinLength
        {
            get => Get<int>();
        }
    
        public override string SignaturePath
        {
            get => Get<string>();
        }
    
        public override string Version
        {
            get => Get<string>();
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_SignPackageRequest : global::NuGet.Packaging.Signing.SignPackageRequest
    {
        public Stub_NuGet_Packaging_Signing_SignPackageRequest(global::System.Security.Cryptography.X509Certificates.X509Certificate2 certificate, global::NuGet.Common.HashAlgorithmName signatureHashAlgorithm, global::NuGet.Common.HashAlgorithmName timestampHashAlgorithm)
            : base(certificate, signatureHashAlgorithm, timestampHashAlgorithm)
        {
        }
    
        public override global::NuGet.Packaging.Signing.SignatureType SignatureType
        {
            get => Get<global::NuGet.Packaging.Signing.SignatureType>();
        }
    
        public void ExposeMethod_0(bool disposing)
        {
            Dispose(disposing);
        }
    
    }

    private sealed class Stub_NuGet_Packaging_Signing_VerificationAllowListEntry : global::NuGet.Packaging.Signing.VerificationAllowListEntry
    {
        public Stub_NuGet_Packaging_Signing_VerificationAllowListEntry(global::NuGet.Packaging.Signing.VerificationTarget target, global::NuGet.Packaging.Signing.SignaturePlacement placement)
            : base(target, placement)
        {
        }
    
    }

    private static void Exercise_NuGet_Client_ManagedCodeConventions()
    {
        Touch(typeof(global::NuGet.Client.ManagedCodeConventions));
        try
        {
            _ = new global::NuGet.Client.ManagedCodeConventions(Get<global::NuGet.RuntimeModel.RuntimeGraph>());
            global::NuGet.Client.ManagedCodeConventions instance = new global::NuGet.Client.ManagedCodeConventions(Get<global::NuGet.RuntimeModel.RuntimeGraph>());
            _ = instance.Criteria;
            _ = instance.Patterns;
            _ = instance.Properties;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Client_ManagedCodeConventions_ManagedCodeCriteria()
    {
        Touch(typeof(global::NuGet.Client.ManagedCodeConventions.ManagedCodeCriteria));
        try
        {
            global::NuGet.Client.ManagedCodeConventions.ManagedCodeCriteria instance = Get<global::NuGet.Client.ManagedCodeConventions.ManagedCodeCriteria>();
            _ = instance.ForFramework(Get<global::NuGet.Frameworks.NuGetFramework>());
            _ = instance.ForFrameworkAndRuntime(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<string>());
            _ = instance.ForRuntime(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Client_ManagedCodeConventions_ManagedCodePatterns()
    {
        Touch(typeof(global::NuGet.Client.ManagedCodeConventions.ManagedCodePatterns));
        try
        {
            global::NuGet.Client.ManagedCodeConventions.ManagedCodePatterns instance = Get<global::NuGet.Client.ManagedCodeConventions.ManagedCodePatterns>();
            _ = instance.AnyTargettedFile;
            _ = instance.CompileLibAssemblies;
            _ = instance.CompileRefAssemblies;
            _ = instance.ContentFiles;
            _ = instance.EmbedAssemblies;
            _ = instance.MSBuildFiles;
            _ = instance.MSBuildMultiTargetingFiles;
            _ = instance.MSBuildTransitiveFiles;
            _ = instance.NativeLibraries;
            _ = instance.ResourceAssemblies;
            _ = instance.RuntimeAssemblies;
            _ = instance.ToolsAssemblies;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Client_ManagedCodeConventions_PropertyNames()
    {
        Touch(typeof(global::NuGet.Client.ManagedCodeConventions.PropertyNames));
        try
        {
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.AnyValue;
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.CodeLanguage;
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.Locale;
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.ManagedAssembly;
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.MSBuild;
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.RuntimeIdentifier;
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.SatelliteAssembly;
            _ = global::NuGet.Client.ManagedCodeConventions.PropertyNames.TargetFrameworkMoniker;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_Asset()
    {
        Touch(typeof(global::NuGet.ContentModel.Asset));
        try
        {
            _ = new global::NuGet.ContentModel.Asset { Path = Get<string>() };
            global::NuGet.ContentModel.Asset instance = new global::NuGet.ContentModel.Asset { Path = Get<string>() };
            _ = instance.Link;
            instance.Link = Get<string>();
            _ = instance.Path;
            instance.Path = Get<string>();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_ContentItem()
    {
        Touch(typeof(global::NuGet.ContentModel.ContentItem));
        try
        {
            _ = new global::NuGet.ContentModel.ContentItem { Path = Get<string>() };
            global::NuGet.ContentModel.ContentItem instance = new global::NuGet.ContentModel.ContentItem { Path = Get<string>() };
            _ = instance.Path;
            _ = instance.Properties;
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_ContentItemCollection()
    {
        Touch(typeof(global::NuGet.ContentModel.ContentItemCollection));
        try
        {
            _ = new global::NuGet.ContentModel.ContentItemCollection();
            global::NuGet.ContentModel.ContentItemCollection instance = new global::NuGet.ContentModel.ContentItemCollection();
            _ = instance.HasContract;
            _ = instance.FindBestItemGroup(Get<global::NuGet.ContentModel.SelectionCriteria>(), Get<global::NuGet.ContentModel.PatternSet[]>());
            _ = instance.FindItems(Get<global::NuGet.ContentModel.PatternSet>());
            instance.Load(Get<global::System.Collections.Generic.IEnumerable<string>>());
            instance.PopulateItemGroups(Get<global::NuGet.ContentModel.PatternSet>(), Get<global::System.Collections.Generic.IList<global::NuGet.ContentModel.ContentItemGroup>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_ContentItemGroup()
    {
        Touch(typeof(global::NuGet.ContentModel.ContentItemGroup));
        try
        {
            _ = new global::NuGet.ContentModel.ContentItemGroup();
            global::NuGet.ContentModel.ContentItemGroup instance = new global::NuGet.ContentModel.ContentItemGroup();
            _ = instance.Items;
            _ = instance.Properties;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_ContentPropertyDefinition()
    {
        Touch(typeof(global::NuGet.ContentModel.ContentPropertyDefinition));
        try
        {
            global::NuGet.ContentModel.ContentPropertyDefinition instance = Get<global::NuGet.ContentModel.ContentPropertyDefinition>();
            _ = instance.CompareTest;
            _ = instance.CompatibilityTest;
            _ = instance.FileExtensionAllowSubFolders;
            _ = instance.FileExtensions;
            _ = instance.Name;
            _ = instance.Compare(Get<object>(), Get<object>(), Get<object>());
            _ = instance.IsCriteriaSatisfied(Get<object>(), Get<object>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_Infrastructure_PatternExpression()
    {
        Touch(typeof(global::NuGet.ContentModel.Infrastructure.PatternExpression));
        try
        {
            _ = new global::NuGet.ContentModel.Infrastructure.PatternExpression(Get<global::NuGet.ContentModel.PatternDefinition>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_PatternDefinition()
    {
        Touch(typeof(global::NuGet.ContentModel.PatternDefinition));
        try
        {
            _ = new global::NuGet.ContentModel.PatternDefinition(Get<string>());
            _ = new global::NuGet.ContentModel.PatternDefinition(Get<string>(), Get<global::NuGet.ContentModel.PatternTable>());
            _ = new global::NuGet.ContentModel.PatternDefinition(Get<string>(), Get<global::NuGet.ContentModel.PatternTable>(), Get<global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, object>>>());
            global::NuGet.ContentModel.PatternDefinition instance = new global::NuGet.ContentModel.PatternDefinition(Get<string>());
            _ = instance.Defaults;
            _ = instance.Pattern;
            _ = instance.Table;
            _ = (global::NuGet.ContentModel.PatternDefinition)Get<string>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_PatternSet()
    {
        Touch(typeof(global::NuGet.ContentModel.PatternSet));
        try
        {
            _ = new global::NuGet.ContentModel.PatternSet(Get<global::System.Collections.Generic.IReadOnlyDictionary<string, global::NuGet.ContentModel.ContentPropertyDefinition>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.ContentModel.PatternDefinition>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.ContentModel.PatternDefinition>>());
            global::NuGet.ContentModel.PatternSet instance = new global::NuGet.ContentModel.PatternSet(Get<global::System.Collections.Generic.IReadOnlyDictionary<string, global::NuGet.ContentModel.ContentPropertyDefinition>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.ContentModel.PatternDefinition>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.ContentModel.PatternDefinition>>());
            _ = instance.GroupPatterns;
            _ = instance.PathPatterns;
            _ = instance.PropertyDefinitions;
            instance.PropertyDefinitions = Get<global::System.Collections.Generic.IReadOnlyDictionary<string, global::NuGet.ContentModel.ContentPropertyDefinition>>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_PatternTable()
    {
        Touch(typeof(global::NuGet.ContentModel.PatternTable));
        try
        {
            _ = new global::NuGet.ContentModel.PatternTable();
            _ = new global::NuGet.ContentModel.PatternTable(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.ContentModel.PatternTableEntry>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_PatternTableEntry()
    {
        Touch(typeof(global::NuGet.ContentModel.PatternTableEntry));
        try
        {
            _ = new global::NuGet.ContentModel.PatternTableEntry(Get<string>(), Get<string>(), Get<object>());
            global::NuGet.ContentModel.PatternTableEntry instance = new global::NuGet.ContentModel.PatternTableEntry(Get<string>(), Get<string>(), Get<object>());
            _ = instance.Name;
            _ = instance.PropertyName;
            _ = instance.Value;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_SelectionCriteria()
    {
        Touch(typeof(global::NuGet.ContentModel.SelectionCriteria));
        try
        {
            _ = new global::NuGet.ContentModel.SelectionCriteria();
            global::NuGet.ContentModel.SelectionCriteria instance = new global::NuGet.ContentModel.SelectionCriteria();
            _ = instance.Entries;
            instance.Entries = Get<global::System.Collections.Generic.IList<global::NuGet.ContentModel.SelectionCriteriaEntry>>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_SelectionCriteriaBuilder()
    {
        Touch(typeof(global::NuGet.ContentModel.SelectionCriteriaBuilder));
        try
        {
            _ = new global::NuGet.ContentModel.SelectionCriteriaBuilder(Get<global::System.Collections.Generic.IReadOnlyDictionary<string, global::NuGet.ContentModel.ContentPropertyDefinition>>());
            global::NuGet.ContentModel.SelectionCriteriaBuilder instance = new global::NuGet.ContentModel.SelectionCriteriaBuilder(Get<global::System.Collections.Generic.IReadOnlyDictionary<string, global::NuGet.ContentModel.ContentPropertyDefinition>>());
            _ = instance.Add;
            _ = instance.Criteria;
            _ = instance.Properties;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_SelectionCriteriaEntry()
    {
        Touch(typeof(global::NuGet.ContentModel.SelectionCriteriaEntry));
        try
        {
            _ = new global::NuGet.ContentModel.SelectionCriteriaEntry();
            global::NuGet.ContentModel.SelectionCriteriaEntry instance = new global::NuGet.ContentModel.SelectionCriteriaEntry();
            _ = instance.Properties;
            instance.Properties = Get<global::System.Collections.Generic.IDictionary<string, object>>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_ContentModel_SelectionCriteriaEntryBuilder()
    {
        Touch(typeof(global::NuGet.ContentModel.SelectionCriteriaEntryBuilder));
        try
        {
            global::NuGet.ContentModel.SelectionCriteriaEntryBuilder instance = Get<global::NuGet.ContentModel.SelectionCriteriaEntryBuilder>();
            _ = instance.Add;
            _ = instance.Builder;
            _ = instance.Criteria;
            _ = instance.Entry;
            _ = instance[Get<string>(), Get<object>()];
            _ = instance[Get<string>(), Get<string>()];
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_CollectionExtensions()
    {
        Touch(typeof(global::NuGet.Packaging.CollectionExtensions));
        try
        {
            global::NuGet.Packaging.CollectionExtensions.AddRange<object>(Get<global::System.Collections.Generic.ICollection<object>>(), Get<global::System.Collections.Generic.IEnumerable<object>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_ContentFilesEntry()
    {
        Touch(typeof(global::NuGet.Packaging.Core.ContentFilesEntry));
        try
        {
            _ = new global::NuGet.Packaging.Core.ContentFilesEntry(Get<string>(), Get<string>(), Get<string>(), Get<bool?>(), Get<bool?>());
            global::NuGet.Packaging.Core.ContentFilesEntry instance = new global::NuGet.Packaging.Core.ContentFilesEntry(Get<string>(), Get<string>(), Get<string>(), Get<bool?>(), Get<bool?>());
            _ = instance.BuildAction;
            _ = instance.CopyToOutput;
            _ = instance.Exclude;
            _ = instance.Flatten;
            _ = instance.Include;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_ExtractPackageFileDelegate()
    {
        Touch(typeof(global::NuGet.Packaging.Core.ExtractPackageFileDelegate));
        try
        {
            global::NuGet.Packaging.Core.ExtractPackageFileDelegate instance = (source, target, stream) => Get<string>();
            _ = instance.BeginInvoke(Get<string>(), Get<string>(), Get<global::System.IO.Stream>(), Get<global::System.AsyncCallback>(), Get<object>());
            _ = instance.EndInvoke(Get<global::System.IAsyncResult>());
            _ = instance.Invoke(Get<string>(), Get<string>(), Get<global::System.IO.Stream>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_Fingerprints()
    {
        Touch(typeof(global::NuGet.Packaging.Core.Fingerprints));
        try
        {
            _ = new global::NuGet.Packaging.Core.Fingerprints(Get<global::System.Collections.Generic.IDictionary<string, string>>());
            global::NuGet.Packaging.Core.Fingerprints instance = new global::NuGet.Packaging.Core.Fingerprints(Get<global::System.Collections.Generic.IDictionary<string, string>>());
            _ = instance[Get<string>()];
            _ = instance.GetEnumerator();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_IAsyncPackageCoreReader()
    {
        Touch(typeof(global::NuGet.Packaging.Core.IAsyncPackageCoreReader));
        try
        {
            global::NuGet.Packaging.Core.IAsyncPackageCoreReader instance = Get<global::NuGet.Packaging.Core.IAsyncPackageCoreReader>();
            _ = instance.CopyFilesAsync(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.Core.ExtractPackageFileDelegate>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetFilesAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetFilesAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetIdentityAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetMinClientVersionAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetNuspecAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetNuspecFileAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetPackageTypesAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetStreamAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_INuspecCoreReader()
    {
        Touch(typeof(global::NuGet.Packaging.Core.INuspecCoreReader));
        try
        {
            global::NuGet.Packaging.Core.INuspecCoreReader instance = Get<global::NuGet.Packaging.Core.INuspecCoreReader>();
            _ = instance.GetId();
            _ = instance.GetIdentity();
            _ = instance.GetMetadata();
            _ = instance.GetMinClientVersion();
            _ = instance.GetPackageTypes();
            _ = instance.GetVersion();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_IPackageCoreReader()
    {
        Touch(typeof(global::NuGet.Packaging.Core.IPackageCoreReader));
        try
        {
            global::NuGet.Packaging.Core.IPackageCoreReader instance = Get<global::NuGet.Packaging.Core.IPackageCoreReader>();
            _ = instance.CopyFiles(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.Core.ExtractPackageFileDelegate>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetFiles();
            _ = instance.GetFiles(Get<string>());
            _ = instance.GetIdentity();
            _ = instance.GetMinClientVersion();
            _ = instance.GetNuspec();
            _ = instance.GetNuspecFile();
            _ = instance.GetPackageTypes();
            _ = instance.GetStream(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_IPackageIdentityComparer()
    {
        Touch(typeof(global::NuGet.Packaging.Core.IPackageIdentityComparer));
        try
        {
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_IRepositoryCertificateInfo()
    {
        Touch(typeof(global::NuGet.Packaging.Core.IRepositoryCertificateInfo));
        try
        {
            global::NuGet.Packaging.Core.IRepositoryCertificateInfo instance = Get<global::NuGet.Packaging.Core.IRepositoryCertificateInfo>();
            _ = instance.ContentUrl;
            _ = instance.Fingerprints;
            _ = instance.Issuer;
            _ = instance.NotAfter;
            _ = instance.NotBefore;
            _ = instance.Subject;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_NuspecCoreReader()
    {
        Touch(typeof(global::NuGet.Packaging.Core.NuspecCoreReader));
        try
        {
            _ = new global::NuGet.Packaging.Core.NuspecCoreReader(Get<global::System.IO.Stream>());
            _ = new global::NuGet.Packaging.Core.NuspecCoreReader(Get<global::System.Xml.Linq.XDocument>());
            global::NuGet.Packaging.Core.NuspecCoreReader instance = new global::NuGet.Packaging.Core.NuspecCoreReader(Get<global::System.IO.Stream>());
            _ = instance.GetDependencies();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_NuspecCoreReaderBase()
    {
        Touch(typeof(global::NuGet.Packaging.Core.NuspecCoreReaderBase));
        try
        {
            _ = new Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(Get<global::System.IO.Stream>());
            _ = new Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(Get<string>());
            _ = new Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(Get<global::System.Xml.Linq.XDocument>());
            _ = new Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(Get<global::System.IO.Stream>(), Get<bool>());
            Stub_NuGet_Packaging_Core_NuspecCoreReaderBase instance = new Stub_NuGet_Packaging_Core_NuspecCoreReaderBase(Get<global::System.IO.Stream>());
            _ = instance.ExposeGet_0();
            _ = instance.ExposeGet_1();
            _ = instance.Xml;
            _ = instance.GetDevelopmentDependency();
            _ = instance.GetId();
            _ = instance.GetIdentity();
            _ = instance.GetMetadata();
            _ = instance.GetMetadataValue(Get<string>());
            _ = instance.GetMinClientVersion();
            _ = instance.GetPackageTypes();
            _ = instance.GetVersion();
            _ = instance.IsServiceable();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_NuspecUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Core.NuspecUtility));
        try
        {
            _ = global::NuGet.Packaging.Core.NuspecUtility.FrameworkReference;
            _ = global::NuGet.Packaging.Core.NuspecUtility.FrameworkReferences;
            _ = global::NuGet.Packaging.Core.NuspecUtility.Group;
            _ = global::NuGet.Packaging.Core.NuspecUtility.License;
            _ = global::NuGet.Packaging.Core.NuspecUtility.Name;
            _ = global::NuGet.Packaging.Core.NuspecUtility.PackageType;
            _ = global::NuGet.Packaging.Core.NuspecUtility.PackageTypes;
            _ = global::NuGet.Packaging.Core.NuspecUtility.Repository;
            _ = global::NuGet.Packaging.Core.NuspecUtility.RepositoryBranch;
            _ = global::NuGet.Packaging.Core.NuspecUtility.RepositoryCommit;
            _ = global::NuGet.Packaging.Core.NuspecUtility.RepositoryUrl;
            _ = global::NuGet.Packaging.Core.NuspecUtility.Serviceable;
            _ = global::NuGet.Packaging.Core.NuspecUtility.TargetFramework;
            _ = global::NuGet.Packaging.Core.NuspecUtility.Type;
            _ = global::NuGet.Packaging.Core.NuspecUtility.Version;
            _ = global::NuGet.Packaging.Core.NuspecUtility.GetPackageTypes(Get<global::System.Xml.Linq.XElement>(), Get<bool>());
            _ = global::NuGet.Packaging.Core.NuspecUtility.IsServiceable(Get<global::System.Xml.Linq.XElement>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackageDependency()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackageDependency));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackageDependency(Get<string>());
            _ = new global::NuGet.Packaging.Core.PackageDependency(Get<string>(), Get<global::NuGet.Versioning.VersionRange>());
            _ = new global::NuGet.Packaging.Core.PackageDependency(Get<string>(), Get<global::NuGet.Versioning.VersionRange>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            global::NuGet.Packaging.Core.PackageDependency instance = new global::NuGet.Packaging.Core.PackageDependency(Get<string>());
            _ = instance.Exclude;
            _ = instance.Id;
            _ = instance.Include;
            _ = instance.VersionRange;
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageDependency>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackageDependencyComparer()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackageDependencyComparer));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackageDependencyComparer();
            _ = new global::NuGet.Packaging.Core.PackageDependencyComparer(Get<global::NuGet.Versioning.IVersionRangeComparer>());
            global::NuGet.Packaging.Core.PackageDependencyComparer instance = new global::NuGet.Packaging.Core.PackageDependencyComparer();
            _ = global::NuGet.Packaging.Core.PackageDependencyComparer.Default;
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageDependency>(), Get<global::NuGet.Packaging.Core.PackageDependency>());
            _ = instance.GetHashCode(Get<global::NuGet.Packaging.Core.PackageDependency>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackageDependencyInfo()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackageDependencyInfo));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackageDependencyInfo(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>>());
            _ = new global::NuGet.Packaging.Core.PackageDependencyInfo(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = new global::NuGet.Packaging.Core.PackageDependencyInfo(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>>());
            global::NuGet.Packaging.Core.PackageDependencyInfo instance = new global::NuGet.Packaging.Core.PackageDependencyInfo(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>>());
            _ = instance.Dependencies;
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageDependencyInfo>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackageDependencyInfoComparer()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackageDependencyInfoComparer));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackageDependencyInfoComparer();
            _ = new global::NuGet.Packaging.Core.PackageDependencyInfoComparer(Get<global::NuGet.Packaging.Core.IPackageIdentityComparer>(), Get<global::NuGet.Packaging.Core.PackageDependencyComparer>());
            global::NuGet.Packaging.Core.PackageDependencyInfoComparer instance = new global::NuGet.Packaging.Core.PackageDependencyInfoComparer();
            _ = global::NuGet.Packaging.Core.PackageDependencyInfoComparer.Default;
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageDependencyInfo>(), Get<global::NuGet.Packaging.Core.PackageDependencyInfo>());
            _ = instance.GetHashCode(Get<global::NuGet.Packaging.Core.PackageDependencyInfo>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackageIdentity()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackageIdentity));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackageIdentity(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            global::NuGet.Packaging.Core.PackageIdentity instance = new global::NuGet.Packaging.Core.PackageIdentity(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = global::NuGet.Packaging.Core.PackageIdentity.Comparer;
            _ = instance.HasVersion;
            _ = instance.Id;
            _ = instance.Version;
            _ = instance.CompareTo(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Versioning.VersionComparison>());
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackageIdentityComparer()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackageIdentityComparer));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackageIdentityComparer();
            _ = new global::NuGet.Packaging.Core.PackageIdentityComparer(Get<global::NuGet.Versioning.IVersionComparer>());
            _ = new global::NuGet.Packaging.Core.PackageIdentityComparer(Get<global::NuGet.Versioning.VersionComparison>());
            global::NuGet.Packaging.Core.PackageIdentityComparer instance = new global::NuGet.Packaging.Core.PackageIdentityComparer();
            _ = global::NuGet.Packaging.Core.PackageIdentityComparer.Default;
            _ = instance.Compare(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.GetHashCode(Get<global::NuGet.Packaging.Core.PackageIdentity>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackageType()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackageType));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackageType(Get<string>(), Get<global::System.Version>());
            global::NuGet.Packaging.Core.PackageType instance = new global::NuGet.Packaging.Core.PackageType(Get<string>(), Get<global::System.Version>());
            _ = global::NuGet.Packaging.Core.PackageType.Dependency;
            _ = global::NuGet.Packaging.Core.PackageType.DotnetCliTool;
            _ = global::NuGet.Packaging.Core.PackageType.DotnetPlatform;
            _ = global::NuGet.Packaging.Core.PackageType.DotnetTool;
            _ = global::NuGet.Packaging.Core.PackageType.EmptyVersion;
            _ = global::NuGet.Packaging.Core.PackageType.Legacy;
            _ = global::NuGet.Packaging.Core.PackageType.PackageTypeNameComparer;
            _ = global::NuGet.Packaging.Core.PackageType.SymbolsPackage;
            _ = instance.Name;
            _ = instance.Version;
            _ = instance.CompareTo(Get<global::NuGet.Packaging.Core.PackageType>());
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.PackageType>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = Get<global::NuGet.Packaging.Core.PackageType>() == Get<global::NuGet.Packaging.Core.PackageType>();
            _ = Get<global::NuGet.Packaging.Core.PackageType>() != Get<global::NuGet.Packaging.Core.PackageType>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackagingCoreConstants()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackagingCoreConstants));
        try
        {
            _ = global::NuGet.Packaging.Core.PackagingCoreConstants.EmptyFolder;
            _ = global::NuGet.Packaging.Core.PackagingCoreConstants.ForwardSlashEmptyFolder;
            _ = global::NuGet.Packaging.Core.PackagingCoreConstants.HashFileExtension;
            _ = global::NuGet.Packaging.Core.PackagingCoreConstants.NupkgExtension;
            _ = global::NuGet.Packaging.Core.PackagingCoreConstants.NupkgMetadataFileExtension;
            _ = global::NuGet.Packaging.Core.PackagingCoreConstants.NuspecExtension;
            _ = global::NuGet.Packaging.Core.PackagingCoreConstants.PackageDownloadMarkerFileExtension;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_PackagingException()
    {
        Touch(typeof(global::NuGet.Packaging.Core.PackagingException));
        try
        {
            _ = new global::NuGet.Packaging.Core.PackagingException(Get<string>());
            _ = new global::NuGet.Packaging.Core.PackagingException(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>());
            _ = new global::NuGet.Packaging.Core.PackagingException(Get<string>(), Get<global::System.Exception>());
            _ = new global::NuGet.Packaging.Core.PackagingException(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>(), Get<global::System.Exception>());
            global::NuGet.Packaging.Core.PackagingException instance = new global::NuGet.Packaging.Core.PackagingException(Get<string>());
            _ = instance.AsLogMessage();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Core_RepositoryMetadata()
    {
        Touch(typeof(global::NuGet.Packaging.Core.RepositoryMetadata));
        try
        {
            _ = new global::NuGet.Packaging.Core.RepositoryMetadata();
            _ = new global::NuGet.Packaging.Core.RepositoryMetadata(Get<string>(), Get<string>(), Get<string>(), Get<string>());
            global::NuGet.Packaging.Core.RepositoryMetadata instance = new global::NuGet.Packaging.Core.RepositoryMetadata();
            _ = instance.Branch;
            instance.Branch = Get<string>();
            _ = instance.Commit;
            instance.Commit = Get<string>();
            _ = instance.Type;
            instance.Type = Get<string>();
            _ = instance.Url;
            instance.Url = Get<string>();
            _ = instance.Equals(Get<global::NuGet.Packaging.Core.RepositoryMetadata>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = Get<global::NuGet.Packaging.Core.RepositoryMetadata>() == Get<global::NuGet.Packaging.Core.RepositoryMetadata>();
            _ = Get<global::NuGet.Packaging.Core.RepositoryMetadata>() != Get<global::NuGet.Packaging.Core.RepositoryMetadata>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ExtractionSource()
    {
        Touch(typeof(global::NuGet.Packaging.ExtractionSource));
        try
        {
            _ = global::NuGet.Packaging.ExtractionSource.DownloadResource;
            _ = global::NuGet.Packaging.ExtractionSource.NuGetFolderProject;
            _ = global::NuGet.Packaging.ExtractionSource.RestoreCommand;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FallbackPackagePathInfo()
    {
        Touch(typeof(global::NuGet.Packaging.FallbackPackagePathInfo));
        try
        {
            _ = new global::NuGet.Packaging.FallbackPackagePathInfo(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>(), Get<global::NuGet.Packaging.VersionFolderPathResolver>());
            global::NuGet.Packaging.FallbackPackagePathInfo instance = new global::NuGet.Packaging.FallbackPackagePathInfo(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>(), Get<global::NuGet.Packaging.VersionFolderPathResolver>());
            _ = instance.Id;
            _ = instance.PathResolver;
            _ = instance.Version;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FallbackPackagePathResolver()
    {
        Touch(typeof(global::NuGet.Packaging.FallbackPackagePathResolver));
        try
        {
            _ = new global::NuGet.Packaging.FallbackPackagePathResolver(Get<global::NuGet.Common.INuGetPathContext>());
            _ = new global::NuGet.Packaging.FallbackPackagePathResolver(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            global::NuGet.Packaging.FallbackPackagePathResolver instance = new global::NuGet.Packaging.FallbackPackagePathResolver(Get<global::NuGet.Common.INuGetPathContext>());
            _ = instance.GetPackageDirectory(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetPackageDirectory(Get<string>(), Get<string>());
            _ = instance.GetPackageInfo(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FrameworkAssemblyReference()
    {
        Touch(typeof(global::NuGet.Packaging.FrameworkAssemblyReference));
        try
        {
            _ = new global::NuGet.Packaging.FrameworkAssemblyReference(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Frameworks.NuGetFramework>>());
            global::NuGet.Packaging.FrameworkAssemblyReference instance = new global::NuGet.Packaging.FrameworkAssemblyReference(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Frameworks.NuGetFramework>>());
            _ = instance.AssemblyName;
            _ = instance.SupportedFrameworks;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FrameworkNameUtility()
    {
        Touch(typeof(global::NuGet.Packaging.FrameworkNameUtility));
        try
        {
            string effectivePath1 = Get<string>();
            _ = global::NuGet.Packaging.FrameworkNameUtility.ParseFrameworkFolderName(Get<string>(), Get<bool>(), out effectivePath1);
            string effectivePath2 = Get<string>();
            _ = global::NuGet.Packaging.FrameworkNameUtility.ParseFrameworkNameFromFilePath(Get<string>(), out effectivePath2);
            string effectivePath3 = Get<string>();
            _ = global::NuGet.Packaging.FrameworkNameUtility.ParseNuGetFrameworkFolderName(Get<string>(), Get<bool>(), out effectivePath3);
            string effectivePath4 = Get<string>();
            _ = global::NuGet.Packaging.FrameworkNameUtility.ParseNuGetFrameworkFromFilePath(Get<string>(), out effectivePath4);
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FrameworkReference()
    {
        Touch(typeof(global::NuGet.Packaging.FrameworkReference));
        try
        {
            _ = new global::NuGet.Packaging.FrameworkReference(Get<string>());
            global::NuGet.Packaging.FrameworkReference instance = new global::NuGet.Packaging.FrameworkReference(Get<string>());
            _ = instance.Name;
            _ = instance.Compare(Get<global::NuGet.Packaging.FrameworkReference>(), Get<global::NuGet.Packaging.FrameworkReference>());
            _ = instance.CompareTo(Get<global::NuGet.Packaging.FrameworkReference>());
            _ = instance.Equals(Get<global::NuGet.Packaging.FrameworkReference>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FrameworkReferenceGroup()
    {
        Touch(typeof(global::NuGet.Packaging.FrameworkReferenceGroup));
        try
        {
            _ = new global::NuGet.Packaging.FrameworkReferenceGroup(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.FrameworkReference>>());
            global::NuGet.Packaging.FrameworkReferenceGroup instance = new global::NuGet.Packaging.FrameworkReferenceGroup(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.FrameworkReference>>());
            _ = instance.FrameworkReferences;
            _ = instance.TargetFramework;
            _ = instance.Equals(Get<global::NuGet.Packaging.FrameworkReferenceGroup>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FrameworksExtensions()
    {
        Touch(typeof(global::NuGet.Packaging.FrameworksExtensions));
        try
        {
            _ = global::NuGet.Packaging.FrameworksExtensions.GetFrameworkString(Get<global::NuGet.Frameworks.NuGetFramework>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_FrameworkSpecificGroup()
    {
        Touch(typeof(global::NuGet.Packaging.FrameworkSpecificGroup));
        try
        {
            _ = new global::NuGet.Packaging.FrameworkSpecificGroup(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            global::NuGet.Packaging.FrameworkSpecificGroup instance = new global::NuGet.Packaging.FrameworkSpecificGroup(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            _ = instance.HasEmptyFolder;
            _ = instance.Items;
            _ = instance.TargetFramework;
            _ = instance.Equals(Get<global::NuGet.Packaging.FrameworkSpecificGroup>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_IAsyncPackageContentReader()
    {
        Touch(typeof(global::NuGet.Packaging.IAsyncPackageContentReader));
        try
        {
            global::NuGet.Packaging.IAsyncPackageContentReader instance = Get<global::NuGet.Packaging.IAsyncPackageContentReader>();
            _ = instance.GetBuildItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetContentItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetFrameworkItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetLibItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetPackageDependenciesAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetReferenceItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetToolItemsAsync(Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_IHashFunction()
    {
        Touch(typeof(global::NuGet.Packaging.IHashFunction));
        try
        {
            global::NuGet.Packaging.IHashFunction instance = Get<global::NuGet.Packaging.IHashFunction>();
            _ = instance.GetHash();
            instance.Update(Get<byte[]>(), Get<int>(), Get<int>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_INuspecReader()
    {
        Touch(typeof(global::NuGet.Packaging.INuspecReader));
        try
        {
            global::NuGet.Packaging.INuspecReader instance = Get<global::NuGet.Packaging.INuspecReader>();
            _ = instance.GetDependencyGroups();
            _ = instance.GetFrameworkReferenceGroups();
            _ = instance.GetLanguage();
            _ = instance.GetReferenceGroups();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_InvalidPackageIdException()
    {
        Touch(typeof(global::NuGet.Packaging.InvalidPackageIdException));
        try
        {
            _ = new global::NuGet.Packaging.InvalidPackageIdException(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_IPackageContentReader()
    {
        Touch(typeof(global::NuGet.Packaging.IPackageContentReader));
        try
        {
            global::NuGet.Packaging.IPackageContentReader instance = Get<global::NuGet.Packaging.IPackageContentReader>();
            _ = instance.GetBuildItems();
            _ = instance.GetContentItems();
            _ = instance.GetFrameworkItems();
            _ = instance.GetLibItems();
            _ = instance.GetPackageDependencies();
            _ = instance.GetReferenceItems();
            _ = instance.GetToolItems();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_IPackageDownloader()
    {
        Touch(typeof(global::NuGet.Packaging.IPackageDownloader));
        try
        {
            global::NuGet.Packaging.IPackageDownloader instance = Get<global::NuGet.Packaging.IPackageDownloader>();
            _ = instance.ContentReader;
            _ = instance.CoreReader;
            _ = instance.SignedPackageReader;
            _ = instance.Source;
            _ = instance.CopyNupkgFileToAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetPackageHashAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            instance.SetExceptionHandler(Get<global::System.Func<global::System.Exception, global::System.Threading.Tasks.Task<bool>>>());
            instance.SetThrottle(Get<global::System.Threading.SemaphoreSlim>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_IPackageFile()
    {
        Touch(typeof(global::NuGet.Packaging.IPackageFile));
        try
        {
            global::NuGet.Packaging.IPackageFile instance = Get<global::NuGet.Packaging.IPackageFile>();
            _ = instance.EffectivePath;
            _ = instance.LastWriteTime;
            _ = instance.NuGetFramework;
            _ = instance.Path;
            _ = instance.TargetFramework;
            _ = instance.GetStream();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_IPackageMetadata()
    {
        Touch(typeof(global::NuGet.Packaging.IPackageMetadata));
        try
        {
            global::NuGet.Packaging.IPackageMetadata instance = Get<global::NuGet.Packaging.IPackageMetadata>();
            _ = instance.Authors;
            _ = instance.ContentFiles;
            _ = instance.Copyright;
            _ = instance.DependencyGroups;
            _ = instance.Description;
            _ = instance.DevelopmentDependency;
            _ = instance.FrameworkReferenceGroups;
            _ = instance.FrameworkReferences;
            _ = instance.Icon;
            _ = instance.IconUrl;
            _ = instance.Id;
            _ = instance.Language;
            _ = instance.LicenseMetadata;
            _ = instance.LicenseUrl;
            _ = instance.MinClientVersion;
            _ = instance.Owners;
            _ = instance.PackageAssemblyReferences;
            _ = instance.PackageTypes;
            _ = instance.ProjectUrl;
            _ = instance.Readme;
            _ = instance.ReleaseNotes;
            _ = instance.Repository;
            _ = instance.RequireLicenseAcceptance;
            _ = instance.Serviceable;
            _ = instance.Summary;
            _ = instance.Tags;
            _ = instance.Title;
            _ = instance.Version;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_IPackageResolver()
    {
        Touch(typeof(global::NuGet.Packaging.IPackageResolver));
        try
        {
            global::NuGet.Packaging.IPackageResolver instance = Get<global::NuGet.Packaging.IPackageResolver>();
            _ = instance.Resolve(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageIdentity>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependencyInfo>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReference>>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.Resolve(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageIdentity>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependencyInfo>>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.Resolve(Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependencyInfo>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReference>>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.Resolve(Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependencyInfo>>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_LicenseMetadata()
    {
        Touch(typeof(global::NuGet.Packaging.LicenseMetadata));
        try
        {
            _ = new global::NuGet.Packaging.LicenseMetadata(Get<global::NuGet.Packaging.LicenseType>(), Get<string>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>(), Get<global::System.Version>());
            global::NuGet.Packaging.LicenseMetadata instance = new global::NuGet.Packaging.LicenseMetadata(Get<global::NuGet.Packaging.LicenseType>(), Get<string>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>(), Get<global::System.Version>());
            _ = global::NuGet.Packaging.LicenseMetadata.CurrentVersion;
            _ = global::NuGet.Packaging.LicenseMetadata.EmptyVersion;
            _ = global::NuGet.Packaging.LicenseMetadata.LicenseFileDeprecationUrl;
            _ = global::NuGet.Packaging.LicenseMetadata.LicenseServiceLinkTemplate;
            _ = instance.License;
            _ = instance.LicenseExpression;
            _ = instance.LicenseUrl;
            _ = instance.Type;
            _ = instance.Version;
            _ = instance.WarningsAndErrors;
            _ = instance.Equals(Get<global::NuGet.Packaging.LicenseMetadata>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_ExceptionData()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.ExceptionData));
        try
        {
            _ = new global::NuGet.Packaging.Licenses.ExceptionData(Get<string>(), Get<bool>());
            global::NuGet.Packaging.Licenses.ExceptionData instance = new global::NuGet.Packaging.Licenses.ExceptionData(Get<string>(), Get<bool>());
            _ = instance.IsDeprecatedLicenseId;
            _ = instance.LicenseExceptionID;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_LicenseData()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.LicenseData));
        try
        {
            _ = new global::NuGet.Packaging.Licenses.LicenseData(Get<string>(), Get<bool>(), Get<bool>(), Get<bool>());
            global::NuGet.Packaging.Licenses.LicenseData instance = new global::NuGet.Packaging.Licenses.LicenseData(Get<string>(), Get<bool>(), Get<bool>(), Get<bool>());
            _ = instance.IsDeprecatedLicenseId;
            _ = instance.IsFsfLibre;
            _ = instance.IsOsiApproved;
            _ = instance.LicenseID;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_LicenseExpressionType()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.LicenseExpressionType));
        try
        {
            _ = global::NuGet.Packaging.Licenses.LicenseExpressionType.License;
            _ = global::NuGet.Packaging.Licenses.LicenseExpressionType.Operator;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_LicenseOperator()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.LicenseOperator));
        try
        {
            _ = new Stub_NuGet_Packaging_Licenses_LicenseOperator(Get<global::NuGet.Packaging.Licenses.LicenseOperatorType>());
            Stub_NuGet_Packaging_Licenses_LicenseOperator instance = new Stub_NuGet_Packaging_Licenses_LicenseOperator(Get<global::NuGet.Packaging.Licenses.LicenseOperatorType>());
            _ = instance.OperatorType;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_LicenseOperatorType()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.LicenseOperatorType));
        try
        {
            _ = global::NuGet.Packaging.Licenses.LicenseOperatorType.LogicalOperator;
            _ = global::NuGet.Packaging.Licenses.LicenseOperatorType.WithOperator;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_LogicalOperator()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.LogicalOperator));
        try
        {
            _ = new global::NuGet.Packaging.Licenses.LogicalOperator(Get<global::NuGet.Packaging.Licenses.LogicalOperatorType>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>());
            global::NuGet.Packaging.Licenses.LogicalOperator instance = new global::NuGet.Packaging.Licenses.LogicalOperator(Get<global::NuGet.Packaging.Licenses.LogicalOperatorType>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>());
            _ = instance.Left;
            _ = instance.LogicalOperatorType;
            _ = instance.Right;
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_LogicalOperatorType()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.LogicalOperatorType));
        try
        {
            _ = global::NuGet.Packaging.Licenses.LogicalOperatorType.And;
            _ = global::NuGet.Packaging.Licenses.LogicalOperatorType.Or;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_NuGetLicense()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.NuGetLicense));
        try
        {
            global::NuGet.Packaging.Licenses.NuGetLicense instance = Get<global::NuGet.Packaging.Licenses.NuGetLicense>();
            _ = instance.Identifier;
            _ = instance.IsStandardLicense;
            _ = instance.Plus;
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_NuGetLicenseData()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.NuGetLicenseData));
        try
        {
            _ = global::NuGet.Packaging.Licenses.NuGetLicenseData.ExceptionList;
            _ = global::NuGet.Packaging.Licenses.NuGetLicenseData.LicenseList;
            _ = global::NuGet.Packaging.Licenses.NuGetLicenseData.LicenseListVersion;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_NuGetLicenseException()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.NuGetLicenseException));
        try
        {
            global::NuGet.Packaging.Licenses.NuGetLicenseException instance = Get<global::NuGet.Packaging.Licenses.NuGetLicenseException>();
            _ = instance.Identifier;
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_NuGetLicenseExpression()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.NuGetLicenseExpression));
        try
        {
            _ = new Stub_NuGet_Packaging_Licenses_NuGetLicenseExpression();
            Stub_NuGet_Packaging_Licenses_NuGetLicenseExpression instance = new Stub_NuGet_Packaging_Licenses_NuGetLicenseExpression();
            _ = instance.Type;
            instance.ExposeSet_0(Get<global::NuGet.Packaging.Licenses.LicenseExpressionType>());
            _ = global::NuGet.Packaging.Licenses.NuGetLicenseExpression.Parse(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_NuGetLicenseExpressionExtensions()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.NuGetLicenseExpressionExtensions));
        try
        {
            _ = global::NuGet.Packaging.Licenses.NuGetLicenseExpressionExtensions.HasOnlyStandardIdentifiers(Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>());
            _ = global::NuGet.Packaging.Licenses.NuGetLicenseExpressionExtensions.IsUnlicensed(Get<global::NuGet.Packaging.Licenses.NuGetLicense>());
            _ = global::NuGet.Packaging.Licenses.NuGetLicenseExpressionExtensions.IsUnlicensed(Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>());
            global::NuGet.Packaging.Licenses.NuGetLicenseExpressionExtensions.OnEachLeafNode(Get<global::NuGet.Packaging.Licenses.NuGetLicenseExpression>(), Get<global::System.Action<global::NuGet.Packaging.Licenses.NuGetLicense>>(), Get<global::System.Action<global::NuGet.Packaging.Licenses.NuGetLicenseException>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.NuGetLicenseExpressionParsingException));
        try
        {
            _ = new Stub_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException(Get<string>());
            _ = new Stub_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException(Get<global::System.Runtime.Serialization.SerializationInfo>(), Get<global::System.Runtime.Serialization.StreamingContext>());
            _ = new Stub_NuGet_Packaging_Licenses_NuGetLicenseExpressionParsingException(Get<string>(), Get<global::System.Exception>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Licenses_WithOperator()
    {
        Touch(typeof(global::NuGet.Packaging.Licenses.WithOperator));
        try
        {
            _ = new global::NuGet.Packaging.Licenses.WithOperator(Get<global::NuGet.Packaging.Licenses.NuGetLicense>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseException>());
            global::NuGet.Packaging.Licenses.WithOperator instance = new global::NuGet.Packaging.Licenses.WithOperator(Get<global::NuGet.Packaging.Licenses.NuGetLicense>(), Get<global::NuGet.Packaging.Licenses.NuGetLicenseException>());
            _ = instance.Exception;
            _ = instance.License;
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_LicenseType()
    {
        Touch(typeof(global::NuGet.Packaging.LicenseType));
        try
        {
            _ = global::NuGet.Packaging.LicenseType.Expression;
            _ = global::NuGet.Packaging.LicenseType.File;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Manifest()
    {
        Touch(typeof(global::NuGet.Packaging.Manifest));
        try
        {
            _ = new global::NuGet.Packaging.Manifest(Get<global::NuGet.Packaging.ManifestMetadata>());
            _ = new global::NuGet.Packaging.Manifest(Get<global::NuGet.Packaging.ManifestMetadata>(), Get<global::System.Collections.Generic.ICollection<global::NuGet.Packaging.ManifestFile>>());
            global::NuGet.Packaging.Manifest instance = new global::NuGet.Packaging.Manifest(Get<global::NuGet.Packaging.ManifestMetadata>());
            _ = instance.Files;
            _ = instance.HasFilesNode;
            _ = instance.Metadata;
            _ = global::NuGet.Packaging.Manifest.Create(Get<global::NuGet.Packaging.IPackageMetadata>());
            _ = global::NuGet.Packaging.Manifest.ReadFrom(Get<global::System.IO.Stream>(), Get<bool>());
            _ = global::NuGet.Packaging.Manifest.ReadFrom(Get<global::System.IO.Stream>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = global::NuGet.Packaging.Manifest.ReadFrom(Get<global::System.IO.Stream>(), Get<global::System.Func<string, string>>(), Get<bool>());
            instance.Save(Get<global::System.IO.Stream>(), Get<bool>());
            instance.Save(Get<global::System.IO.Stream>(), Get<int>(), Get<bool>());
            instance.Save(Get<global::System.IO.Stream>(), Get<int>());
            instance.Save(Get<global::System.IO.Stream>());
            global::NuGet.Packaging.Manifest.Validate(Get<global::NuGet.Packaging.Manifest>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ManifestContentFiles()
    {
        Touch(typeof(global::NuGet.Packaging.ManifestContentFiles));
        try
        {
            _ = new global::NuGet.Packaging.ManifestContentFiles { Include = Get<string>() };
            global::NuGet.Packaging.ManifestContentFiles instance = new global::NuGet.Packaging.ManifestContentFiles { Include = Get<string>() };
            _ = instance.BuildAction;
            instance.BuildAction = Get<string>();
            _ = instance.CopyToOutput;
            instance.CopyToOutput = Get<string>();
            _ = instance.Exclude;
            instance.Exclude = Get<string>();
            _ = instance.Flatten;
            instance.Flatten = Get<string>();
            _ = instance.Include;
            instance.Include = Get<string>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ManifestFile()
    {
        Touch(typeof(global::NuGet.Packaging.ManifestFile));
        try
        {
            _ = new global::NuGet.Packaging.ManifestFile();
            global::NuGet.Packaging.ManifestFile instance = new global::NuGet.Packaging.ManifestFile();
            _ = instance.Exclude;
            instance.Exclude = Get<string>();
            _ = instance.Source;
            instance.Source = Get<string>();
            _ = instance.Target;
            instance.Target = Get<string>();
            _ = instance.Validate();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ManifestMetadata()
    {
        Touch(typeof(global::NuGet.Packaging.ManifestMetadata));
        try
        {
            _ = new global::NuGet.Packaging.ManifestMetadata();
            _ = new global::NuGet.Packaging.ManifestMetadata(Get<global::NuGet.Packaging.IPackageMetadata>());
            global::NuGet.Packaging.ManifestMetadata instance = new global::NuGet.Packaging.ManifestMetadata();
            _ = instance.Authors;
            instance.Authors = Get<global::System.Collections.Generic.IEnumerable<string>>();
            _ = instance.ContentFiles;
            instance.ContentFiles = Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.ManifestContentFiles>>();
            _ = instance.Copyright;
            instance.Copyright = Get<string>();
            _ = instance.DependencyGroups;
            instance.DependencyGroups = Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageDependencyGroup>>();
            _ = instance.Description;
            instance.Description = Get<string>();
            _ = instance.DevelopmentDependency;
            instance.DevelopmentDependency = Get<bool>();
            _ = instance.EmitRequireLicenseAcceptance;
            instance.EmitRequireLicenseAcceptance = Get<bool>();
            _ = instance.FrameworkReferenceGroups;
            instance.FrameworkReferenceGroups = Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.FrameworkReferenceGroup>>();
            _ = instance.FrameworkReferences;
            instance.FrameworkReferences = Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.FrameworkAssemblyReference>>();
            _ = instance.Icon;
            instance.Icon = Get<string>();
            _ = instance.IconUrl;
            _ = instance.Id;
            instance.Id = Get<string>();
            _ = instance.Language;
            instance.Language = Get<string>();
            _ = instance.LicenseMetadata;
            instance.LicenseMetadata = Get<global::NuGet.Packaging.LicenseMetadata>();
            _ = instance.LicenseUrl;
            _ = instance.MinClientVersion;
            _ = instance.MinClientVersionString;
            instance.MinClientVersionString = Get<string>();
            _ = instance.Owners;
            instance.Owners = Get<global::System.Collections.Generic.IEnumerable<string>>();
            _ = instance.PackageAssemblyReferences;
            instance.PackageAssemblyReferences = Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReferenceSet>>();
            _ = instance.PackageTypes;
            instance.PackageTypes = Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageType>>();
            _ = instance.ProjectUrl;
            _ = instance.Readme;
            instance.Readme = Get<string>();
            _ = instance.ReleaseNotes;
            instance.ReleaseNotes = Get<string>();
            _ = instance.Repository;
            instance.Repository = Get<global::NuGet.Packaging.Core.RepositoryMetadata>();
            _ = instance.RequireLicenseAcceptance;
            instance.RequireLicenseAcceptance = Get<bool>();
            _ = instance.Serviceable;
            instance.Serviceable = Get<bool>();
            _ = instance.Summary;
            instance.Summary = Get<string>();
            _ = instance.Tags;
            instance.Tags = Get<string>();
            _ = instance.Title;
            instance.Title = Get<string>();
            _ = instance.Version;
            instance.Version = Get<global::NuGet.Versioning.NuGetVersion>();
            instance.SetIconUrl(Get<string>());
            instance.SetLicenseUrl(Get<string>());
            instance.SetProjectUrl(Get<string>());
            _ = instance.Validate();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ManifestSchemaUtility()
    {
        Touch(typeof(global::NuGet.Packaging.ManifestSchemaUtility));
        try
        {
            _ = global::NuGet.Packaging.ManifestSchemaUtility.GetSchemaNamespace(Get<int>());
            _ = global::NuGet.Packaging.ManifestSchemaUtility.GetVersionFromNamespace(Get<string>());
            _ = global::NuGet.Packaging.ManifestSchemaUtility.IsKnownSchema(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ManifestVersionUtility()
    {
        Touch(typeof(global::NuGet.Packaging.ManifestVersionUtility));
        try
        {
            _ = global::NuGet.Packaging.ManifestVersionUtility.DefaultVersion;
            _ = global::NuGet.Packaging.ManifestVersionUtility.SemverVersion;
            _ = global::NuGet.Packaging.ManifestVersionUtility.TargetFrameworkSupportForDependencyContentsAndToolsVersion;
            _ = global::NuGet.Packaging.ManifestVersionUtility.TargetFrameworkSupportForReferencesVersion;
            _ = global::NuGet.Packaging.ManifestVersionUtility.XdtTransformationVersion;
            _ = global::NuGet.Packaging.ManifestVersionUtility.GetManifestVersion(Get<global::NuGet.Packaging.ManifestMetadata>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_MinClientVersionException()
    {
        Touch(typeof(global::NuGet.Packaging.MinClientVersionException));
        try
        {
            _ = new global::NuGet.Packaging.MinClientVersionException(Get<string>());
            global::NuGet.Packaging.MinClientVersionException instance = new global::NuGet.Packaging.MinClientVersionException(Get<string>());
            _ = instance.AsLogMessage();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_MinClientVersionUtility()
    {
        Touch(typeof(global::NuGet.Packaging.MinClientVersionUtility));
        try
        {
            _ = global::NuGet.Packaging.MinClientVersionUtility.GetNuGetClientVersion();
            _ = global::NuGet.Packaging.MinClientVersionUtility.IsMinClientVersionCompatible(Get<global::NuGet.Packaging.Core.NuspecCoreReaderBase>());
            _ = global::NuGet.Packaging.MinClientVersionUtility.IsMinClientVersionCompatible(Get<global::NuGet.Versioning.NuGetVersion>());
            global::NuGet.Packaging.MinClientVersionUtility.VerifyMinClientVersion(Get<global::NuGet.Packaging.Core.NuspecCoreReaderBase>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_NupkgMetadataFile()
    {
        Touch(typeof(global::NuGet.Packaging.NupkgMetadataFile));
        try
        {
            _ = new global::NuGet.Packaging.NupkgMetadataFile { ContentHash = Get<string>() };
            global::NuGet.Packaging.NupkgMetadataFile instance = new global::NuGet.Packaging.NupkgMetadataFile { ContentHash = Get<string>() };
            _ = instance.ContentHash;
            instance.ContentHash = Get<string>();
            _ = instance.Source;
            instance.Source = Get<string>();
            _ = instance.Version;
            instance.Version = Get<int>();
            _ = instance.Equals(Get<global::NuGet.Packaging.NupkgMetadataFile>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_NupkgMetadataFileFormat()
    {
        Touch(typeof(global::NuGet.Packaging.NupkgMetadataFileFormat));
        try
        {
            _ = global::NuGet.Packaging.NupkgMetadataFileFormat.Version;
            _ = global::NuGet.Packaging.NupkgMetadataFileFormat.Read(Get<global::System.IO.Stream>(), Get<global::NuGet.Common.ILogger>(), Get<string>());
            _ = global::NuGet.Packaging.NupkgMetadataFileFormat.Read(Get<string>(), Get<global::NuGet.Common.ILogger>());
            _ = global::NuGet.Packaging.NupkgMetadataFileFormat.Read(Get<string>());
            global::NuGet.Packaging.NupkgMetadataFileFormat.Write(Get<global::System.IO.Stream>(), Get<global::NuGet.Packaging.NupkgMetadataFile>());
            global::NuGet.Packaging.NupkgMetadataFileFormat.Write(Get<string>(), Get<global::NuGet.Packaging.NupkgMetadataFile>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_NuspecReader()
    {
        Touch(typeof(global::NuGet.Packaging.NuspecReader));
        try
        {
            _ = new global::NuGet.Packaging.NuspecReader(Get<global::System.IO.Stream>());
            _ = new global::NuGet.Packaging.NuspecReader(Get<string>());
            _ = new global::NuGet.Packaging.NuspecReader(Get<global::System.Xml.Linq.XDocument>());
            _ = new global::NuGet.Packaging.NuspecReader(Get<string>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>());
            _ = new global::NuGet.Packaging.NuspecReader(Get<global::System.Xml.Linq.XDocument>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>());
            _ = new global::NuGet.Packaging.NuspecReader(Get<global::System.IO.Stream>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<bool>());
            global::NuGet.Packaging.NuspecReader instance = new global::NuGet.Packaging.NuspecReader(Get<global::System.IO.Stream>());
            _ = instance.GetAuthors();
            _ = instance.GetContentFiles();
            _ = instance.GetCopyright();
            _ = instance.GetDependencyGroups();
            _ = instance.GetDependencyGroups(Get<bool>());
            _ = instance.GetDescription();
            _ = instance.GetFrameworkAssemblyGroups();
            _ = instance.GetFrameworkReferenceGroups();
            _ = instance.GetFrameworkRefGroups();
            _ = instance.GetIcon();
            _ = instance.GetIconUrl();
            _ = instance.GetLanguage();
            _ = instance.GetLicenseMetadata();
            _ = instance.GetLicenseUrl();
            _ = instance.GetOwners();
            _ = instance.GetProjectUrl();
            _ = instance.GetReadme();
            _ = instance.GetReferenceGroups();
            _ = instance.GetReleaseNotes();
            _ = instance.GetRepositoryMetadata();
            _ = instance.GetRequireLicenseAcceptance();
            _ = instance.GetSummary();
            _ = instance.GetTags();
            _ = instance.GetTitle();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageArchiveReader()
    {
        Touch(typeof(global::NuGet.Packaging.PackageArchiveReader));
        try
        {
            _ = new Stub_NuGet_Packaging_PackageArchiveReader(Get<global::System.IO.Compression.ZipArchive>());
            _ = new Stub_NuGet_Packaging_PackageArchiveReader(Get<global::System.IO.Stream>());
            _ = new Stub_NuGet_Packaging_PackageArchiveReader(Get<global::System.IO.Stream>(), Get<bool>());
            _ = new Stub_NuGet_Packaging_PackageArchiveReader(Get<global::System.IO.Compression.ZipArchive>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            _ = new Stub_NuGet_Packaging_PackageArchiveReader(Get<global::System.IO.Stream>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            _ = new Stub_NuGet_Packaging_PackageArchiveReader(Get<string>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            _ = new Stub_NuGet_Packaging_PackageArchiveReader(Get<global::System.IO.Stream>(), Get<bool>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            Stub_NuGet_Packaging_PackageArchiveReader instance = new Stub_NuGet_Packaging_PackageArchiveReader(Get<global::System.IO.Compression.ZipArchive>());
            _ = instance.ExposeGet_0();
            _ = instance.ExposeGet_1();
            instance.ExposeSet_2(Get<global::System.IO.Stream>());
            _ = instance.CanVerifySignedPackages(Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>());
            _ = instance.CopyFiles(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.Core.ExtractPackageFileDelegate>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.CopyNupkgAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            instance.ExposeMethod_0(Get<bool>());
            _ = instance.EnumeratePackageEntries(Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<string>());
            _ = instance.ExtractFile(Get<string>(), Get<string>(), Get<global::NuGet.Common.ILogger>());
            _ = instance.GetArchiveHashAsync(Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetContentHash(Get<global::System.Threading.CancellationToken>(), Get<global::System.Func<string>>());
            _ = instance.GetEntry(Get<string>());
            _ = instance.GetFiles();
            _ = instance.GetFiles(Get<string>());
            _ = instance.GetPrimarySignatureAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetStream(Get<string>());
            _ = instance.IsSignedAsync(Get<global::System.Threading.CancellationToken>());
            instance.ExposeMethod_1();
            _ = instance.ValidateIntegrityAsync(Get<global::NuGet.Packaging.Signing.SignatureContent>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.ValidatePackageEntriesAsync(Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageBuilder()
    {
        Touch(typeof(global::NuGet.Packaging.PackageBuilder));
        try
        {
            _ = new global::NuGet.Packaging.PackageBuilder();
            _ = new global::NuGet.Packaging.PackageBuilder(Get<bool>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<bool>(), Get<global::NuGet.Common.ILogger>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<global::System.IO.Stream>(), Get<string>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<global::System.IO.Stream>(), Get<string>(), Get<global::System.Func<string, string>>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<global::System.IO.Stream>(), Get<string>(), Get<global::System.Func<string, string>>(), Get<string>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<bool>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Common.ILogger>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<bool>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Common.ILogger>(), Get<string>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Common.ILogger>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<bool>(), Get<string>());
            _ = new global::NuGet.Packaging.PackageBuilder(Get<string>(), Get<string>(), Get<global::System.Func<string, string>>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Common.ILogger>(), Get<string>());
            global::NuGet.Packaging.PackageBuilder instance = new global::NuGet.Packaging.PackageBuilder
            {
                DeterministicTimestamp = Get<string>(),
            };
            _ = global::NuGet.Packaging.PackageBuilder.MaxIconFileSize;
            _ = instance.Authors;
            _ = instance.ContentFiles;
            _ = instance.Copyright;
            instance.Copyright = Get<string>();
            _ = instance.DependencyGroups;
            _ = instance.Description;
            instance.Description = Get<string>();
            _ = instance.DevelopmentDependency;
            instance.DevelopmentDependency = Get<bool>();
            _ = instance.EmitRequireLicenseAcceptance;
            instance.EmitRequireLicenseAcceptance = Get<bool>();
            _ = instance.Files;
            _ = instance.FrameworkReferenceGroups;
            _ = instance.FrameworkReferences;
            _ = instance.HasSnapshotVersion;
            instance.HasSnapshotVersion = Get<bool>();
            _ = instance.Icon;
            instance.Icon = Get<string>();
            _ = instance.IconUrl;
            instance.IconUrl = Get<global::System.Uri>();
            _ = instance.Id;
            instance.Id = Get<string>();
            _ = instance.Language;
            instance.Language = Get<string>();
            _ = instance.LicenseMetadata;
            instance.LicenseMetadata = Get<global::NuGet.Packaging.LicenseMetadata>();
            _ = instance.LicenseUrl;
            instance.LicenseUrl = Get<global::System.Uri>();
            _ = instance.MinClientVersion;
            instance.MinClientVersion = Get<global::System.Version>();
            _ = instance.OutputName;
            instance.OutputName = Get<string>();
            _ = instance.Owners;
            _ = instance.PackageAssemblyReferences;
            instance.PackageAssemblyReferences = Get<global::System.Collections.Generic.ICollection<global::NuGet.Packaging.PackageReferenceSet>>();
            _ = instance.PackageTypes;
            instance.PackageTypes = Get<global::System.Collections.Generic.ICollection<global::NuGet.Packaging.Core.PackageType>>();
            _ = instance.ProjectUrl;
            instance.ProjectUrl = Get<global::System.Uri>();
            _ = instance.Properties;
            _ = instance.Readme;
            instance.Readme = Get<string>();
            _ = instance.ReleaseNotes;
            instance.ReleaseNotes = Get<string>();
            _ = instance.Repository;
            instance.Repository = Get<global::NuGet.Packaging.Core.RepositoryMetadata>();
            _ = instance.RequireLicenseAcceptance;
            instance.RequireLicenseAcceptance = Get<bool>();
            _ = instance.Serviceable;
            instance.Serviceable = Get<bool>();
            _ = instance.Summary;
            instance.Summary = Get<string>();
            _ = instance.Tags;
            _ = instance.TargetFrameworks;
            instance.TargetFrameworks = Get<global::System.Collections.Generic.IList<global::NuGet.Frameworks.NuGetFramework>>();
            _ = instance.Title;
            instance.Title = Get<string>();
            _ = instance.Version;
            instance.Version = Get<global::NuGet.Versioning.NuGetVersion>();
            instance.AddFiles(Get<string>(), Get<string>(), Get<string>(), Get<string>());
            instance.Populate(Get<global::NuGet.Packaging.ManifestMetadata>());
            instance.PopulateFiles(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.ManifestFile>>());
            instance.Save(Get<global::System.IO.Stream>());
            global::NuGet.Packaging.PackageBuilder.ValidateReferenceAssemblies(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.IPackageFile>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.PackageReferenceSet>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageDependencyGroup()
    {
        Touch(typeof(global::NuGet.Packaging.PackageDependencyGroup));
        try
        {
            _ = new global::NuGet.Packaging.PackageDependencyGroup(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>>());
            global::NuGet.Packaging.PackageDependencyGroup instance = new global::NuGet.Packaging.PackageDependencyGroup(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependency>>());
            _ = instance.Packages;
            _ = instance.TargetFramework;
            _ = instance.Equals(Get<global::NuGet.Packaging.PackageDependencyGroup>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageExtraction_PackageExtractionBehavior()
    {
        Touch(typeof(global::NuGet.Packaging.PackageExtraction.PackageExtractionBehavior));
        try
        {
            _ = global::NuGet.Packaging.PackageExtraction.PackageExtractionBehavior.XmlDocFileSaveMode;
            global::NuGet.Packaging.PackageExtraction.PackageExtractionBehavior.XmlDocFileSaveMode = Get<global::NuGet.Packaging.XmlDocFileSaveMode>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageExtractionContext()
    {
        Touch(typeof(global::NuGet.Packaging.PackageExtractionContext));
        try
        {
            _ = new global::NuGet.Packaging.PackageExtractionContext(Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::NuGet.Packaging.XmlDocFileSaveMode>(), Get<global::NuGet.Packaging.Signing.ClientPolicyContext>(), Get<global::NuGet.Common.ILogger>());
            global::NuGet.Packaging.PackageExtractionContext instance = new global::NuGet.Packaging.PackageExtractionContext(Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::NuGet.Packaging.XmlDocFileSaveMode>(), Get<global::NuGet.Packaging.Signing.ClientPolicyContext>(), Get<global::NuGet.Common.ILogger>());
            _ = instance.ClientPolicyContext;
            _ = instance.CopySatelliteFiles;
            instance.CopySatelliteFiles = Get<bool>();
            _ = instance.Logger;
            _ = instance.PackageSaveMode;
            instance.PackageSaveMode = Get<global::NuGet.Packaging.PackageSaveMode>();
            _ = instance.SignedPackageVerifier;
            instance.SignedPackageVerifier = Get<global::NuGet.Packaging.Signing.IPackageSignatureVerifier>();
            _ = instance.XmlDocFileSaveMode;
            instance.XmlDocFileSaveMode = Get<global::NuGet.Packaging.XmlDocFileSaveMode>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageExtractionResult()
    {
        Touch(typeof(global::NuGet.Packaging.PackageExtractionResult));
        try
        {
            _ = new global::NuGet.Packaging.PackageExtractionResult(Get<bool>(), Get<global::System.TimeSpan>(), Get<global::NuGet.Packaging.PackageSignType>(), Get<bool>(), Get<global::System.TimeSpan>());
            _ = new global::NuGet.Packaging.PackageExtractionResult(Get<bool>(), Get<global::System.TimeSpan>(), Get<global::NuGet.Packaging.PackageSignType>(), Get<bool>(), Get<global::System.DateTimeOffset>(), Get<global::System.DateTimeOffset>());
            global::NuGet.Packaging.PackageExtractionResult instance = new global::NuGet.Packaging.PackageExtractionResult(Get<bool>(), Get<global::System.TimeSpan>(), Get<global::NuGet.Packaging.PackageSignType>(), Get<bool>(), Get<global::System.TimeSpan>());
            _ = instance.Cached;
            _ = instance.Duration;
            instance.Duration = Get<global::System.TimeSpan>();
            _ = instance.PackageType;
            _ = instance.SignVerifyDelay;
            _ = instance.SignVerifyEndTime;
            _ = instance.SignVerifyStartTime;
            _ = instance.Success;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageExtractionTelemetryEvent()
    {
        Touch(typeof(global::NuGet.Packaging.PackageExtractionTelemetryEvent));
        try
        {
            _ = new global::NuGet.Packaging.PackageExtractionTelemetryEvent(Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::NuGet.Common.NuGetOperationStatus>(), Get<global::NuGet.Packaging.ExtractionSource>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
            global::NuGet.Packaging.PackageExtractionTelemetryEvent instance = new global::NuGet.Packaging.PackageExtractionTelemetryEvent(Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::NuGet.Common.NuGetOperationStatus>(), Get<global::NuGet.Packaging.ExtractionSource>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = global::NuGet.Packaging.PackageExtractionTelemetryEvent.EventName;
            _ = instance.ExtractionSource;
            _ = instance.PackageId;
            _ = instance.PackageSaveMode;
            _ = instance.PackageVersion;
            _ = instance.Status;
            instance.LogPackageIdentity(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            instance.SetResult(Get<global::NuGet.Common.NuGetOperationStatus>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageExtractor()
    {
        Touch(typeof(global::NuGet.Packaging.PackageExtractor));
        try
        {
            _ = global::NuGet.Packaging.PackageExtractor.CopySatelliteFilesAsync(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Packaging.PackagePathResolver>(), Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::NuGet.Packaging.PackageExtractionContext>(), Get<global::System.Threading.CancellationToken>());
            _ = global::NuGet.Packaging.PackageExtractor.ExtractPackageAsync(Get<string>(), Get<global::NuGet.Packaging.PackageReaderBase>(), Get<global::NuGet.Packaging.PackagePathResolver>(), Get<global::NuGet.Packaging.PackageExtractionContext>(), Get<global::System.Threading.CancellationToken>(), Get<global::System.Guid>());
            _ = global::NuGet.Packaging.PackageExtractor.ExtractPackageAsync(Get<string>(), Get<global::NuGet.Packaging.PackageReaderBase>(), Get<global::System.IO.Stream>(), Get<global::NuGet.Packaging.PackagePathResolver>(), Get<global::NuGet.Packaging.PackageExtractionContext>(), Get<global::System.Threading.CancellationToken>(), Get<global::System.Guid>());
            _ = global::NuGet.Packaging.PackageExtractor.ExtractPackageAsync(Get<string>(), Get<global::System.IO.Stream>(), Get<global::NuGet.Packaging.PackagePathResolver>(), Get<global::NuGet.Packaging.PackageExtractionContext>(), Get<global::System.Threading.CancellationToken>(), Get<global::System.Guid>());
            _ = global::NuGet.Packaging.PackageExtractor.InstallFromSourceAsync(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Packaging.IPackageDownloader>(), Get<global::NuGet.Packaging.VersionFolderPathResolver>(), Get<global::NuGet.Packaging.PackageExtractionContext>(), Get<global::System.Threading.CancellationToken>(), Get<global::System.Guid>());
            _ = global::NuGet.Packaging.PackageExtractor.InstallFromSourceAsync(Get<string>(), Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::System.Func<global::System.IO.Stream, global::System.Threading.Tasks.Task>>(), Get<global::NuGet.Packaging.VersionFolderPathResolver>(), Get<global::NuGet.Packaging.PackageExtractionContext>(), Get<global::System.Threading.CancellationToken>(), Get<global::System.Guid>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageFileExtractor()
    {
        Touch(typeof(global::NuGet.Packaging.PackageFileExtractor));
        try
        {
            _ = new global::NuGet.Packaging.PackageFileExtractor(Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.XmlDocFileSaveMode>());
            global::NuGet.Packaging.PackageFileExtractor instance = new global::NuGet.Packaging.PackageFileExtractor(Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.XmlDocFileSaveMode>());
            _ = instance.ExtractPackageFile(Get<string>(), Get<string>(), Get<global::System.IO.Stream>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageFolderReader()
    {
        Touch(typeof(global::NuGet.Packaging.PackageFolderReader));
        try
        {
            _ = new Stub_NuGet_Packaging_PackageFolderReader(Get<global::System.IO.DirectoryInfo>());
            _ = new Stub_NuGet_Packaging_PackageFolderReader(Get<string>());
            _ = new Stub_NuGet_Packaging_PackageFolderReader(Get<global::System.IO.DirectoryInfo>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            _ = new Stub_NuGet_Packaging_PackageFolderReader(Get<string>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            Stub_NuGet_Packaging_PackageFolderReader instance = new Stub_NuGet_Packaging_PackageFolderReader(Get<global::System.IO.DirectoryInfo>());
            _ = instance.CanVerifySignedPackages(Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>());
            _ = instance.CopyFiles(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.Core.ExtractPackageFileDelegate>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            instance.ExposeMethod_0(Get<bool>());
            _ = instance.GetArchiveHashAsync(Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetContentHash(Get<global::System.Threading.CancellationToken>(), Get<global::System.Func<string>>());
            _ = instance.GetFiles();
            _ = instance.GetFiles(Get<string>());
            _ = instance.GetNuspecFile();
            _ = instance.GetPrimarySignatureAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetStream(Get<string>());
            _ = instance.IsSignedAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.ValidateIntegrityAsync(Get<global::NuGet.Packaging.Signing.SignatureContent>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageHelper()
    {
        Touch(typeof(global::NuGet.Packaging.PackageHelper));
        try
        {
            _ = global::NuGet.Packaging.PackageHelper.GetInstalledPackageFilesAsync(Get<global::NuGet.Packaging.PackageArchiveReader>(), Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Packaging.PackagePathResolver>(), Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::System.Threading.CancellationToken>());
            _ = global::NuGet.Packaging.PackageHelper.GetInstalledSatelliteFilesAsync(Get<global::NuGet.Packaging.PackageArchiveReader>(), Get<global::NuGet.Packaging.PackagePathResolver>(), Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::System.Threading.CancellationToken>());
            _ = global::NuGet.Packaging.PackageHelper.GetSatelliteFilesAsync(Get<global::NuGet.Packaging.PackageReaderBase>(), Get<global::NuGet.Packaging.PackagePathResolver>(), Get<global::System.Threading.CancellationToken>());
            _ = global::NuGet.Packaging.PackageHelper.IsAssembly(Get<string>());
            _ = global::NuGet.Packaging.PackageHelper.IsManifest(Get<string>());
            _ = global::NuGet.Packaging.PackageHelper.IsNuspec(Get<string>());
            _ = global::NuGet.Packaging.PackageHelper.IsPackageFile(Get<string>(), Get<global::NuGet.Packaging.PackageSaveMode>());
            _ = global::NuGet.Packaging.PackageHelper.IsRoot(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageIdValidator()
    {
        Touch(typeof(global::NuGet.Packaging.PackageIdValidator));
        try
        {
            _ = global::NuGet.Packaging.PackageIdValidator.MaxPackageIdLength;
            _ = global::NuGet.Packaging.PackageIdValidator.IsValidPackageId(Get<string>());
            global::NuGet.Packaging.PackageIdValidator.ValidatePackageId(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagePathHelper()
    {
        Touch(typeof(global::NuGet.Packaging.PackagePathHelper));
        try
        {
            _ = global::NuGet.Packaging.PackagePathHelper.GetInstalledPackageFilePath(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Packaging.PackagePathResolver>());
            _ = global::NuGet.Packaging.PackagePathHelper.GetPackageLookupPaths(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Packaging.PackagePathResolver>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagePathResolver()
    {
        Touch(typeof(global::NuGet.Packaging.PackagePathResolver));
        try
        {
            _ = new Stub_NuGet_Packaging_PackagePathResolver(Get<string>(), Get<bool>());
            Stub_NuGet_Packaging_PackagePathResolver instance = new Stub_NuGet_Packaging_PackagePathResolver(Get<string>(), Get<bool>());
            _ = instance.ExposeGet_0();
            _ = instance.UseSideBySidePaths;
            _ = instance.GetInstalledPackageFilePath(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.GetInstalledPath(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.GetInstallPath(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.GetManifestFileName(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.GetPackageDirectoryName(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.GetPackageDownloadMarkerFileName(Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = instance.GetPackageFileName(Get<global::NuGet.Packaging.Core.PackageIdentity>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageReaderBase()
    {
        Touch(typeof(global::NuGet.Packaging.PackageReaderBase));
        try
        {
            _ = new Stub_NuGet_Packaging_PackageReaderBase(Get<global::NuGet.Frameworks.IFrameworkNameProvider>());
            _ = new Stub_NuGet_Packaging_PackageReaderBase(Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            Stub_NuGet_Packaging_PackageReaderBase instance = new Stub_NuGet_Packaging_PackageReaderBase(Get<global::NuGet.Frameworks.IFrameworkNameProvider>());
            _ = instance.ExposeGet_0();
            instance.ExposeSet_1(Get<global::NuGet.Frameworks.IFrameworkCompatibilityProvider>());
            _ = instance.ExposeGet_2();
            instance.ExposeSet_3(Get<global::NuGet.Frameworks.IFrameworkNameProvider>());
            _ = instance.NuspecReader;
            _ = instance.CanVerifySignedPackages(Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>());
            _ = instance.CopyFiles(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.Core.ExtractPackageFileDelegate>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.CopyFilesAsync(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.Core.ExtractPackageFileDelegate>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.CopyNupkgAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            instance.Dispose();
            instance.ExposeMethod_0(Get<bool>());
            _ = instance.GetArchiveHashAsync(Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetBuildItems();
            _ = instance.GetBuildItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetContentHash(Get<global::System.Threading.CancellationToken>(), Get<global::System.Func<string>>());
            _ = instance.GetContentItems();
            _ = instance.GetContentItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetDevelopmentDependency();
            _ = instance.GetDevelopmentDependencyAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.ExposeMethod_1(Get<string>());
            _ = instance.GetFiles();
            _ = instance.GetFiles(Get<string>());
            _ = instance.GetFilesAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetFilesAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.ExposeMethod_2(Get<string>(), Get<bool>());
            _ = instance.GetFrameworkItems();
            _ = instance.GetFrameworkItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetIdentity();
            _ = instance.GetIdentityAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetItems(Get<string>());
            _ = instance.GetItemsAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetLibItems();
            _ = instance.GetLibItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetMinClientVersion();
            _ = instance.GetMinClientVersionAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetNuspec();
            _ = instance.GetNuspecAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetNuspecFile();
            _ = Stub_NuGet_Packaging_PackageReaderBase.ExposeMethod_3(Get<global::System.Collections.Generic.IEnumerable<string>>());
            _ = instance.GetNuspecFileAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetNuspecReaderAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetPackageDependencies();
            _ = instance.GetPackageDependenciesAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetPackageTypes();
            _ = instance.GetPackageTypesAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetPrimarySignatureAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetReferenceItems();
            _ = instance.GetReferenceItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetStream(Get<string>());
            _ = instance.GetStreamAsync(Get<string>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetSupportedFrameworks();
            _ = instance.GetSupportedFrameworksAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.GetToolItems();
            _ = instance.GetToolItemsAsync(Get<global::System.Threading.CancellationToken>());
            _ = Stub_NuGet_Packaging_PackageReaderBase.ExposeMethod_4(Get<string>(), Get<string>());
            _ = Stub_NuGet_Packaging_PackageReaderBase.ExposeMethod_5(Get<string>());
            _ = instance.IsServiceable();
            _ = instance.IsServiceableAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.IsSignedAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.ExposeMethod_6(Get<string>());
            _ = instance.ValidateIntegrityAsync(Get<global::NuGet.Packaging.Signing.SignatureContent>(), Get<global::System.Threading.CancellationToken>());
            Stub_NuGet_Packaging_PackageReaderBase.ExposeMethod_7(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
            Stub_NuGet_Packaging_PackageReaderBase.ExposeMethod_8(Get<string>(), Get<string>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageReaderExtensions()
    {
        Touch(typeof(global::NuGet.Packaging.PackageReaderExtensions));
        try
        {
            _ = global::NuGet.Packaging.PackageReaderExtensions.GetPackageFilesAsync(Get<global::NuGet.Packaging.Core.IAsyncPackageCoreReader>(), Get<global::NuGet.Packaging.PackageSaveMode>(), Get<global::System.Threading.CancellationToken>());
            _ = global::NuGet.Packaging.PackageReaderExtensions.GetSatelliteFilesAsync(Get<global::NuGet.Packaging.IAsyncPackageContentReader>(), Get<string>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageReference()
    {
        Touch(typeof(global::NuGet.Packaging.PackageReference));
        try
        {
            _ = new global::NuGet.Packaging.PackageReference(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Frameworks.NuGetFramework>());
            _ = new global::NuGet.Packaging.PackageReference(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Frameworks.NuGetFramework>(), Get<bool>());
            _ = new global::NuGet.Packaging.PackageReference(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Frameworks.NuGetFramework>(), Get<bool>(), Get<bool>(), Get<bool>());
            _ = new global::NuGet.Packaging.PackageReference(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Frameworks.NuGetFramework>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Versioning.VersionRange>());
            global::NuGet.Packaging.PackageReference instance = new global::NuGet.Packaging.PackageReference(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Frameworks.NuGetFramework>());
            _ = instance.AllowedVersions;
            _ = instance.HasAllowedVersions;
            _ = instance.IsDevelopmentDependency;
            _ = instance.IsUserInstalled;
            _ = instance.PackageIdentity;
            _ = instance.RequireReinstallation;
            _ = instance.TargetFramework;
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageReferenceSet()
    {
        Touch(typeof(global::NuGet.Packaging.PackageReferenceSet));
        try
        {
            _ = new global::NuGet.Packaging.PackageReferenceSet(Get<global::System.Collections.Generic.IEnumerable<string>>());
            _ = new global::NuGet.Packaging.PackageReferenceSet(Get<global::NuGet.Frameworks.NuGetFramework>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            _ = new global::NuGet.Packaging.PackageReferenceSet(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            global::NuGet.Packaging.PackageReferenceSet instance = new global::NuGet.Packaging.PackageReferenceSet(Get<global::System.Collections.Generic.IEnumerable<string>>());
            _ = instance.References;
            _ = instance.TargetFramework;
            _ = instance.Validate();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageSaveMode()
    {
        Touch(typeof(global::NuGet.Packaging.PackageSaveMode));
        try
        {
            _ = global::NuGet.Packaging.PackageSaveMode.Defaultv2;
            _ = global::NuGet.Packaging.PackageSaveMode.Defaultv3;
            _ = global::NuGet.Packaging.PackageSaveMode.Files;
            _ = global::NuGet.Packaging.PackageSaveMode.None;
            _ = global::NuGet.Packaging.PackageSaveMode.Nupkg;
            _ = global::NuGet.Packaging.PackageSaveMode.Nuspec;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagesConfig()
    {
        Touch(typeof(global::NuGet.Packaging.PackagesConfig));
        try
        {
            _ = global::NuGet.Packaging.PackagesConfig.allowedVersionsAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.developmentDependencyAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.IdAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.MinClientAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.PackageNodeName;
            _ = global::NuGet.Packaging.PackagesConfig.PackagesNodeName;
            _ = global::NuGet.Packaging.PackagesConfig.RequireInstallAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.TargetFrameworkAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.UserInstalledAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.VersionAttributeName;
            _ = global::NuGet.Packaging.PackagesConfig.BoolAttribute(Get<global::System.Xml.Linq.XElement>(), Get<string>(), Get<bool>());
            global::System.Xml.Linq.XElement arg3 = Get<global::System.Xml.Linq.XElement>();
            _ = global::NuGet.Packaging.PackagesConfig.HasAttributeValue(Get<global::System.Xml.Linq.XElement>(), Get<string>(), Get<string>(), out arg3);
            string arg2 = Get<string>();
            _ = global::NuGet.Packaging.PackagesConfig.TryGetAttribute(Get<global::System.Xml.Linq.XElement>(), Get<string>(), out arg2);
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagesConfigReader()
    {
        Touch(typeof(global::NuGet.Packaging.PackagesConfigReader));
        try
        {
            _ = new global::NuGet.Packaging.PackagesConfigReader(Get<global::System.IO.Stream>());
            _ = new global::NuGet.Packaging.PackagesConfigReader(Get<global::System.Xml.Linq.XDocument>());
            _ = new global::NuGet.Packaging.PackagesConfigReader(Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::System.Xml.Linq.XDocument>());
            _ = new global::NuGet.Packaging.PackagesConfigReader(Get<global::System.IO.Stream>(), Get<bool>());
            _ = new global::NuGet.Packaging.PackagesConfigReader(Get<global::NuGet.Frameworks.IFrameworkNameProvider>(), Get<global::System.IO.Stream>(), Get<bool>());
            global::NuGet.Packaging.PackagesConfigReader instance = new global::NuGet.Packaging.PackagesConfigReader(Get<global::System.IO.Stream>());
            _ = instance.GetMinClientVersion();
            _ = instance.GetPackages();
            _ = instance.GetPackages(Get<bool>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagesConfigReaderException()
    {
        Touch(typeof(global::NuGet.Packaging.PackagesConfigReaderException));
        try
        {
            _ = new global::NuGet.Packaging.PackagesConfigReaderException(Get<string>());
            _ = new global::NuGet.Packaging.PackagesConfigReaderException(Get<string>(), Get<global::System.Exception>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagesConfigWriter()
    {
        Touch(typeof(global::NuGet.Packaging.PackagesConfigWriter));
        try
        {
            _ = new Stub_NuGet_Packaging_PackagesConfigWriter(Get<global::System.IO.Stream>(), Get<bool>());
            _ = new Stub_NuGet_Packaging_PackagesConfigWriter(Get<string>(), Get<bool>());
            _ = new Stub_NuGet_Packaging_PackagesConfigWriter(Get<global::System.IO.Stream>(), Get<bool>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>());
            _ = new Stub_NuGet_Packaging_PackagesConfigWriter(Get<string>(), Get<bool>(), Get<global::NuGet.Frameworks.IFrameworkNameProvider>());
            Stub_NuGet_Packaging_PackagesConfigWriter instance = new Stub_NuGet_Packaging_PackagesConfigWriter(Get<global::System.IO.Stream>(), Get<bool>());
            instance.AddPackageEntry(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Frameworks.NuGetFramework>());
            instance.AddPackageEntry(Get<global::NuGet.Packaging.PackageReference>());
            instance.AddPackageEntry(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>(), Get<global::NuGet.Frameworks.NuGetFramework>());
            instance.Dispose();
            instance.ExposeMethod_0(Get<bool>());
            instance.RemovePackageEntry(Get<global::NuGet.Packaging.Core.PackageIdentity>(), Get<global::NuGet.Frameworks.NuGetFramework>());
            instance.RemovePackageEntry(Get<global::NuGet.Packaging.PackageReference>());
            instance.RemovePackageEntry(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>(), Get<global::NuGet.Frameworks.NuGetFramework>());
            instance.UpdateOrAddPackageEntry(Get<global::System.Xml.Linq.XDocument>(), Get<global::NuGet.Packaging.PackageReference>());
            instance.UpdatePackageEntry(Get<global::NuGet.Packaging.PackageReference>(), Get<global::NuGet.Packaging.PackageReference>());
            instance.WriteFile(Get<string>());
            instance.WriteMinClientVersion(Get<global::NuGet.Versioning.NuGetVersion>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagesConfigWriterException()
    {
        Touch(typeof(global::NuGet.Packaging.PackagesConfigWriterException));
        try
        {
            _ = new global::NuGet.Packaging.PackagesConfigWriterException(Get<string>());
            _ = new global::NuGet.Packaging.PackagesConfigWriterException(Get<string>(), Get<global::System.Exception>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageSigningTelemetryEvent()
    {
        Touch(typeof(global::NuGet.Packaging.PackageSigningTelemetryEvent));
        try
        {
            _ = new global::NuGet.Packaging.PackageSigningTelemetryEvent();
            global::NuGet.Packaging.PackageSigningTelemetryEvent instance = new global::NuGet.Packaging.PackageSigningTelemetryEvent();
            _ = global::NuGet.Packaging.PackageSigningTelemetryEvent.EventName;
            _ = instance.ExtractionId;
            _ = instance.PackageSignType;
            _ = instance.Status;
            instance.SetResult(Get<global::NuGet.Packaging.PackageSignType>(), Get<global::NuGet.Common.NuGetOperationStatus>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackageSignType()
    {
        Touch(typeof(global::NuGet.Packaging.PackageSignType));
        try
        {
            _ = global::NuGet.Packaging.PackageSignType.Signed;
            _ = global::NuGet.Packaging.PackageSignType.Unsigned;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagingConstants()
    {
        Touch(typeof(global::NuGet.Packaging.PackagingConstants));
        try
        {
            _ = global::NuGet.Packaging.PackagingConstants.AgnosticFramework;
            _ = global::NuGet.Packaging.PackagingConstants.AnyCodeLanguage;
            _ = global::NuGet.Packaging.PackagingConstants.AnyFramework;
            _ = global::NuGet.Packaging.PackagingConstants.ContentFilesDefaultBuildAction;
            _ = global::NuGet.Packaging.PackagingConstants.ManifestExtension;
            _ = global::NuGet.Packaging.PackagingConstants.PackageVerifyDurationName;
            _ = global::NuGet.Packaging.PackagingConstants.SnupkgFormat;
            _ = global::NuGet.Packaging.PackagingConstants.SymbolsNupkgFormat;
            _ = global::NuGet.Packaging.PackagingConstants.TargetFrameworkPropertyKey;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PackagingConstants_Folders()
    {
        Touch(typeof(global::NuGet.Packaging.PackagingConstants.Folders));
        try
        {
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Analyzers;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Build;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.BuildCrossTargeting;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.BuildTransitive;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Content;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.ContentFiles;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Lib;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Native;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Ref;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Runtimes;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Source;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Tools;
            _ = global::NuGet.Packaging.PackagingConstants.Folders.Known;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_PhysicalPackageFile()
    {
        Touch(typeof(global::NuGet.Packaging.PhysicalPackageFile));
        try
        {
            _ = new global::NuGet.Packaging.PhysicalPackageFile { TargetPath = Get<string>() };
            _ = new global::NuGet.Packaging.PhysicalPackageFile(Get<global::System.IO.MemoryStream>()) { TargetPath = Get<string>() };
            global::NuGet.Packaging.PhysicalPackageFile instance = new global::NuGet.Packaging.PhysicalPackageFile { TargetPath = Get<string>() };
            _ = instance.EffectivePath;
            _ = instance.LastWriteTime;
            _ = instance.NuGetFramework;
            _ = instance.Path;
            _ = instance.SourcePath;
            instance.SourcePath = Get<string>();
            _ = instance.TargetFramework;
            _ = instance.TargetPath;
            instance.TargetPath = Get<string>();
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.GetStream();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_RepositorySignatureInfo()
    {
        Touch(typeof(global::NuGet.Packaging.RepositorySignatureInfo));
        try
        {
            _ = new global::NuGet.Packaging.RepositorySignatureInfo(Get<bool>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.IRepositoryCertificateInfo>>());
            global::NuGet.Packaging.RepositorySignatureInfo instance = new global::NuGet.Packaging.RepositorySignatureInfo(Get<bool>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.IRepositoryCertificateInfo>>());
            _ = instance.AllRepositorySigned;
            _ = instance.RepositoryCertificateInfos;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_RepositorySignatureInfoProvider()
    {
        Touch(typeof(global::NuGet.Packaging.RepositorySignatureInfoProvider));
        try
        {
            _ = new global::NuGet.Packaging.RepositorySignatureInfoProvider();
            global::NuGet.Packaging.RepositorySignatureInfoProvider instance = new global::NuGet.Packaging.RepositorySignatureInfoProvider();
            _ = global::NuGet.Packaging.RepositorySignatureInfoProvider.Instance;
            instance.AddOrUpdateRepositorySignatureInfo(Get<string>(), Get<global::NuGet.Packaging.RepositorySignatureInfo>());
            global::NuGet.Packaging.RepositorySignatureInfo arg1 = Get<global::NuGet.Packaging.RepositorySignatureInfo>();
            _ = instance.TryGetRepositorySignatureInfo(Get<string>(), out arg1);
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_AnalysisResources()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.AnalysisResources));
        try
        {
            _ = global::NuGet.Packaging.Rules.AnalysisResources.AssemblyDirectlyUnderLibWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.AssemblyOutsideLibWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.BuildConventionIsViolatedWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.Culture;
            global::NuGet.Packaging.Rules.AnalysisResources.Culture = Get<global::System.Globalization.CultureInfo>();
            _ = global::NuGet.Packaging.Rules.AnalysisResources.DefaultSpecValueWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.DependenciesGroupsForEachTFMBeginningToFiles;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.DependenciesGroupsForEachTFMBeginningToNuspec;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.DependenciesGroupsForEachTFMEndingToFile;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.DependenciesGroupsForEachTFMEndingToNuspec;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.DependenciesGroupsForEachTFMHasCompatMatch;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.DependenciesGroupsForEachTFMHasNoExactMatch;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.FilePathTooLongWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.IconUrlDeprecationWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidFrameworkWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidPlaceholderFileWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidPrereleaseDependencyWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidUndottedFrameworkInDependencyGroupsWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidUndottedFrameworkInFilesWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidUndottedFrameworkInFrameworkAssemblyGroupsWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidUndottedFrameworkInReferenceGroupsWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.InvalidUndottedFrameworkWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.LegacyVersionWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.LicenseUrlDeprecationWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.Migrator_AssemblyDirectlyUnderLibWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.Migrator_PackageHasContentFolder;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.Migrator_PackageHasInstallScript;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.Migrator_XdtTransformInPackage;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.MisplacedInitScriptWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.MisplacedTransformFileWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.MissingReadmeInformation;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.NoRefOrLibFolderInPackage;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.PlaceholderFileInPackageWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.ReferencesInNuspecAndRefFilesDontMatchWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.ReferencesInNuspecAndRefFilesDontMatchWarningAddToNuspecListItemFormat;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.ReferencesInNuspecAndRefFilesDontMatchWarningAddToNuspecNoTfmListItemFormat;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.ReferencesInNuspecAndRefFilesDontMatchWarningAddToRefListItemFormat;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.ResourceManager;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.ScriptOutsideToolsWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.UnrecognizedLicenseIdentifier;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.UnrecognizedScriptWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.UnspecifiedDependencyVersionWarning;
            _ = global::NuGet.Packaging.Rules.AnalysisResources.WinRTObsoleteWarning;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_DefaultManifestValuesRule()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.DefaultManifestValuesRule));
        try
        {
            _ = new global::NuGet.Packaging.Rules.DefaultManifestValuesRule(Get<string>());
            global::NuGet.Packaging.Rules.DefaultManifestValuesRule instance = new global::NuGet.Packaging.Rules.DefaultManifestValuesRule(Get<string>());
            _ = instance.MessageFormat;
            _ = instance.Validate(Get<global::NuGet.Packaging.PackageArchiveReader>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_IconUrlDeprecationWarning()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.IconUrlDeprecationWarning));
        try
        {
            _ = new global::NuGet.Packaging.Rules.IconUrlDeprecationWarning(Get<string>());
            global::NuGet.Packaging.Rules.IconUrlDeprecationWarning instance = new global::NuGet.Packaging.Rules.IconUrlDeprecationWarning(Get<string>());
            _ = instance.MessageFormat;
            _ = instance.Validate(Get<global::NuGet.Packaging.PackageArchiveReader>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_IPackageRule()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.IPackageRule));
        try
        {
            global::NuGet.Packaging.Rules.IPackageRule instance = Get<global::NuGet.Packaging.Rules.IPackageRule>();
            _ = instance.MessageFormat;
            _ = instance.Validate(Get<global::NuGet.Packaging.PackageArchiveReader>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_LicenseUrlDeprecationWarning()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.LicenseUrlDeprecationWarning));
        try
        {
            _ = new global::NuGet.Packaging.Rules.LicenseUrlDeprecationWarning(Get<string>());
            global::NuGet.Packaging.Rules.LicenseUrlDeprecationWarning instance = new global::NuGet.Packaging.Rules.LicenseUrlDeprecationWarning(Get<string>());
            _ = instance.MessageFormat;
            _ = instance.Validate(Get<global::NuGet.Packaging.PackageArchiveReader>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_PathTooLongRule()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.PathTooLongRule));
        try
        {
            _ = new global::NuGet.Packaging.Rules.PathTooLongRule(Get<string>());
            global::NuGet.Packaging.Rules.PathTooLongRule instance = new global::NuGet.Packaging.Rules.PathTooLongRule(Get<string>());
            _ = instance.MessageFormat;
            _ = instance.Validate(Get<global::NuGet.Packaging.PackageArchiveReader>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_RuleSet()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.RuleSet));
        try
        {
            _ = global::NuGet.Packaging.Rules.RuleSet.PackageCreationRuleSet;
            _ = global::NuGet.Packaging.Rules.RuleSet.PackagesConfigToPackageReferenceMigrationRuleSet;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Rules_UnspecifiedDependencyVersionRule()
    {
        Touch(typeof(global::NuGet.Packaging.Rules.UnspecifiedDependencyVersionRule));
        try
        {
            _ = new global::NuGet.Packaging.Rules.UnspecifiedDependencyVersionRule(Get<string>());
            global::NuGet.Packaging.Rules.UnspecifiedDependencyVersionRule instance = new global::NuGet.Packaging.Rules.UnspecifiedDependencyVersionRule(Get<string>());
            _ = instance.MessageFormat;
            _ = instance.Validate(Get<global::NuGet.Packaging.PackageArchiveReader>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Sha512HashFunction()
    {
        Touch(typeof(global::NuGet.Packaging.Sha512HashFunction));
        try
        {
            _ = new global::NuGet.Packaging.Sha512HashFunction();
            global::NuGet.Packaging.Sha512HashFunction instance = new global::NuGet.Packaging.Sha512HashFunction();
            instance.Dispose();
            _ = instance.GetHash();
            _ = instance.GetHashBytes();
            instance.Update(Get<byte[]>(), Get<int>(), Get<int>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Accuracy()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Accuracy));
        try
        {
            global::NuGet.Packaging.Signing.Accuracy instance = Get<global::NuGet.Packaging.Signing.Accuracy>();
            _ = instance.Microseconds;
            _ = instance.Milliseconds;
            _ = instance.Seconds;
            _ = instance.GetTotalMicroseconds();
            _ = global::NuGet.Packaging.Signing.Accuracy.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_AlgorithmIdentifier()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.AlgorithmIdentifier));
        try
        {
            global::NuGet.Packaging.Signing.AlgorithmIdentifier instance = Get<global::NuGet.Packaging.Signing.AlgorithmIdentifier>();
            _ = instance.Algorithm;
            _ = global::NuGet.Packaging.Signing.AlgorithmIdentifier.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_AllowListVerificationProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.AllowListVerificationProvider));
        try
        {
            _ = new global::NuGet.Packaging.Signing.AllowListVerificationProvider(Get<global::System.Collections.Generic.IReadOnlyCollection<global::NuGet.Packaging.Signing.VerificationAllowListEntry>>(), Get<bool>(), Get<string>(), Get<string>());
            global::NuGet.Packaging.Signing.AllowListVerificationProvider instance = new global::NuGet.Packaging.Signing.AllowListVerificationProvider(Get<global::System.Collections.Generic.IReadOnlyCollection<global::NuGet.Packaging.Signing.VerificationAllowListEntry>>(), Get<bool>(), Get<string>(), Get<string>());
            _ = instance.GetTrustResultAsync(Get<global::NuGet.Packaging.Signing.ISignedPackageReader>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_AttributeUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.AttributeUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.AttributeUtility.CreateCommitmentTypeIndication(Get<global::NuGet.Packaging.Signing.SignatureType>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.CreateNuGetPackageOwners(Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.CreateNuGetV3ServiceIndexUrl(Get<global::System.Uri>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.CreateSigningCertificateV2(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.GetAttribute(Get<global::System.Security.Cryptography.CryptographicAttributeObjectCollection>(), Get<string>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.GetAttributes(Get<global::System.Security.Cryptography.CryptographicAttributeObjectCollection>(), Get<string>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.GetNuGetPackageOwners(Get<global::System.Security.Cryptography.CryptographicAttributeObjectCollection>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.GetNuGetV3ServiceIndexUrl(Get<global::System.Security.Cryptography.CryptographicAttributeObjectCollection>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.GetSignatureType(Get<global::System.Security.Cryptography.CryptographicAttributeObjectCollection>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.GetSignatureType(Get<string>());
            _ = global::NuGet.Packaging.Signing.AttributeUtility.GetSignatureTypeOid(Get<global::NuGet.Packaging.Signing.SignatureType>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_AuthorPrimarySignature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.AuthorPrimarySignature));
        try
        {
            _ = new global::NuGet.Packaging.Signing.AuthorPrimarySignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
            global::NuGet.Packaging.Signing.AuthorPrimarySignature instance = new global::NuGet.Packaging.Signing.AuthorPrimarySignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
            _ = instance.FriendlyName;
            _ = instance.Verify(Get<global::NuGet.Packaging.Signing.Timestamp>(), Get<global::NuGet.Packaging.Signing.SignatureVerifySettings>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_AuthorSignPackageRequest()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.AuthorSignPackageRequest));
        try
        {
            _ = new global::NuGet.Packaging.Signing.AuthorSignPackageRequest(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = new global::NuGet.Packaging.Signing.AuthorSignPackageRequest(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::NuGet.Common.HashAlgorithmName>());
            global::NuGet.Packaging.Signing.AuthorSignPackageRequest instance = new global::NuGet.Packaging.Signing.AuthorSignPackageRequest(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = instance.SignatureType;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_CentralDirectoryHeaderMetadata()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.CentralDirectoryHeaderMetadata));
        try
        {
            _ = new global::NuGet.Packaging.Signing.CentralDirectoryHeaderMetadata();
            global::NuGet.Packaging.Signing.CentralDirectoryHeaderMetadata instance = new global::NuGet.Packaging.Signing.CentralDirectoryHeaderMetadata();
            _ = instance.ChangeInOffset;
            instance.ChangeInOffset = Get<long>();
            _ = instance.FileEntryTotalSize;
            instance.FileEntryTotalSize = Get<long>();
            _ = instance.HeaderSize;
            instance.HeaderSize = Get<long>();
            _ = instance.IndexInHeaders;
            instance.IndexInHeaders = Get<int>();
            _ = instance.IsPackageSignatureFile;
            instance.IsPackageSignatureFile = Get<bool>();
            _ = instance.OffsetToLocalFileHeader;
            instance.OffsetToLocalFileHeader = Get<long>();
            _ = instance.Position;
            instance.Position = Get<long>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_CertificateChainUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.CertificateChainUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.CertificateChainUtility.GetCertificateChain(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>(), Get<global::NuGet.Common.ILogger>(), Get<global::NuGet.Packaging.Signing.CertificateType>(), Get<bool>());
            _ = global::NuGet.Packaging.Signing.CertificateChainUtility.GetCertificateChain(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>(), Get<global::NuGet.Common.ILogger>(), Get<global::NuGet.Packaging.Signing.CertificateType>());
            _ = global::NuGet.Packaging.Signing.CertificateChainUtility.GetCertificateChain(Get<global::System.Security.Cryptography.X509Certificates.X509Chain>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_CertificateHashAllowListEntry()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.CertificateHashAllowListEntry));
        try
        {
            _ = new global::NuGet.Packaging.Signing.CertificateHashAllowListEntry(Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>(), Get<string>(), Get<global::NuGet.Common.HashAlgorithmName>());
            global::NuGet.Packaging.Signing.CertificateHashAllowListEntry instance = new global::NuGet.Packaging.Signing.CertificateHashAllowListEntry(Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>(), Get<string>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = instance.Fingerprint;
            _ = instance.FingerprintAlgorithm;
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_CertificateType()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.CertificateType));
        try
        {
            _ = global::NuGet.Packaging.Signing.CertificateType.Signature;
            _ = global::NuGet.Packaging.Signing.CertificateType.Timestamp;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_CertificateUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.CertificateUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.CertificateUtility.GetHash(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.GetHashString(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.GetRawDataForCollection(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.HasExtendedKeyUsage(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<string>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.HasLifetimeSigningEku(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.IsCertificatePublicKeyValid(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.IsCertificateValidityPeriodInTheFuture(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.IsDateInsideValidityPeriod(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::System.DateTimeOffset>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.IsSelfIssued(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.IsSignatureAlgorithmSupported(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.IsValidForPurposeFast(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<string>());
            global::NuGet.Common.HashAlgorithmName arg1 = Get<global::NuGet.Common.HashAlgorithmName>();
            _ = global::NuGet.Packaging.Signing.CertificateUtility.TryDeduceHashAlgorithm(Get<string>(), out arg1);
            _ = global::NuGet.Packaging.Signing.CertificateUtility.X509Certificate2CollectionToString(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.X509Certificate2ToString(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = global::NuGet.Packaging.Signing.CertificateUtility.X509ChainToString(Get<global::System.Security.Cryptography.X509Certificates.X509Chain>(), Get<global::NuGet.Common.HashAlgorithmName>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ClientPolicyContext()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ClientPolicyContext));
        try
        {
            global::NuGet.Packaging.Signing.ClientPolicyContext instance = Get<global::NuGet.Packaging.Signing.ClientPolicyContext>();
            _ = instance.AllowList;
            _ = instance.Policy;
            _ = instance.VerifierSettings;
            _ = global::NuGet.Packaging.Signing.ClientPolicyContext.GetClientPolicy(Get<global::NuGet.Configuration.ISettings>(), Get<global::NuGet.Common.ILogger>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_CommitmentTypeIndication()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.CommitmentTypeIndication));
        try
        {
            global::NuGet.Packaging.Signing.CommitmentTypeIndication instance = Get<global::NuGet.Packaging.Signing.CommitmentTypeIndication>();
            _ = instance.CommitmentTypeId;
            _ = instance.Qualifiers;
            _ = global::NuGet.Packaging.Signing.CommitmentTypeIndication.Create(Get<global::System.Security.Cryptography.Oid>());
            _ = global::NuGet.Packaging.Signing.CommitmentTypeIndication.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_CommitmentTypeQualifier()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.CommitmentTypeQualifier));
        try
        {
            global::NuGet.Packaging.Signing.CommitmentTypeQualifier instance = Get<global::NuGet.Packaging.Signing.CommitmentTypeQualifier>();
            _ = instance.CommitmentTypeIdentifier;
            _ = instance.Qualifier;
            _ = global::NuGet.Packaging.Signing.CommitmentTypeQualifier.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Crc32()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Crc32));
        try
        {
            _ = global::NuGet.Packaging.Signing.Crc32.CalculateCrc(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_DerEncoding_DerGeneralizedTime()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.DerEncoding.DerGeneralizedTime));
        try
        {
            global::NuGet.Packaging.Signing.DerEncoding.DerGeneralizedTime instance = Get<global::NuGet.Packaging.Signing.DerEncoding.DerGeneralizedTime>();
            _ = instance.DateTime;
            _ = global::NuGet.Packaging.Signing.DerEncoding.DerGeneralizedTime.Read(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_EssCertId()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.EssCertId));
        try
        {
            global::NuGet.Packaging.Signing.EssCertId instance = Get<global::NuGet.Packaging.Signing.EssCertId>();
            _ = instance.CertificateHash;
            _ = instance.IssuerSerial;
            _ = global::NuGet.Packaging.Signing.EssCertId.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_EssCertIdV2()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.EssCertIdV2));
        try
        {
            global::NuGet.Packaging.Signing.EssCertIdV2 instance = Get<global::NuGet.Packaging.Signing.EssCertIdV2>();
            _ = instance.CertificateHash;
            _ = instance.HashAlgorithm;
            _ = instance.IssuerSerial;
            _ = global::NuGet.Packaging.Signing.EssCertIdV2.Create(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = global::NuGet.Packaging.Signing.EssCertIdV2.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Extension()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Extension));
        try
        {
            global::NuGet.Packaging.Signing.Extension instance = Get<global::NuGet.Packaging.Signing.Extension>();
            _ = instance.Critical;
            _ = instance.Id;
            _ = instance.Value;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Extensions()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Extensions));
        try
        {
            global::NuGet.Packaging.Signing.Extensions instance = Get<global::NuGet.Packaging.Signing.Extensions>();
            _ = instance.ExtensionsList;
            _ = global::NuGet.Packaging.Signing.Extensions.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_GeneralName()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.GeneralName));
        try
        {
            global::NuGet.Packaging.Signing.GeneralName instance = Get<global::NuGet.Packaging.Signing.GeneralName>();
            _ = instance.DirectoryName;
            _ = global::NuGet.Packaging.Signing.GeneralName.Create(Get<global::System.Security.Cryptography.X509Certificates.X500DistinguishedName>());
            _ = global::NuGet.Packaging.Signing.GeneralName.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_IntegrityVerificationProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.IntegrityVerificationProvider));
        try
        {
            _ = new global::NuGet.Packaging.Signing.IntegrityVerificationProvider();
            global::NuGet.Packaging.Signing.IntegrityVerificationProvider instance = new global::NuGet.Packaging.Signing.IntegrityVerificationProvider();
            _ = instance.GetTrustResultAsync(Get<global::NuGet.Packaging.Signing.ISignedPackageReader>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_InvalidSignaturePackageVerificationResult()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.InvalidSignaturePackageVerificationResult));
        try
        {
            _ = new global::NuGet.Packaging.Signing.InvalidSignaturePackageVerificationResult(Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_IPackageSignatureVerifier()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.IPackageSignatureVerifier));
        try
        {
            global::NuGet.Packaging.Signing.IPackageSignatureVerifier instance = Get<global::NuGet.Packaging.Signing.IPackageSignatureVerifier>();
            _ = instance.VerifySignaturesAsync(Get<global::NuGet.Packaging.Signing.ISignedPackageReader>(), Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>(), Get<global::System.Threading.CancellationToken>(), Get<global::System.Guid>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_IRepositorySignature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.IRepositorySignature));
        try
        {
            global::NuGet.Packaging.Signing.IRepositorySignature instance = Get<global::NuGet.Packaging.Signing.IRepositorySignature>();
            _ = instance.PackageOwners;
            _ = instance.V3ServiceIndexUrl;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ISignature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ISignature));
        try
        {
            global::NuGet.Packaging.Signing.ISignature instance = Get<global::NuGet.Packaging.Signing.ISignature>();
            _ = instance.SignerInfo;
            _ = instance.Type;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ISignatureProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ISignatureProvider));
        try
        {
            global::NuGet.Packaging.Signing.ISignatureProvider instance = Get<global::NuGet.Packaging.Signing.ISignatureProvider>();
            _ = instance.CreatePrimarySignatureAsync(Get<global::NuGet.Packaging.Signing.SignPackageRequest>(), Get<global::NuGet.Packaging.Signing.SignatureContent>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.CreateRepositoryCountersignatureAsync(Get<global::NuGet.Packaging.Signing.RepositorySignPackageRequest>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ISignatureVerificationProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ISignatureVerificationProvider));
        try
        {
            global::NuGet.Packaging.Signing.ISignatureVerificationProvider instance = Get<global::NuGet.Packaging.Signing.ISignatureVerificationProvider>();
            _ = instance.GetTrustResultAsync(Get<global::NuGet.Packaging.Signing.ISignedPackageReader>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ISignedPackage()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ISignedPackage));
        try
        {
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ISignedPackageReader()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ISignedPackageReader));
        try
        {
            global::NuGet.Packaging.Signing.ISignedPackageReader instance = Get<global::NuGet.Packaging.Signing.ISignedPackageReader>();
            _ = instance.CanVerifySignedPackages(Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>());
            _ = instance.GetArchiveHashAsync(Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.GetContentHash(Get<global::System.Threading.CancellationToken>(), Get<global::System.Func<string>>());
            _ = instance.GetPrimarySignatureAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.IsSignedAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.ValidateIntegrityAsync(Get<global::NuGet.Packaging.Signing.SignatureContent>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ISignedPackageWriter()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ISignedPackageWriter));
        try
        {
            global::NuGet.Packaging.Signing.ISignedPackageWriter instance = Get<global::NuGet.Packaging.Signing.ISignedPackageWriter>();
            _ = instance.AddSignatureAsync(Get<global::System.IO.Stream>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.IsZip64Async(Get<global::System.Threading.CancellationToken>());
            _ = instance.RemoveSignatureAsync(Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_IssuerSerial()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.IssuerSerial));
        try
        {
            global::NuGet.Packaging.Signing.IssuerSerial instance = Get<global::NuGet.Packaging.Signing.IssuerSerial>();
            _ = instance.GeneralNames;
            _ = instance.SerialNumber;
            _ = global::NuGet.Packaging.Signing.IssuerSerial.Create(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>());
            _ = global::NuGet.Packaging.Signing.IssuerSerial.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ITimestampProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ITimestampProvider));
        try
        {
            global::NuGet.Packaging.Signing.ITimestampProvider instance = Get<global::NuGet.Packaging.Signing.ITimestampProvider>();
            _ = instance.TimestampSignatureAsync(Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.TimestampRequest>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ITrustedSignersProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ITrustedSignersProvider));
        try
        {
            global::NuGet.Packaging.Signing.ITrustedSignersProvider instance = Get<global::NuGet.Packaging.Signing.ITrustedSignersProvider>();
            instance.AddOrUpdateTrustedSigner(Get<global::NuGet.Configuration.TrustedSignerItem>());
            _ = instance.GetTrustedSigners();
            instance.Remove(Get<global::System.Collections.Generic.IReadOnlyList<global::NuGet.Configuration.TrustedSignerItem>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_IX509CertificateChain()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.IX509CertificateChain));
        try
        {
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_KeyPairFileReader()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.KeyPairFileReader));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_KeyPairFileReader(Get<global::System.IO.Stream>(), Get<global::System.Text.Encoding>());
            Stub_NuGet_Packaging_Signing_KeyPairFileReader instance = new Stub_NuGet_Packaging_Signing_KeyPairFileReader(Get<global::System.IO.Stream>(), Get<global::System.Text.Encoding>());
            instance.Dispose();
            instance.ExposeMethod_0(Get<bool>());
            _ = instance.ReadSection();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_KeyPairFileUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.KeyPairFileUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.KeyPairFileUtility.GetValueOrThrow(Get<global::System.Collections.Generic.Dictionary<string, string>>(), Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_KeyPairFileWriter()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.KeyPairFileWriter));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_KeyPairFileWriter(Get<global::System.IO.Stream>(), Get<global::System.Text.Encoding>(), Get<bool>());
            Stub_NuGet_Packaging_Signing_KeyPairFileWriter instance = new Stub_NuGet_Packaging_Signing_KeyPairFileWriter(Get<global::System.IO.Stream>(), Get<global::System.Text.Encoding>(), Get<bool>());
            instance.Dispose();
            instance.ExposeMethod_0(Get<bool>());
            instance.WritePair(Get<string>(), Get<string>());
            instance.WriteSectionBreak();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_MessageImprint()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.MessageImprint));
        try
        {
            global::NuGet.Packaging.Signing.MessageImprint instance = Get<global::NuGet.Packaging.Signing.MessageImprint>();
            _ = instance.HashAlgorithm;
            _ = instance.HashedMessage;
            _ = global::NuGet.Packaging.Signing.MessageImprint.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_NuGetPackageOwners()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.NuGetPackageOwners));
        try
        {
            _ = new global::NuGet.Packaging.Signing.NuGetPackageOwners(Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            global::NuGet.Packaging.Signing.NuGetPackageOwners instance = new global::NuGet.Packaging.Signing.NuGetPackageOwners(Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            _ = instance.PackageOwners;
            _ = instance.Encode();
            _ = global::NuGet.Packaging.Signing.NuGetPackageOwners.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_NuGetV3ServiceIndexUrl()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.NuGetV3ServiceIndexUrl));
        try
        {
            _ = new global::NuGet.Packaging.Signing.NuGetV3ServiceIndexUrl(Get<global::System.Uri>());
            global::NuGet.Packaging.Signing.NuGetV3ServiceIndexUrl instance = new global::NuGet.Packaging.Signing.NuGetV3ServiceIndexUrl(Get<global::System.Uri>());
            _ = instance.V3ServiceIndexUrl;
            _ = instance.Encode();
            _ = global::NuGet.Packaging.Signing.NuGetV3ServiceIndexUrl.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Oids()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Oids));
        try
        {
            _ = global::NuGet.Packaging.Signing.Oids.AnyPolicy;
            _ = global::NuGet.Packaging.Signing.Oids.AuthorityKeyIdentifier;
            _ = global::NuGet.Packaging.Signing.Oids.BaselineTimestampPolicy;
            _ = global::NuGet.Packaging.Signing.Oids.CodeSigningEku;
            _ = global::NuGet.Packaging.Signing.Oids.CommitmentTypeIdentifierProofOfOrigin;
            _ = global::NuGet.Packaging.Signing.Oids.CommitmentTypeIdentifierProofOfReceipt;
            _ = global::NuGet.Packaging.Signing.Oids.CommitmentTypeIndication;
            _ = global::NuGet.Packaging.Signing.Oids.Countersignature;
            _ = global::NuGet.Packaging.Signing.Oids.EnhancedKeyUsage;
            _ = global::NuGet.Packaging.Signing.Oids.IdQtCps;
            _ = global::NuGet.Packaging.Signing.Oids.IdQtUnotice;
            _ = global::NuGet.Packaging.Signing.Oids.LifetimeSigningEku;
            _ = global::NuGet.Packaging.Signing.Oids.NuGetPackageOwners;
            _ = global::NuGet.Packaging.Signing.Oids.NuGetV3ServiceIndexUrl;
            _ = global::NuGet.Packaging.Signing.Oids.Pkcs7Data;
            _ = global::NuGet.Packaging.Signing.Oids.Sha1;
            _ = global::NuGet.Packaging.Signing.Oids.Sha256;
            _ = global::NuGet.Packaging.Signing.Oids.Sha256WithRSAEncryption;
            _ = global::NuGet.Packaging.Signing.Oids.Sha384;
            _ = global::NuGet.Packaging.Signing.Oids.Sha384WithRSAEncryption;
            _ = global::NuGet.Packaging.Signing.Oids.Sha512;
            _ = global::NuGet.Packaging.Signing.Oids.Sha512WithRSAEncryption;
            _ = global::NuGet.Packaging.Signing.Oids.SignatureTimeStampTokenAttribute;
            _ = global::NuGet.Packaging.Signing.Oids.SigningCertificate;
            _ = global::NuGet.Packaging.Signing.Oids.SigningCertificateV2;
            _ = global::NuGet.Packaging.Signing.Oids.SigningTime;
            _ = global::NuGet.Packaging.Signing.Oids.SubjectKeyIdentifier;
            _ = global::NuGet.Packaging.Signing.Oids.TimeStampingEku;
            _ = global::NuGet.Packaging.Signing.Oids.TSTInfoContentType;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_PackageSignatureVerifier()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.PackageSignatureVerifier));
        try
        {
            _ = new global::NuGet.Packaging.Signing.PackageSignatureVerifier(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.ISignatureVerificationProvider>>());
            global::NuGet.Packaging.Signing.PackageSignatureVerifier instance = new global::NuGet.Packaging.Signing.PackageSignatureVerifier(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.ISignatureVerificationProvider>>());
            _ = instance.VerifySignaturesAsync(Get<global::NuGet.Packaging.Signing.ISignedPackageReader>(), Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>(), Get<global::System.Threading.CancellationToken>(), Get<global::System.Guid>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_PackageVerificationResult()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.PackageVerificationResult));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_PackageVerificationResult(Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            Stub_NuGet_Packaging_Signing_PackageVerificationResult instance = new Stub_NuGet_Packaging_Signing_PackageVerificationResult(Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            _ = instance.Issues;
            _ = instance.Trust;
            _ = instance.GetErrorIssues();
            _ = instance.GetWarningIssues();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_PolicyInformation()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.PolicyInformation));
        try
        {
            global::NuGet.Packaging.Signing.PolicyInformation instance = Get<global::NuGet.Packaging.Signing.PolicyInformation>();
            _ = instance.PolicyIdentifier;
            _ = instance.PolicyQualifiers;
            _ = global::NuGet.Packaging.Signing.PolicyInformation.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_PolicyQualifierInfo()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.PolicyQualifierInfo));
        try
        {
            global::NuGet.Packaging.Signing.PolicyQualifierInfo instance = Get<global::NuGet.Packaging.Signing.PolicyQualifierInfo>();
            _ = instance.PolicyQualifierId;
            _ = instance.Qualifier;
            _ = global::NuGet.Packaging.Signing.PolicyQualifierInfo.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_PrimarySignature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.PrimarySignature));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_PrimarySignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>(), Get<global::NuGet.Packaging.Signing.SignatureType>());
            Stub_NuGet_Packaging_Signing_PrimarySignature instance = new Stub_NuGet_Packaging_Signing_PrimarySignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>(), Get<global::NuGet.Packaging.Signing.SignatureType>());
            _ = instance.FriendlyName;
            _ = instance.SignatureContent;
            _ = instance.SignedCms;
            _ = instance.GetBytes();
            _ = instance.GetSignatureValue();
            _ = global::NuGet.Packaging.Signing.PrimarySignature.Load(Get<byte[]>());
            _ = global::NuGet.Packaging.Signing.PrimarySignature.Load(Get<global::System.IO.Stream>());
            _ = global::NuGet.Packaging.Signing.PrimarySignature.Load(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
            instance.Save(Get<global::System.IO.Stream>());
            Stub_NuGet_Packaging_Signing_PrimarySignature.ExposeMethod_0();
            instance.ExposeMethod_1();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_PrimarySignatureFactory()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.PrimarySignatureFactory));
        try
        {
            _ = global::NuGet.Packaging.Signing.PrimarySignatureFactory.CreateSignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_ReadOnlyBufferedStream()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.ReadOnlyBufferedStream));
        try
        {
            _ = new global::NuGet.Packaging.Signing.ReadOnlyBufferedStream(Get<global::System.IO.Stream>(), Get<bool>());
            _ = new global::NuGet.Packaging.Signing.ReadOnlyBufferedStream(Get<global::System.IO.Stream>(), Get<bool>(), Get<int>());
            global::NuGet.Packaging.Signing.ReadOnlyBufferedStream instance = new global::NuGet.Packaging.Signing.ReadOnlyBufferedStream(Get<global::System.IO.Stream>(), Get<bool>());
            _ = instance.CanRead;
            _ = instance.CanSeek;
            _ = instance.CanTimeout;
            _ = instance.CanWrite;
            _ = instance.Length;
            _ = instance.Position;
            instance.Position = Get<long>();
            _ = instance.ReadTimeout;
            instance.ReadTimeout = Get<int>();
            _ = instance.WriteTimeout;
            instance.WriteTimeout = Get<int>();
            _ = instance.CopyToAsync(Get<global::System.IO.Stream>(), Get<int>(), Get<global::System.Threading.CancellationToken>());
            CallProtectedViaReflection(instance, "Dispose", Get<bool>());
            instance.Flush();
            _ = instance.FlushAsync(Get<global::System.Threading.CancellationToken>());
            _ = instance.Read(Get<byte[]>(), Get<int>(), Get<int>());
            _ = instance.ReadByte();
            _ = instance.Seek(Get<long>(), Get<global::System.IO.SeekOrigin>());
            instance.SetLength(Get<long>());
            instance.Write(Get<byte[]>(), Get<int>(), Get<int>());
            _ = instance.WriteAsync(Get<byte[]>(), Get<int>(), Get<int>(), Get<global::System.Threading.CancellationToken>());
            instance.WriteByte(Get<byte>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_RepositoryCountersignature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.RepositoryCountersignature));
        try
        {
            global::NuGet.Packaging.Signing.RepositoryCountersignature instance = Get<global::NuGet.Packaging.Signing.RepositoryCountersignature>();
            _ = instance.FriendlyName;
            _ = instance.PackageOwners;
            _ = instance.V3ServiceIndexUrl;
            _ = global::NuGet.Packaging.Signing.RepositoryCountersignature.GetRepositoryCountersignature(Get<global::NuGet.Packaging.Signing.PrimarySignature>());
            _ = instance.GetSignatureValue();
            CallProtectedViaReflection(instance, "ThrowForInvalidSignature");
            _ = instance.Verify(Get<global::NuGet.Packaging.Signing.Timestamp>(), Get<global::NuGet.Packaging.Signing.SignatureVerifySettings>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_RepositoryPrimarySignature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.RepositoryPrimarySignature));
        try
        {
            _ = new global::NuGet.Packaging.Signing.RepositoryPrimarySignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
            global::NuGet.Packaging.Signing.RepositoryPrimarySignature instance = new global::NuGet.Packaging.Signing.RepositoryPrimarySignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
            _ = instance.FriendlyName;
            _ = instance.PackageOwners;
            _ = instance.V3ServiceIndexUrl;
            _ = instance.Verify(Get<global::NuGet.Packaging.Signing.Timestamp>(), Get<global::NuGet.Packaging.Signing.SignatureVerifySettings>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_RepositorySignatureInfoUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.RepositorySignatureInfoUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.RepositorySignatureInfoUtility.GetRepositoryAllowList(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.IRepositoryCertificateInfo>>());
            _ = global::NuGet.Packaging.Signing.RepositorySignatureInfoUtility.GetSignedPackageVerifierSettings(Get<global::NuGet.Packaging.RepositorySignatureInfo>(), Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_RepositorySignPackageRequest()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.RepositorySignPackageRequest));
        try
        {
            _ = new global::NuGet.Packaging.Signing.RepositorySignPackageRequest(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Uri>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            global::NuGet.Packaging.Signing.RepositorySignPackageRequest instance = new global::NuGet.Packaging.Signing.RepositorySignPackageRequest(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Uri>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            _ = instance.PackageOwners;
            _ = instance.SignatureType;
            _ = instance.V3ServiceIndexUrl;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Rfc3161TimestampProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Rfc3161TimestampProvider));
        try
        {
            _ = new global::NuGet.Packaging.Signing.Rfc3161TimestampProvider(Get<global::System.Uri>());
            global::NuGet.Packaging.Signing.Rfc3161TimestampProvider instance = new global::NuGet.Packaging.Signing.Rfc3161TimestampProvider(Get<global::System.Uri>());
            _ = instance.TimestampSignatureAsync(Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.TimestampRequest>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Rfc3161TimestampTokenInfo()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Rfc3161TimestampTokenInfo));
        try
        {
            _ = new global::NuGet.Packaging.Signing.Rfc3161TimestampTokenInfo();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Signature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Signature));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_Signature(Get<global::System.Security.Cryptography.Pkcs.SignerInfo>(), Get<global::NuGet.Packaging.Signing.SignatureType>());
            Stub_NuGet_Packaging_Signing_Signature instance = new Stub_NuGet_Packaging_Signing_Signature(Get<global::System.Security.Cryptography.Pkcs.SignerInfo>(), Get<global::NuGet.Packaging.Signing.SignatureType>());
            _ = instance.FriendlyName;
            _ = instance.SignerInfo;
            _ = instance.Timestamps;
            _ = instance.Type;
            _ = instance.GetSignatureValue();
            _ = instance.GetSigningCertificateFingerprint(Get<global::NuGet.Common.HashAlgorithmName>());
            instance.ExposeMethod_0();
            _ = instance.Verify(Get<global::NuGet.Packaging.Signing.Timestamp>(), Get<global::NuGet.Packaging.Signing.SignatureVerifySettings>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2Collection>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureContent()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureContent));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignatureContent(Get<global::NuGet.Packaging.Signing.SigningSpecifications>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<string>());
            global::NuGet.Packaging.Signing.SignatureContent instance = new global::NuGet.Packaging.Signing.SignatureContent(Get<global::NuGet.Packaging.Signing.SigningSpecifications>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<string>());
            _ = instance.HashAlgorithm;
            _ = instance.HashValue;
            _ = instance.GetBytes();
            _ = global::NuGet.Packaging.Signing.SignatureContent.Load(Get<byte[]>(), Get<global::NuGet.Packaging.Signing.SigningSpecifications>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureException()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureException));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignatureException(Get<string>());
            _ = new global::NuGet.Packaging.Signing.SignatureException(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>());
            _ = new global::NuGet.Packaging.Signing.SignatureException(Get<global::System.Collections.Generic.IReadOnlyList<global::NuGet.Packaging.Signing.PackageVerificationResult>>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = new global::NuGet.Packaging.Signing.SignatureException(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>(), Get<global::NuGet.Packaging.Core.PackageIdentity>());
            _ = new global::NuGet.Packaging.Signing.SignatureException(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>(), Get<global::System.Exception>());
            global::NuGet.Packaging.Signing.SignatureException instance = new global::NuGet.Packaging.Signing.SignatureException(Get<string>());
            _ = instance.Code;
            _ = instance.PackageIdentity;
            _ = instance.Results;
            _ = instance.VerifyDuration;
            instance.VerifyDuration = Get<global::System.TimeSpan>();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureLog()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureLog));
        try
        {
            global::NuGet.Packaging.Signing.SignatureLog instance = Get<global::NuGet.Packaging.Signing.SignatureLog>();
            _ = instance.Code;
            instance.Code = Get<global::NuGet.Common.NuGetLogCode>();
            _ = instance.Level;
            instance.Level = Get<global::NuGet.Common.LogLevel>();
            _ = instance.LibraryId;
            instance.LibraryId = Get<string>();
            _ = instance.Message;
            instance.Message = Get<string>();
            _ = instance.ProjectPath;
            instance.ProjectPath = Get<string>();
            _ = instance.Time;
            instance.Time = Get<global::System.DateTimeOffset>();
            _ = instance.WarningLevel;
            instance.WarningLevel = Get<global::NuGet.Common.WarningLevel>();
            _ = instance.AsRestoreLogMessage();
            _ = global::NuGet.Packaging.Signing.SignatureLog.DebugLog(Get<string>());
            _ = global::NuGet.Packaging.Signing.SignatureLog.DetailedLog(Get<string>());
            _ = instance.Equals(Get<global::NuGet.Packaging.Signing.SignatureLog>());
            _ = global::NuGet.Packaging.Signing.SignatureLog.Error(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>());
            _ = global::NuGet.Packaging.Signing.SignatureLog.InformationLog(Get<string>());
            _ = global::NuGet.Packaging.Signing.SignatureLog.Issue(Get<bool>(), Get<global::NuGet.Common.NuGetLogCode>(), Get<string>());
            _ = global::NuGet.Packaging.Signing.SignatureLog.MinimalLog(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignaturePlacement()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignaturePlacement));
        try
        {
            _ = global::NuGet.Packaging.Signing.SignaturePlacement.Any;
            _ = global::NuGet.Packaging.Signing.SignaturePlacement.Countersignature;
            _ = global::NuGet.Packaging.Signing.SignaturePlacement.PrimarySignature;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureTrustAndValidityVerificationProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureTrustAndValidityVerificationProvider));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignatureTrustAndValidityVerificationProvider(Get<global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, global::NuGet.Common.HashAlgorithmName>>>());
            global::NuGet.Packaging.Signing.SignatureTrustAndValidityVerificationProvider instance = new global::NuGet.Packaging.Signing.SignatureTrustAndValidityVerificationProvider(Get<global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, global::NuGet.Common.HashAlgorithmName>>>());
            _ = instance.GetTrustResultAsync(Get<global::NuGet.Packaging.Signing.ISignedPackageReader>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.SignedPackageVerifierSettings>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureType()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureType));
        try
        {
            _ = global::NuGet.Packaging.Signing.SignatureType.Author;
            _ = global::NuGet.Packaging.Signing.SignatureType.Repository;
            _ = global::NuGet.Packaging.Signing.SignatureType.Unknown;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.SignatureUtility.GetCertificateChain(Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.RepositoryCountersignature>());
            _ = global::NuGet.Packaging.Signing.SignatureUtility.GetCertificateChain(Get<global::NuGet.Packaging.Signing.PrimarySignature>());
            _ = global::NuGet.Packaging.Signing.SignatureUtility.GetTimestampCertificateChain(Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Packaging.Signing.RepositoryCountersignature>());
            _ = global::NuGet.Packaging.Signing.SignatureUtility.GetTimestampCertificateChain(Get<global::NuGet.Packaging.Signing.PrimarySignature>());
            _ = global::NuGet.Packaging.Signing.SignatureUtility.HasRepositoryCountersignature(Get<global::NuGet.Packaging.Signing.PrimarySignature>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureVerificationBehavior()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureVerificationBehavior));
        try
        {
            _ = global::NuGet.Packaging.Signing.SignatureVerificationBehavior.Always;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationBehavior.IfExists;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationBehavior.IfExistsAndIsNecessary;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationBehavior.Never;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureVerificationStatus()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureVerificationStatus));
        try
        {
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatus.Disallowed;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatus.Suspect;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatus.Unknown;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatus.Valid;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureVerificationStatusFlags()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags));
        try
        {
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.CertificateExpired;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.CertificatePublicKeyInvalid;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.CertificateRevoked;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.CertificateValidityInTheFuture;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.ChainBuildingFailure;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.GeneralizedTimeOutsideValidity;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.HashAlgorithmUnsupported;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.HasLifetimeSigningEku;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.Illegal;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.IntegrityCheckFailed;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.MessageImprintUnsupportedAlgorithm;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.MultipleSignatures;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.MultipleTimestamps;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.NoCertificate;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.NoErrors;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.NoSignature;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.NoValidTimestamp;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.SignatureAlgorithmUnsupported;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.SignatureCheckFailed;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.Suspect;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.UnknownBuildStatus;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.UnknownRevocation;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.Untrusted;
            _ = global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags.UntrustedRoot;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureVerificationSummary()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureVerificationSummary));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignatureVerificationSummary(Get<global::NuGet.Packaging.Signing.SignatureType>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            _ = new global::NuGet.Packaging.Signing.SignatureVerificationSummary(Get<global::NuGet.Packaging.Signing.SignatureType>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags>(), Get<global::NuGet.Packaging.Signing.Timestamp>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            _ = new global::NuGet.Packaging.Signing.SignatureVerificationSummary(Get<global::NuGet.Packaging.Signing.SignatureType>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags>(), Get<global::NuGet.Packaging.Signing.Timestamp>(), Get<global::System.DateTimeOffset?>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            global::NuGet.Packaging.Signing.SignatureVerificationSummary instance = new global::NuGet.Packaging.Signing.SignatureVerificationSummary(Get<global::NuGet.Packaging.Signing.SignatureType>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            _ = instance.ExpirationTime;
            _ = instance.Flags;
            _ = instance.Issues;
            instance.Issues = Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>();
            _ = instance.SignatureType;
            _ = instance.Status;
            _ = instance.Timestamp;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignatureVerifySettings()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignatureVerifySettings));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignatureVerifySettings(Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Common.RevocationMode>());
            global::NuGet.Packaging.Signing.SignatureVerifySettings instance = new global::NuGet.Packaging.Signing.SignatureVerifySettings(Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Common.RevocationMode>());
            _ = instance.AllowIllegal;
            _ = instance.AllowUnknownRevocation;
            _ = instance.AllowUntrusted;
            _ = global::NuGet.Packaging.Signing.SignatureVerifySettings.Default;
            _ = instance.ReportUnknownRevocation;
            _ = instance.ReportUntrustedRoot;
            _ = instance.RevocationMode;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignedPackageArchive()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignedPackageArchive));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_SignedPackageArchive(Get<global::System.IO.Stream>(), Get<global::System.IO.Stream>());
            Stub_NuGet_Packaging_Signing_SignedPackageArchive instance = new Stub_NuGet_Packaging_Signing_SignedPackageArchive(Get<global::System.IO.Stream>(), Get<global::System.IO.Stream>());
            _ = instance.AddSignatureAsync(Get<global::System.IO.Stream>(), Get<global::System.Threading.CancellationToken>());
            instance.ExposeMethod_0(Get<bool>());
            _ = instance.IsZip64Async(Get<global::System.Threading.CancellationToken>());
            _ = instance.RemoveSignatureAsync(Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignedPackageArchiveIOUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignedPackageArchiveIOUtility));
        try
        {
            global::NuGet.Packaging.Signing.SignedPackageArchiveIOUtility.HashBytes(Get<global::System.Security.Cryptography.HashAlgorithm>(), Get<byte[]>());
            global::NuGet.Packaging.Signing.SignedPackageArchiveIOUtility.ReadAndHashUntilPosition(Get<global::System.IO.BinaryReader>(), Get<global::System.Security.Cryptography.HashAlgorithm>(), Get<long>());
            global::NuGet.Packaging.Signing.SignedPackageArchiveIOUtility.ReadAndWriteUntilPosition(Get<global::System.IO.BinaryReader>(), Get<global::System.IO.BinaryWriter>(), Get<long>());
            _ = global::NuGet.Packaging.Signing.SignedPackageArchiveIOUtility.ReadSignedArchiveMetadata(Get<global::System.IO.BinaryReader>(), Get<bool>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignedPackageArchiveMetadata()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignedPackageArchiveMetadata));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignedPackageArchiveMetadata
            {
                CentralDirectoryHeaders = Get<global::System.Collections.Generic.List<global::NuGet.Packaging.Signing.CentralDirectoryHeaderMetadata>>(),
                StartOfLocalFileHeaders = Get<long>(),
                EndOfCentralDirectory = Get<long>(),
                SignatureCentralDirectoryHeaderIndex = Get<int>(),
            };
            global::NuGet.Packaging.Signing.SignedPackageArchiveMetadata instance = new global::NuGet.Packaging.Signing.SignedPackageArchiveMetadata
            {
                CentralDirectoryHeaders = Get<global::System.Collections.Generic.List<global::NuGet.Packaging.Signing.CentralDirectoryHeaderMetadata>>(),
                StartOfLocalFileHeaders = Get<long>(),
                EndOfCentralDirectory = Get<long>(),
                SignatureCentralDirectoryHeaderIndex = Get<int>(),
            };
            _ = instance.CentralDirectoryHeaders;
            instance.CentralDirectoryHeaders = Get<global::System.Collections.Generic.List<global::NuGet.Packaging.Signing.CentralDirectoryHeaderMetadata>>();
            _ = instance.EndOfCentralDirectory;
            instance.EndOfCentralDirectory = Get<long>();
            _ = instance.SignatureCentralDirectoryHeaderIndex;
            instance.SignatureCentralDirectoryHeaderIndex = Get<int>();
            _ = instance.StartOfLocalFileHeaders;
            instance.StartOfLocalFileHeaders = Get<long>();
            _ = instance.GetPackageSignatureFileCentralDirectoryHeaderMetadata();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignedPackageArchiveUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignedPackageArchiveUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.SignedPackageArchiveUtility.IsSigned(Get<global::System.IO.BinaryReader>());
            _ = global::NuGet.Packaging.Signing.SignedPackageArchiveUtility.IsZip64(Get<global::System.IO.BinaryReader>());
            _ = global::NuGet.Packaging.Signing.SignedPackageArchiveUtility.OpenPackageSignatureFileStream(Get<global::System.IO.BinaryReader>());
            _ = global::NuGet.Packaging.Signing.SignedPackageArchiveUtility.RemoveRepositorySignaturesAsync(Get<global::System.IO.Stream>(), Get<global::System.IO.Stream>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignedPackageVerificationResult()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignedPackageVerificationResult));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignedPackageVerificationResult(Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            global::NuGet.Packaging.Signing.SignedPackageVerificationResult instance = new global::NuGet.Packaging.Signing.SignedPackageVerificationResult(Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
            _ = instance.Signature;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignedPackageVerifierSettings()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignedPackageVerifierSettings));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SignedPackageVerifierSettings(Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationBehavior>(), Get<global::NuGet.Common.RevocationMode>());
            global::NuGet.Packaging.Signing.SignedPackageVerifierSettings instance = new global::NuGet.Packaging.Signing.SignedPackageVerifierSettings(Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<bool>(), Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>(), Get<global::NuGet.Packaging.Signing.SignatureVerificationBehavior>(), Get<global::NuGet.Common.RevocationMode>());
            _ = instance.AllowIgnoreTimestamp;
            _ = instance.AllowIllegal;
            _ = instance.AllowMultipleTimestamps;
            _ = instance.AllowNoTimestamp;
            _ = instance.AllowUnknownRevocation;
            _ = instance.AllowUnsigned;
            _ = instance.AllowUntrusted;
            _ = instance.ReportUnknownRevocation;
            _ = instance.RepositoryCountersignatureVerificationBehavior;
            _ = instance.RevocationMode;
            _ = instance.SignaturePlacement;
            _ = instance.VerificationTarget;
            _ = global::NuGet.Packaging.Signing.SignedPackageVerifierSettings.GetAcceptModeDefaultPolicy(Get<global::NuGet.Common.IEnvironmentVariableReader>());
            _ = global::NuGet.Packaging.Signing.SignedPackageVerifierSettings.GetDefault(Get<global::NuGet.Common.IEnvironmentVariableReader>());
            _ = global::NuGet.Packaging.Signing.SignedPackageVerifierSettings.GetRequireModeDefaultPolicy(Get<global::NuGet.Common.IEnvironmentVariableReader>());
            _ = global::NuGet.Packaging.Signing.SignedPackageVerifierSettings.GetVerifyCommandDefaultPolicy(Get<global::NuGet.Common.IEnvironmentVariableReader>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SigningCertificate()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SigningCertificate));
        try
        {
            global::NuGet.Packaging.Signing.SigningCertificate instance = Get<global::NuGet.Packaging.Signing.SigningCertificate>();
            _ = instance.Certificates;
            _ = instance.Policies;
            _ = global::NuGet.Packaging.Signing.SigningCertificate.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SigningCertificateV2()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SigningCertificateV2));
        try
        {
            global::NuGet.Packaging.Signing.SigningCertificateV2 instance = Get<global::NuGet.Packaging.Signing.SigningCertificateV2>();
            _ = instance.Certificates;
            _ = instance.Policies;
            _ = global::NuGet.Packaging.Signing.SigningCertificateV2.Create(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = instance.Encode();
            _ = global::NuGet.Packaging.Signing.SigningCertificateV2.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SigningOptions()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SigningOptions));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SigningOptions(Get<global::System.Lazy<global::System.IO.Stream>>(), Get<global::System.Lazy<global::System.IO.Stream>>(), Get<bool>(), Get<global::NuGet.Packaging.Signing.ISignatureProvider>(), Get<global::NuGet.Common.ILogger>());
            global::NuGet.Packaging.Signing.SigningOptions instance = new global::NuGet.Packaging.Signing.SigningOptions(Get<global::System.Lazy<global::System.IO.Stream>>(), Get<global::System.Lazy<global::System.IO.Stream>>(), Get<bool>(), Get<global::NuGet.Packaging.Signing.ISignatureProvider>(), Get<global::NuGet.Common.ILogger>());
            _ = instance.InputPackageStream;
            _ = instance.Logger;
            _ = instance.OutputPackageStream;
            _ = instance.Overwrite;
            _ = instance.SignatureProvider;
            _ = global::NuGet.Packaging.Signing.SigningOptions.CreateFromFilePaths(Get<string>(), Get<string>(), Get<bool>(), Get<global::NuGet.Packaging.Signing.ISignatureProvider>(), Get<global::NuGet.Common.ILogger>());
            instance.Dispose();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SigningSpecifications()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SigningSpecifications));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_SigningSpecifications();
            Stub_NuGet_Packaging_Signing_SigningSpecifications instance = new Stub_NuGet_Packaging_Signing_SigningSpecifications();
            _ = global::NuGet.Packaging.Signing.SigningSpecifications.V1;
            _ = instance.AllowedHashAlgorithmOids;
            _ = instance.AllowedHashAlgorithms;
            _ = instance.AllowedSignatureAlgorithmOids;
            _ = instance.AllowedSignatureAlgorithms;
            _ = instance.Encoding;
            _ = instance.RSAPublicKeyMinLength;
            _ = instance.SignaturePath;
            _ = instance.Version;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SigningSpecificationsV1()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SigningSpecificationsV1));
        try
        {
            _ = new global::NuGet.Packaging.Signing.SigningSpecificationsV1();
            global::NuGet.Packaging.Signing.SigningSpecificationsV1 instance = new global::NuGet.Packaging.Signing.SigningSpecificationsV1();
            _ = instance.AllowedHashAlgorithmOids;
            _ = instance.AllowedHashAlgorithms;
            _ = instance.AllowedSignatureAlgorithmOids;
            _ = instance.AllowedSignatureAlgorithms;
            _ = instance.Encoding;
            _ = instance.RSAPublicKeyMinLength;
            _ = instance.SignaturePath;
            _ = instance.Version;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SigningUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SigningUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.SigningUtility.CreateCmsSigner(Get<global::NuGet.Packaging.Signing.SignPackageRequest>(), Get<global::NuGet.Common.ILogger>());
            _ = global::NuGet.Packaging.Signing.SigningUtility.CreateSignedAttributes(Get<global::NuGet.Packaging.Signing.RepositorySignPackageRequest>(), Get<global::System.Collections.Generic.IReadOnlyList<global::System.Security.Cryptography.X509Certificates.X509Certificate2>>());
            _ = global::NuGet.Packaging.Signing.SigningUtility.CreateSignedAttributes(Get<global::NuGet.Packaging.Signing.SignPackageRequest>(), Get<global::System.Collections.Generic.IReadOnlyList<global::System.Security.Cryptography.X509Certificates.X509Certificate2>>());
            _ = global::NuGet.Packaging.Signing.SigningUtility.SignAsync(Get<global::NuGet.Packaging.Signing.SigningOptions>(), Get<global::NuGet.Packaging.Signing.SignPackageRequest>(), Get<global::System.Threading.CancellationToken>());
            global::NuGet.Packaging.Signing.SigningUtility.Verify(Get<global::NuGet.Packaging.Signing.SignPackageRequest>(), Get<global::NuGet.Common.ILogger>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_SignPackageRequest()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.SignPackageRequest));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_SignPackageRequest(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::NuGet.Common.HashAlgorithmName>());
            Stub_NuGet_Packaging_Signing_SignPackageRequest instance = new Stub_NuGet_Packaging_Signing_SignPackageRequest(Get<global::System.Security.Cryptography.X509Certificates.X509Certificate2>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::NuGet.Common.HashAlgorithmName>());
            _ = instance.AdditionalCertificates;
            _ = instance.AllowUntrustedRoot;
            instance.AllowUntrustedRoot = Get<bool>();
            _ = instance.Certificate;
            _ = instance.PrivateKey;
            instance.PrivateKey = Get<global::System.Security.Cryptography.CngKey>();
            _ = instance.SignatureHashAlgorithm;
            _ = instance.SignatureType;
            _ = instance.TimestampHashAlgorithm;
            instance.Dispose();
            instance.ExposeMethod_0(Get<bool>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_Timestamp()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.Timestamp));
        try
        {
            _ = new global::NuGet.Packaging.Signing.Timestamp();
            _ = new global::NuGet.Packaging.Signing.Timestamp(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
            global::NuGet.Packaging.Signing.Timestamp instance = new global::NuGet.Packaging.Signing.Timestamp();
            _ = instance.GeneralizedTime;
            _ = instance.LowerLimit;
            _ = instance.SignedCms;
            _ = instance.SignerInfo;
            _ = instance.UpperLimit;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_TimestampException()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.TimestampException));
        try
        {
            _ = new global::NuGet.Packaging.Signing.TimestampException();
            _ = new global::NuGet.Packaging.Signing.TimestampException(Get<string>());
            _ = new global::NuGet.Packaging.Signing.TimestampException(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>());
            _ = new global::NuGet.Packaging.Signing.TimestampException(Get<global::NuGet.Common.NuGetLogCode>(), Get<string>(), Get<global::System.Exception>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_TimestampRequest()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.TimestampRequest));
        try
        {
            _ = new global::NuGet.Packaging.Signing.TimestampRequest(Get<global::NuGet.Packaging.Signing.SigningSpecifications>(), Get<byte[]>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>());
            global::NuGet.Packaging.Signing.TimestampRequest instance = new global::NuGet.Packaging.Signing.TimestampRequest(Get<global::NuGet.Packaging.Signing.SigningSpecifications>(), Get<byte[]>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>());
            _ = instance.HashAlgorithm;
            _ = instance.HashedMessage;
            _ = instance.SigningSpecifications;
            _ = instance.Target;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_TrustedSignerAllowListEntry()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.TrustedSignerAllowListEntry));
        try
        {
            _ = new global::NuGet.Packaging.Signing.TrustedSignerAllowListEntry(Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>(), Get<string>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<bool>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            global::NuGet.Packaging.Signing.TrustedSignerAllowListEntry instance = new global::NuGet.Packaging.Signing.TrustedSignerAllowListEntry(Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>(), Get<string>(), Get<global::NuGet.Common.HashAlgorithmName>(), Get<bool>(), Get<global::System.Collections.Generic.IReadOnlyList<string>>());
            _ = instance.AllowUntrustedRoot;
            _ = instance.Owners;
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_TrustedSignersProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.TrustedSignersProvider));
        try
        {
            _ = new global::NuGet.Packaging.Signing.TrustedSignersProvider(Get<global::NuGet.Configuration.ISettings>());
            global::NuGet.Packaging.Signing.TrustedSignersProvider instance = new global::NuGet.Packaging.Signing.TrustedSignersProvider(Get<global::NuGet.Configuration.ISettings>());
            instance.AddOrUpdateTrustedSigner(Get<global::NuGet.Configuration.TrustedSignerItem>());
            _ = global::NuGet.Packaging.Signing.TrustedSignersProvider.GetAllowListEntries(Get<global::NuGet.Configuration.ISettings>(), Get<global::NuGet.Common.ILogger>());
            _ = instance.GetTrustedSigners();
            instance.Remove(Get<global::System.Collections.Generic.IReadOnlyList<global::NuGet.Configuration.TrustedSignerItem>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_TstInfo()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.TstInfo));
        try
        {
            global::NuGet.Packaging.Signing.TstInfo instance = Get<global::NuGet.Packaging.Signing.TstInfo>();
            _ = instance.Accuracy;
            _ = instance.Extensions;
            _ = instance.GenTime;
            _ = instance.MessageImprint;
            _ = instance.Nonce;
            _ = instance.Ordering;
            _ = instance.Policy;
            _ = instance.SerialNumber;
            _ = instance.Tsa;
            _ = instance.Version;
            _ = global::NuGet.Packaging.Signing.TstInfo.Read(Get<byte[]>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_UnknownPrimarySignature()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.UnknownPrimarySignature));
        try
        {
            _ = new global::NuGet.Packaging.Signing.UnknownPrimarySignature(Get<global::System.Security.Cryptography.Pkcs.SignedCms>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_UnsignedPackageVerificationResult()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.UnsignedPackageVerificationResult));
        try
        {
            _ = new global::NuGet.Packaging.Signing.UnsignedPackageVerificationResult(Get<global::NuGet.Packaging.Signing.SignatureVerificationStatus>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.SignatureLog>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_VerificationAllowListEntry()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.VerificationAllowListEntry));
        try
        {
            _ = new Stub_NuGet_Packaging_Signing_VerificationAllowListEntry(Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>());
            Stub_NuGet_Packaging_Signing_VerificationAllowListEntry instance = new Stub_NuGet_Packaging_Signing_VerificationAllowListEntry(Get<global::NuGet.Packaging.Signing.VerificationTarget>(), Get<global::NuGet.Packaging.Signing.SignaturePlacement>());
            _ = instance.Placement;
            _ = instance.Target;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_VerificationTarget()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.VerificationTarget));
        try
        {
            _ = global::NuGet.Packaging.Signing.VerificationTarget.All;
            _ = global::NuGet.Packaging.Signing.VerificationTarget.Author;
            _ = global::NuGet.Packaging.Signing.VerificationTarget.None;
            _ = global::NuGet.Packaging.Signing.VerificationTarget.Repository;
            _ = global::NuGet.Packaging.Signing.VerificationTarget.Unknown;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_VerificationUtility()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.VerificationUtility));
        try
        {
            _ = global::NuGet.Packaging.Signing.VerificationUtility.GetSignatureVerificationStatus(Get<global::NuGet.Packaging.Signing.SignatureVerificationStatusFlags>());
            _ = global::NuGet.Packaging.Signing.VerificationUtility.IsVerificationTarget(Get<global::NuGet.Packaging.Signing.SignatureType>(), Get<global::NuGet.Packaging.Signing.VerificationTarget>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_VerifySignaturesResult()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.VerifySignaturesResult));
        try
        {
            _ = new global::NuGet.Packaging.Signing.VerifySignaturesResult(Get<bool>(), Get<bool>());
            _ = new global::NuGet.Packaging.Signing.VerifySignaturesResult(Get<bool>(), Get<bool>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Signing.PackageVerificationResult>>());
            global::NuGet.Packaging.Signing.VerifySignaturesResult instance = new global::NuGet.Packaging.Signing.VerifySignaturesResult(Get<bool>(), Get<bool>());
            _ = instance.IsSigned;
            _ = instance.IsValid;
            _ = instance.Results;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_X509CertificateChain()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.X509CertificateChain));
        try
        {
            _ = new global::NuGet.Packaging.Signing.X509CertificateChain();
            global::NuGet.Packaging.Signing.X509CertificateChain instance = new global::NuGet.Packaging.Signing.X509CertificateChain();
            instance.Dispose();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_X509ChainHolder()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.X509ChainHolder));
        try
        {
            _ = new global::NuGet.Packaging.Signing.X509ChainHolder();
            global::NuGet.Packaging.Signing.X509ChainHolder instance = new global::NuGet.Packaging.Signing.X509ChainHolder();
            _ = instance.Chain;
            instance.Dispose();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_X509SignatureProvider()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.X509SignatureProvider));
        try
        {
            _ = new global::NuGet.Packaging.Signing.X509SignatureProvider(Get<global::NuGet.Packaging.Signing.ITimestampProvider>());
            global::NuGet.Packaging.Signing.X509SignatureProvider instance = new global::NuGet.Packaging.Signing.X509SignatureProvider(Get<global::NuGet.Packaging.Signing.ITimestampProvider>());
            _ = instance.CreatePrimarySignatureAsync(Get<global::NuGet.Packaging.Signing.SignPackageRequest>(), Get<global::NuGet.Packaging.Signing.SignatureContent>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
            _ = instance.CreateRepositoryCountersignatureAsync(Get<global::NuGet.Packaging.Signing.RepositorySignPackageRequest>(), Get<global::NuGet.Packaging.Signing.PrimarySignature>(), Get<global::NuGet.Common.ILogger>(), Get<global::System.Threading.CancellationToken>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_Signing_X509TrustStore()
    {
        Touch(typeof(global::NuGet.Packaging.Signing.X509TrustStore));
        try
        {
            global::NuGet.Packaging.Signing.X509TrustStore.InitializeForDotNetSdk(Get<global::NuGet.Common.ILogger>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_StreamExtensions()
    {
        Touch(typeof(global::NuGet.Packaging.StreamExtensions));
        try
        {
            _ = global::NuGet.Packaging.StreamExtensions.CopyToFile(Get<global::System.IO.Stream>(), Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_TopologicalSortUtility()
    {
        Touch(typeof(global::NuGet.Packaging.TopologicalSortUtility));
        try
        {
            _ = global::NuGet.Packaging.TopologicalSortUtility.SortPackagesByDependencyOrder(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Packaging.Core.PackageDependencyInfo>>());
            _ = global::NuGet.Packaging.TopologicalSortUtility.SortPackagesByDependencyOrder<object>(Get<global::System.Collections.Generic.IEnumerable<object>>(), Get<global::System.StringComparer>(), Get<global::System.Func<object, string>>(), Get<global::System.Func<object, string[]>>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_UnsafePackageEntryException()
    {
        Touch(typeof(global::NuGet.Packaging.UnsafePackageEntryException));
        try
        {
            _ = new global::NuGet.Packaging.UnsafePackageEntryException(Get<string>());
            global::NuGet.Packaging.UnsafePackageEntryException instance = new global::NuGet.Packaging.UnsafePackageEntryException(Get<string>());
            _ = instance.AsLogMessage();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_VersionFolderPathResolver()
    {
        Touch(typeof(global::NuGet.Packaging.VersionFolderPathResolver));
        try
        {
            _ = new global::NuGet.Packaging.VersionFolderPathResolver(Get<string>());
            _ = new global::NuGet.Packaging.VersionFolderPathResolver(Get<string>(), Get<bool>());
            global::NuGet.Packaging.VersionFolderPathResolver instance = new global::NuGet.Packaging.VersionFolderPathResolver(Get<string>());
            _ = instance.IsLowerCase;
            _ = instance.RootPath;
            _ = instance.GetHashFileName(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetHashPath(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetInstallPath(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetManifestFileName(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetManifestFilePath(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetNupkgMetadataPath(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetPackageDirectory(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetPackageDownloadMarkerFileName(Get<string>());
            _ = instance.GetPackageFileName(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetPackageFilePath(Get<string>(), Get<global::NuGet.Versioning.NuGetVersion>());
            _ = instance.GetVersionListDirectory(Get<string>());
            _ = instance.GetVersionListPath(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_XElementExtensions()
    {
        Touch(typeof(global::NuGet.Packaging.XElementExtensions));
        try
        {
            _ = global::NuGet.Packaging.XElementExtensions.ElementsNoNamespace(Get<global::System.Xml.Linq.XContainer>(), Get<string>());
            _ = global::NuGet.Packaging.XElementExtensions.Except(Get<global::System.Xml.Linq.XElement>(), Get<global::System.Xml.Linq.XElement>());
            _ = global::NuGet.Packaging.XElementExtensions.GetOptionalAttributeValue(Get<global::System.Xml.Linq.XElement>(), Get<string>(), Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_XmlDocFileSaveMode()
    {
        Touch(typeof(global::NuGet.Packaging.XmlDocFileSaveMode));
        try
        {
            _ = global::NuGet.Packaging.XmlDocFileSaveMode.Compress;
            _ = global::NuGet.Packaging.XmlDocFileSaveMode.None;
            _ = global::NuGet.Packaging.XmlDocFileSaveMode.Skip;
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ZipArchiveExtensions()
    {
        Touch(typeof(global::NuGet.Packaging.ZipArchiveExtensions));
        try
        {
            _ = global::NuGet.Packaging.ZipArchiveExtensions.GetFiles(Get<global::System.IO.Compression.ZipArchive>());
            _ = global::NuGet.Packaging.ZipArchiveExtensions.LookupEntry(Get<global::System.IO.Compression.ZipArchive>(), Get<string>());
            _ = global::NuGet.Packaging.ZipArchiveExtensions.OpenFile(Get<global::System.IO.Compression.ZipArchive>(), Get<string>());
            _ = global::NuGet.Packaging.ZipArchiveExtensions.SaveAsFile(Get<global::System.IO.Compression.ZipArchiveEntry>(), Get<string>(), Get<global::NuGet.Common.ILogger>());
            global::NuGet.Packaging.ZipArchiveExtensions.UpdateFileTimeFromEntry(Get<global::System.IO.Compression.ZipArchiveEntry>(), Get<string>(), Get<global::NuGet.Common.ILogger>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_Packaging_ZipFilePair()
    {
        Touch(typeof(global::NuGet.Packaging.ZipFilePair));
        try
        {
            _ = new global::NuGet.Packaging.ZipFilePair(Get<string>(), Get<global::System.IO.Compression.ZipArchiveEntry>());
            global::NuGet.Packaging.ZipFilePair instance = new global::NuGet.Packaging.ZipFilePair(Get<string>(), Get<global::System.IO.Compression.ZipArchiveEntry>());
            _ = instance.FileFullPath;
            _ = instance.PackageEntry;
            _ = instance.IsInstalled();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_CompatibilityProfile()
    {
        Touch(typeof(global::NuGet.RuntimeModel.CompatibilityProfile));
        try
        {
            _ = new global::NuGet.RuntimeModel.CompatibilityProfile(Get<string>());
            _ = new global::NuGet.RuntimeModel.CompatibilityProfile(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.Frameworks.FrameworkRuntimePair>>());
            global::NuGet.RuntimeModel.CompatibilityProfile instance = new global::NuGet.RuntimeModel.CompatibilityProfile(Get<string>());
            _ = instance.Name;
            _ = instance.RestoreContexts;
            _ = instance.Clone();
            _ = instance.Equals(Get<global::NuGet.RuntimeModel.CompatibilityProfile>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_IObjectWriter()
    {
        Touch(typeof(global::NuGet.RuntimeModel.IObjectWriter));
        try
        {
            global::NuGet.RuntimeModel.IObjectWriter instance = Get<global::NuGet.RuntimeModel.IObjectWriter>();
            instance.WriteArrayEnd();
            instance.WriteArrayStart(Get<string>());
            instance.WriteNameArray(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            instance.WriteNameValue(Get<string>(), Get<bool>());
            instance.WriteNameValue(Get<string>(), Get<int>());
            instance.WriteNameValue(Get<string>(), Get<string>());
            instance.WriteNonEmptyNameArray(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            instance.WriteObjectEnd();
            instance.WriteObjectStart();
            instance.WriteObjectStart(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_JsonObjectWriter()
    {
        Touch(typeof(global::NuGet.RuntimeModel.JsonObjectWriter));
        try
        {
            _ = new global::NuGet.RuntimeModel.JsonObjectWriter(Get<global::Newtonsoft.Json.JsonWriter>());
            global::NuGet.RuntimeModel.JsonObjectWriter instance = new global::NuGet.RuntimeModel.JsonObjectWriter(Get<global::Newtonsoft.Json.JsonWriter>());
            instance.Dispose();
            instance.WriteArrayEnd();
            instance.WriteArrayStart(Get<string>());
            instance.WriteNameArray(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            instance.WriteNameValue(Get<string>(), Get<bool>());
            instance.WriteNameValue(Get<string>(), Get<int>());
            instance.WriteNameValue(Get<string>(), Get<string>());
            instance.WriteNonEmptyNameArray(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            instance.WriteObjectEnd();
            instance.WriteObjectStart();
            instance.WriteObjectStart(Get<string>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_JsonRuntimeFormat()
    {
        Touch(typeof(global::NuGet.RuntimeModel.JsonRuntimeFormat));
        try
        {
            _ = global::NuGet.RuntimeModel.JsonRuntimeFormat.ReadRuntimeGraph(Get<global::Newtonsoft.Json.Linq.JToken>());
            _ = global::NuGet.RuntimeModel.JsonRuntimeFormat.ReadRuntimeGraph(Get<global::System.IO.Stream>());
            _ = global::NuGet.RuntimeModel.JsonRuntimeFormat.ReadRuntimeGraph(Get<global::System.IO.TextReader>());
            _ = global::NuGet.RuntimeModel.JsonRuntimeFormat.ReadRuntimeGraph(Get<string>());
            global::NuGet.RuntimeModel.JsonRuntimeFormat.WriteRuntimeGraph(Get<global::NuGet.RuntimeModel.IObjectWriter>(), Get<global::NuGet.RuntimeModel.RuntimeGraph>());
            global::NuGet.RuntimeModel.JsonRuntimeFormat.WriteRuntimeGraph(Get<string>(), Get<global::NuGet.RuntimeModel.RuntimeGraph>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_RuntimeDependencySet()
    {
        Touch(typeof(global::NuGet.RuntimeModel.RuntimeDependencySet));
        try
        {
            _ = new global::NuGet.RuntimeModel.RuntimeDependencySet(Get<string>());
            _ = new global::NuGet.RuntimeModel.RuntimeDependencySet(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.RuntimeModel.RuntimePackageDependency>>());
            global::NuGet.RuntimeModel.RuntimeDependencySet instance = new global::NuGet.RuntimeModel.RuntimeDependencySet(Get<string>());
            _ = instance.Dependencies;
            _ = instance.Id;
            _ = instance.Equals(Get<global::NuGet.RuntimeModel.RuntimeDependencySet>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_RuntimeDescription()
    {
        Touch(typeof(global::NuGet.RuntimeModel.RuntimeDescription));
        try
        {
            _ = new global::NuGet.RuntimeModel.RuntimeDescription(Get<string>());
            _ = new global::NuGet.RuntimeModel.RuntimeDescription(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.RuntimeModel.RuntimeDependencySet>>());
            _ = new global::NuGet.RuntimeModel.RuntimeDescription(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>());
            _ = new global::NuGet.RuntimeModel.RuntimeDescription(Get<string>(), Get<global::System.Collections.Generic.IEnumerable<string>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.RuntimeModel.RuntimeDependencySet>>());
            global::NuGet.RuntimeModel.RuntimeDescription instance = new global::NuGet.RuntimeModel.RuntimeDescription(Get<string>());
            _ = instance.InheritedRuntimes;
            _ = instance.RuntimeDependencySets;
            _ = instance.RuntimeIdentifier;
            _ = instance.Equals(Get<global::NuGet.RuntimeModel.RuntimeDescription>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = global::NuGet.RuntimeModel.RuntimeDescription.Merge(Get<global::NuGet.RuntimeModel.RuntimeDescription>(), Get<global::NuGet.RuntimeModel.RuntimeDescription>());
            _ = instance.ToString();
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_RuntimeGraph()
    {
        Touch(typeof(global::NuGet.RuntimeModel.RuntimeGraph));
        try
        {
            _ = new global::NuGet.RuntimeModel.RuntimeGraph();
            _ = new global::NuGet.RuntimeModel.RuntimeGraph(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.RuntimeModel.CompatibilityProfile>>());
            _ = new global::NuGet.RuntimeModel.RuntimeGraph(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.RuntimeModel.RuntimeDescription>>());
            _ = new global::NuGet.RuntimeModel.RuntimeGraph(Get<global::System.Collections.Generic.IEnumerable<global::NuGet.RuntimeModel.RuntimeDescription>>(), Get<global::System.Collections.Generic.IEnumerable<global::NuGet.RuntimeModel.CompatibilityProfile>>());
            global::NuGet.RuntimeModel.RuntimeGraph instance = new global::NuGet.RuntimeModel.RuntimeGraph();
            _ = global::NuGet.RuntimeModel.RuntimeGraph.Empty;
            _ = global::NuGet.RuntimeModel.RuntimeGraph.RuntimeGraphFileName;
            _ = instance.Runtimes;
            _ = instance.Supports;
            _ = instance.AreCompatible(Get<string>(), Get<string>());
            _ = instance.Clone();
            _ = instance.Equals(Get<global::NuGet.RuntimeModel.RuntimeGraph>());
            _ = instance.Equals(Get<object>());
            _ = instance.ExpandRuntime(Get<string>());
            _ = instance.FindRuntimeDependencies(Get<string>(), Get<string>());
            _ = instance.GetHashCode();
            _ = global::NuGet.RuntimeModel.RuntimeGraph.Merge(Get<global::NuGet.RuntimeModel.RuntimeGraph>(), Get<global::NuGet.RuntimeModel.RuntimeGraph>());
        }
        catch
        {
        }
    }

    private static void Exercise_NuGet_RuntimeModel_RuntimePackageDependency()
    {
        Touch(typeof(global::NuGet.RuntimeModel.RuntimePackageDependency));
        try
        {
            _ = new global::NuGet.RuntimeModel.RuntimePackageDependency(Get<string>(), Get<global::NuGet.Versioning.VersionRange>());
            global::NuGet.RuntimeModel.RuntimePackageDependency instance = new global::NuGet.RuntimeModel.RuntimePackageDependency(Get<string>(), Get<global::NuGet.Versioning.VersionRange>());
            _ = instance.Id;
            _ = instance.VersionRange;
            _ = instance.Equals(Get<global::NuGet.RuntimeModel.RuntimePackageDependency>());
            _ = instance.Equals(Get<object>());
            _ = instance.GetHashCode();
            _ = instance.ToString();
        }
        catch
        {
        }
    }

}
