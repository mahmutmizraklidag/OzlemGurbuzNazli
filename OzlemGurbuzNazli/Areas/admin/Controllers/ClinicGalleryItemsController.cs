using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Entities;
using OzlemGurbuzNazli.Utils;

namespace OzlemGurbuzNazli.Areas.admin.Controllers
{
    [Area("admin"), Authorize]
    public class ClinicGalleryItemsController : Controller
    {
        private readonly DatabaseContext _context;

        public ClinicGalleryItemsController(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.ClinicGalleryItems
                .OrderBy(x => x.DisplayOrder)
                .ThenByDescending(x => x.CreatedAt)
                .ToListAsync();

            return View(items);
        }

        public IActionResult Create()
        {
            return View(new ClinicGalleryItem { IsActive = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClinicGalleryItem item, IFormFile? Image)
        {
            if (Image is null)
            {
                ModelState.AddModelError("Image", "Lütfen bir görsel seçin.");
            }

            if (!ModelState.IsValid)
            {
                return View(item);
            }

            item.Image = await FileHelper.FileLoaderAsync(Image!);
            item.CreatedAt = DateTime.Now;

            _context.ClinicGalleryItems.Add(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var item = await _context.ClinicGalleryItems.FindAsync(id);
            if (item is null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ClinicGalleryItem item, IFormFile? Image)
        {
            if (id != item.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(item);
            }

            var dbItem = await _context.ClinicGalleryItems.FindAsync(id);
            if (dbItem is null)
            {
                return NotFound();
            }

            dbItem.Title = item.Title;
            dbItem.Description = item.Description;
            dbItem.DisplayOrder = item.DisplayOrder;
            dbItem.IsActive = item.IsActive;

            if (Image is not null)
            {
                if (!string.IsNullOrEmpty(dbItem.Image))
                {
                    FileHelper.DeleteFile(dbItem.Image);
                }

                dbItem.Image = await FileHelper.FileLoaderAsync(Image);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null)
            {
                return NotFound();
            }

            var item = await _context.ClinicGalleryItems.FirstOrDefaultAsync(x => x.Id == id);
            if (item is null)
            {
                return NotFound();
            }

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var item = await _context.ClinicGalleryItems.FindAsync(id);
            if (item is not null)
            {
                if (!string.IsNullOrEmpty(item.Image))
                {
                    FileHelper.DeleteFile(item.Image);
                }

                _context.ClinicGalleryItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
