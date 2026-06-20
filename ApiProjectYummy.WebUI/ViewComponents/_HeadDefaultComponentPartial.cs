using Microsoft.AspNetCore.Mvc;

namespace ApiProjectYummy.WebUI.ViewComponents
{
    public class _HeadDefaultComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke() 
        {
           return View();
        }
    }
}
