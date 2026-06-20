using Microsoft.AspNetCore.Mvc;

namespace ApiProjectYummy.WebUI.Controllers
{
	public class AdminController : Controller
	{
		public IActionResult Index()
		{
			return View();
		}
	}
}
