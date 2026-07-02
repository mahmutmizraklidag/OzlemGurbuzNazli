using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Tools;

namespace OzlemGurbuzNazli.Controllers
{
    public class ClinicGalleryController : Controller
    {
        private readonly DatabaseContext _context;

        public ClinicGalleryController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("klinikte-biz")]
        public async Task<IActionResult> Index()
        {
            var items = await _context.ClinicGalleryItems
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.DisplayOrder)
                .ThenByDescending(x => x.CreatedAt)
                .ToListAsync();

            var content = string.Join(" ", items.Select(x => $"{x.Title} {x.Description}"));
            SeoHelper.Apply(
                this,
                "Klinikte Biz",
                content,
                new[] { "Klinikte Biz", "klinik galeri", "klinik fotoğrafları", content });

            return View(items);
        }
    }
}
