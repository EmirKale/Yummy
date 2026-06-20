using Microsoft.AspNetCore.Mvc;

namespace ApiProjectYummy.WebUI.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
