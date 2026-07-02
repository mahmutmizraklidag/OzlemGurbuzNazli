using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Models;
using OzlemGurbuzNazli.Tools;

namespace OzlemGurbuzNazli.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DatabaseContext _context;
        public HomeController(ILogger<HomeController> logger, DatabaseContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new HomePageViewModel
            {
                Sliders = _context.Sliders.FirstOrDefault(),
                About = _context.Abouts.FirstOrDefault(),
                Services = _context.Services.ToList(),
                Blogs = _context.Blogs.OrderBy(b => b.CreatedAt).ToList()
            };

            var contentParts = new[]
            {
                model.Sliders?.Title,
                model.Sliders?.Description,
                model.About?.HomeTitle,
                model.About?.HomeDescription,
                model.About?.Title,
                model.About?.Description,
                string.Join(" ", model.Services.Select(x => x.Title)),
                string.Join(" ", model.Blogs.Select(x => x.Title))
            };

            SeoHelper.Apply(
                this,
                "Anasayfa",
                string.Join(" ", contentParts),
                contentParts);

            return View(model);
        }

        public IActionResult Privacy()
        {
            SeoHelper.Apply(
                this,
                "Gizlilik Politikası",
                "Kişisel veriler, gizlilik politikası ve site kullanım koşulları hakkında bilgilendirme.");

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult PageNotFound()
        {
            Response.StatusCode = StatusCodes.Status404NotFound;
            SeoHelper.Apply(this, "Sayfa Bulunamadı", "Aradığınız sayfa bulunamadı.");

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
