using Microsoft.AspNetCore.Mvc;
using WillCreate.Data;
using WillCreate.Models;

namespace WillCreate.Controllers
{
    public class DeathSwitchController : Controller
    {
        private readonly DeathSwitchRepository _repository;
        private readonly IWebHostEnvironment _environment;

        public DeathSwitchController(DeathSwitchRepository repository, IWebHostEnvironment environment)
        {
            _repository = repository;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var model = _repository.GetDashboard(TempData["DeathSwitchNotice"] as string);

            return View(model);
        }

        public IActionResult BeneficiaryDemo()
        {
            var model = _repository.GetDashboard(TempData["DeathSwitchNotice"] as string);

            return View(model);
        }

        [HttpGet]
        public IActionResult VerifyBeneficiaryIdentity(string step = "id")
        {
            var normalizedStep = string.IsNullOrWhiteSpace(step) ? "id" : step.ToLowerInvariant();
            if (normalizedStep != "id" && normalizedStep != "face" && normalizedStep != "fingerprint")
            {
                normalizedStep = "id";
            }

            ViewData["Step"] = normalizedStep;
            return View();
        }

        [HttpGet]
        public IActionResult AddBeneficiary()
        {
            return View(new AddBeneficiaryViewModel
            {
                BankName = "Standard Bank",
                AccountType = "Savings"
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmAlive(string returnTo = null)
        {
            _repository.ConfirmAlive();
            TempData["DeathSwitchNotice"] = "Liveness ping saved locally.";
            return RedirectToDemo(returnTo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RecordSignal(string signalType, string returnTo = null)
        {
            if (signalType == "Hospital" || signalType == "NextOfKin")
            {
                _repository.RecordSignal(signalType);
                TempData["DeathSwitchNotice"] = "Signal recorded locally.";
            }

            return RedirectToDemo(returnTo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadDocument(IFormFile document)
        {
            if (document == null || document.Length == 0)
            {
                TempData["DeathSwitchNotice"] = "Please choose a document to upload.";
                return RedirectToAction(nameof(Index));
            }

            await _repository.SaveDocumentAsync(document, _environment);
            TempData["DeathSwitchNotice"] = "Document uploaded locally and linked to BI-1663.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddBeneficiary(AddBeneficiaryViewModel beneficiary)
        {
            if (!ModelState.IsValid)
            {
                return View(beneficiary);
            }

            TempData["DeathSwitchNotice"] = _repository.AddBeneficiary(beneficiary);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveBeneficiary(int id)
        {
            _repository.RemoveBeneficiary(id);
            TempData["DeathSwitchNotice"] = "Beneficiary removed locally.";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult RedirectToDemo(string returnTo)
        {
            if (returnTo == nameof(BeneficiaryDemo))
            {
                return RedirectToAction(nameof(BeneficiaryDemo));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
