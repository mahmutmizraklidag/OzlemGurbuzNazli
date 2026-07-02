using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Tools;

namespace OzlemGurbuzNazli.Controllers
{
    public class FaqController : Controller
    {
        private readonly DatabaseContext _context;

        public FaqController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("sss")]
        public IActionResult Index()
        {
            var faqs = _context.Faqs
                .Include(f => f.Service)
                .Where(f => f.ServiceId == null)
                .OrderBy(f => f.Id)
                .ToList();

            var content = string.Join(" ", faqs.Select(x => $"{x.Question} {SeoHelper.CleanText(x.Answer)}"));
            SeoHelper.Apply(
                this,
                "Sıkça Sorulan Sorular",
                content,
                faqs.Select(x => x.Question));

            return View(faqs);
        }
    }
}
