using System.Security.Cryptography.X509Certificates;
using Microsoft.Extensions.Options;

namespace backend.Infrastructure;

public class MtlsHttpClientHandler : HttpClientHandler
{
    public MtlsHttpClientHandler(IConfiguration configuration)
    {
        var certPath = configuration["MtlsSettings:CertificatePath"];
        var certPassword = configuration["MtlsSettings:CertificatePassword"];

        if (!string.IsNullOrEmpty(certPath) && File.Exists(certPath))
        {
            // Load from file for local development
            var certificate = new X509Certificate2(certPath, certPassword);
            ClientCertificates.Add(certificate);
        }
        
        // Disable SSL validation for local Keycloak dev (Self-signed)
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;
        ClientCertificateOptions = ClientCertificateOption.Manual;
    }
}
