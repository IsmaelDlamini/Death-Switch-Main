using System;
using System.Collections.Generic;

namespace WillCreate.Models
{
    public class DashboardViewModel
    {
        public string UserName { get; set; }
        public string AccountType { get; set; }
        public string MaskedAccountNumber { get; set; }
        public decimal AvailableBalance { get; set; }

        // DeathSwitch Feature Status
        public bool IsDeathSwitchLive { get; set; }
        public int ProtectedLovedOnesCount { get; set; }
        public int LastPingDaysAgo { get; set; }

        public List<TransactionViewModel> RecentTransactions { get; set; }
    }

    public class TransactionViewModel
    {
        public string Initial { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal Amount { get; set; }
        public bool IsIncome { get; set; }
    }
}