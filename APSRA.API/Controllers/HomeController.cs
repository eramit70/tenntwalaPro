using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using APSRA.Application.Interfaces;
using APSRA.Domain.Entities;
using System.Threading.Tasks;

namespace APSRA.API.Controllers
{
    [Authorize(Roles = "PlatformAdmin")]
    public class HomeController : Controller
    {
        private readonly ICompanyService _companyService;

        public HomeController(ICompanyService companyService)
        {
            _companyService = companyService;
        }

        public async Task<IActionResult> Index()
        {
            var companies = await _companyService.GetAllCompaniesAsync();
            return View(companies);
        }

        [HttpGet]
        public IActionResult RegisterCompany()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterCompany(Company company, string adminUsername, string adminPassword)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _companyService.CreateCompanyAsync(company, adminUsername, adminPassword);
                    return RedirectToAction(nameof(Index));
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }
            return View(company);
        }
    }
}
