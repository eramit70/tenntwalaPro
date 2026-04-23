using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APSRA.API.Controllers
{
    [Authorize(Roles = "CompanyAdmin,CompanyStaff")]
    public class BusinessDashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
