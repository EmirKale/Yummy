using Microsoft.AspNetCore.Mvc;

namespace ApiProjectYummy.WebUI.ViewComponents
{
    public class _FooterDefaultComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
