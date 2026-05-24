using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using WillCreate.Models;

namespace WillCreate.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                UserName = "Thabo Mokoena",
                AccountType = "MYMO PLUS",
                MaskedAccountNumber = "3148",
                AvailableBalance = 62418.07m,
                IsDeathSwitchLive = true,
                ProtectedLovedOnesCount = 4,
                LastPingDaysAgo = 12,
                RecentTransactions = new List<TransactionViewModel>
                {
                    new TransactionViewModel { Initial = "P", Description = "Pick n Pay Sea Point", Category = "Groceries", Timestamp = DateTime.Now.Date.AddHours(14).AddMinutes(2), Amount = 342.18m, IsIncome = false },
                    new TransactionViewModel { Initial = "S", Description = "Salary · Anglo Platinum", Category = "Income", Timestamp = new DateTime(2026, 5, 25, 8, 0, 0), Amount = 48250.00m, IsIncome = true },
                    new TransactionViewModel { Initial = "U", Description = "Uber trip", Category = "Transport", Timestamp = new DateTime(2026, 5, 24, 19, 48, 0), Amount = 86.50m, IsIncome = false },
                    new TransactionViewModel { Initial = "V", Description = "Vodacom airtime", Category = "Mobile", Timestamp = new DateTime(2026, 5, 24, 9, 12, 0), Amount = 110.00m, IsIncome = false }
                }
            };

            return View(model);
        }
    }
}