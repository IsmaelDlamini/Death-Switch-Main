using System.Collections.Generic;

namespace WillCreate.Models
{
    public class BeneficiariesViewModel
    {
        public string StatusText { get; set; }
        public int TotalAllocation { get; set; }
        public decimal EmergencyReleaseAmount { get; set; }
        public List<BeneficiaryCardModel> BeneficiaryList { get; set; }
    }

    public class BeneficiaryCardModel
    {
        public string Initials { get; set; }
        public string FullName { get; set; }
        public string Relationship { get; set; }
        public int AllocationPercentage { get; set; }
        public bool IsEmergencyFirst { get; set; }
        public bool IsIdVerified { get; set; }
        public string VerificationMediaText { get; set; } // e.g., "Voice · 1:24" or "Video · 0:48"
        public string MediaIconClass { get; set; }      // bi-mic or bi-camera-video
        public string BankAccountMask { get; set; }
        public bool NameMatchesBankRecord { get; set; }
    }
}