using Microsoft.AspNetCore.Mvc;

using System.Collections.Generic;
using WillCreate.Models;

namespace WillCreate.Controllers
{
    public class LovedOnesController : Controller
    {
        [HttpGet]
        public IActionResult VerifyID()
        {
            return View(new VerifyIdentityViewModel());
        }

        // On successful verification, redirect straight to the management dashboard
        [HttpPost]
        public IActionResult VerifyID(VerifyIdentityViewModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Beneficiaries");
            }
            return View(model);
        }

        // GET: /LovedOnes/Beneficiaries
        public IActionResult Beneficiaries()
        {
            var model = new BeneficiariesViewModel
            {
                StatusText = "All verified",
                TotalAllocation = 100,
                EmergencyReleaseAmount = 3500m,
                BeneficiaryList = new List<BeneficiaryCardModel>
                {
                    new BeneficiaryCardModel { Initials = "LM", FullName = "Lerato Mokoena", Relationship = "Spouse", AllocationPercentage = 50, IsEmergencyFirst = true, IsIdVerified = true, VerificationMediaText = "Voice · 1:24", MediaIconClass = "bi-mic", BankAccountMask = "2204", NameMatchesBankRecord = true },
                    new BeneficiaryCardModel { Initials = "NM", FullName = "Naledi Mokoena", Relationship = "Daughter (12)", AllocationPercentage = 20, IsEmergencyFirst = false, IsIdVerified = true, VerificationMediaText = "Video · 0:48", MediaIconClass = "bi-camera-video", BankAccountMask = "6611", NameMatchesBankRecord = true },
                    new BeneficiaryCardModel { Initials = "BM", FullName = "Bokang Mokoena", Relationship = "Son (9)", AllocationPercentage = 20, IsEmergencyFirst = false, IsIdVerified = true, VerificationMediaText = "Video · 0:51", MediaIconClass = "bi-camera-video", BankAccountMask = "6629", NameMatchesBankRecord = true },
                    new BeneficiaryCardModel { Initials = "MD", FullName = "Mama Dineo Mokoena", Relationship = "Mother", AllocationPercentage = 10, IsEmergencyFirst = false, IsIdVerified = true, VerificationMediaText = "Voice · 2:03", MediaIconClass = "bi-mic", BankAccountMask = "----", NameMatchesBankRecord = true }
                }
            };

            return View(model);
        }
    }
}