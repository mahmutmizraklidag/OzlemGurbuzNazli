using Microsoft.AspNetCore.Mvc;

namespace OzlemGurbuzNazli.ViewComponentController
{
    public class FooterViewComponent :ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
