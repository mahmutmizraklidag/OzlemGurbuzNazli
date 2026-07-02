using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Tools;

namespace OzlemGurbuzNazli.Controllers
{
    public class ServiceController : Controller
    {
        private readonly DatabaseContext _context;

        public ServiceController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("hizmetler")]
        public IActionResult Index()
        {
            var model = _context.Services
                .Include(s => s.Faqs)
                .ToList();

            var content = string.Join(" ", model.Select(x => $"{x.Title} {SeoHelper.CleanText(x.Description)}"));
            SeoHelper.Apply(
                this,
                "Hizmetlerimiz",
                content,
                model.Select(x => x.Title));

            return View(model);
        }

        [Route("hizmetler/{slug}")]
        public IActionResult Detail(string slug)
        {
            var service = _context.Services
                .Include(s => s.Faqs)
                .FirstOrDefault(s => s.Slug == slug);

            if (service is null)
            {
                return NotFound();
            }

            ViewBag.Services = _context.Services
                .OrderBy(s => s.Title)
                .ToList();

            var faqContent = string.Join(" ", service.Faqs.Select(x => $"{x.Question} {SeoHelper.CleanText(x.Answer)}"));
            SeoHelper.Apply(
                this,
                service.Title,
                $"{service.Description} {faqContent}",
                new[] { service.Title, service.Description, faqContent },
                service.MetaTitle,
                service.MetaDescription,
                service.Keywords);

            return View(service);
        }
    }
}
