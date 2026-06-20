using Microsoft.AspNetCore.Mvc;

namespace ApiProjectYummy.WebUI.Controllers
{
    public class ChatController : Controller
    {
        public IActionResult SendChatOpenAI()
        {
            return View();
        }
    }
}
