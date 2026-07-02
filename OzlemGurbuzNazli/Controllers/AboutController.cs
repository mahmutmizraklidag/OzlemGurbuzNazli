using Microsoft.AspNetCore.Mvc;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Tools;

namespace OzlemGurbuzNazli.Controllers
{
    public class AboutController : Controller
    {
        private readonly DatabaseContext _context;

        public AboutController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("hakkimizda")]
        public IActionResult Index()
        {
            var model = _context.Abouts.FirstOrDefault();

            SeoHelper.Apply(
                this,
                model?.Title ?? "Hakkımızda",
                model?.Description,
                new[] { model?.Title, model?.HomeTitle, model?.Description },
                model?.MetaTitle,
                model?.MetaDescription,
                model?.Keywords);

            return View(model);
        }
    }
}
