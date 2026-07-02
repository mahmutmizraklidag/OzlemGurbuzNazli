using Microsoft.AspNetCore.Mvc;

namespace OzlemGurbuzNazli.ViewComponentController
{
    public class NavbarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
