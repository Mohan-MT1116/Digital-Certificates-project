namespace DigitalCertificates.Services
{
    public interface ICertificateService
    {
        // Used when generating and saving certificate
        Task<string> GenerateCertificateAsync(int requestId);

        // Used for Admin direct PDF download (without saving)
        Task<byte[]> GenerateCertificatePdfOnlyAsync(int requestId);
    }
}