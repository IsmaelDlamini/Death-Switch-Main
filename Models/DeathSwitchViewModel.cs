using System.Collections.Generic;

namespace WillCreate.Models
{
    public class DeathSwitchViewModel
    {
        public string AccountHolderName { get; set; }
        public int CurrentProbability { get; set; }
        public string SystemStatusText { get; set; }

        public List<ThresholdTrigger> Thresholds { get; set; }
        public List<LiveSignalViewModel> LiveSignals { get; set; }
        public List<UploadedDocumentViewModel> UploadedDocuments { get; set; }
        public List<MoneyBeneficiaryViewModel> Beneficiaries { get; set; }

        public int BeneficiariesCount { get; set; }
        public int TotalAllocationPercentage { get; set; }
        public decimal BankAccountMoney { get; set; }
        public string LastAliveConfirmedText { get; set; }
        public string WorkflowStatusText { get; set; }
        public string NoticeMessage { get; set; }
    }

    public class ThresholdTrigger
    {
        public int Percentage { get; set; }
        public string ActionDescription { get; set; }
    }

    public class LiveSignalViewModel
    {
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string StatusText { get; set; }
        public int CurrentScore { get; set; }
        public int MaxScore { get; set; }
        public string IconClass { get; set; }
    }
}
