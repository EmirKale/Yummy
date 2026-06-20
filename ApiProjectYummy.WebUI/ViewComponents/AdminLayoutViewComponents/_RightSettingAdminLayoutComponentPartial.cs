using Microsoft.AspNetCore.Mvc;

namespace ApiProjectYummy.WebUI.ViewComponents.AdminLayoutViewComponents
{
    public class _RightSettingAdminLayoutComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
