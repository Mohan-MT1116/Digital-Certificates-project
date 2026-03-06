using DigitalCertificates.Models;

namespace DigitalCertificates.Models.ViewModels
{
    public class UserDashboardVM
    {
        public string UserName { get; set; }
        public int ProfilePercentage { get; set; }
        public int TotalRequests { get; set; }
        public int PendingRequests { get; set; }
        public int ApprovedRequests { get; set; }
        public int RejectedRequests { get; set; }
        public int ProfileCompletionPercentage { get; set; }
        public List<CertificateRequest> RecentRequests { get; set; }
    }

}
