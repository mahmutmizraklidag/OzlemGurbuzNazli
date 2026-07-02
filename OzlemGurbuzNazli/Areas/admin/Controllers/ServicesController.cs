using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Entities;
using OzlemGurbuzNazli.Tools;
using OzlemGurbuzNazli.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OzlemGurbuzNazli.Areas.admin.Controllers
{
    [Area("admin"), Authorize]
    public class ServicesController : Controller
    {
        private readonly DatabaseContext _context;

        public ServicesController(DatabaseContext context)
        {
            _context = context;
        }

        // GET: admin/Services
        public async Task<IActionResult> Index()
        {
            return View(await _context.Services
                .Include(s => s.Faqs)
                .ToListAsync());
        }



        // GET: admin/Services/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: admin/Services/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Service service, IFormFile? Image, IFormCollection form)
        {
            var faqQuestions = form["FaqQuestions"];
            var faqAnswers = form["FaqAnswers"];
            var faqs = new List<Faq>();
            var faqCount = Math.Max(faqQuestions.Count, faqAnswers.Count);

            for (var i = 0; i < faqCount; i++)
            {
                var question = i < faqQuestions.Count ? faqQuestions[i]?.Trim() : null;
                var answer = i < faqAnswers.Count ? faqAnswers[i]?.Trim() : null;

                if (string.IsNullOrWhiteSpace(question) && string.IsNullOrWhiteSpace(answer))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(answer))
                {
                    ModelState.AddModelError("", "SSS eklemek için soru ve cevap alanlarını birlikte doldurun.");
                    continue;
                }

                faqs.Add(new Faq
                {
                    Question = question,
                    Answer = answer
                });
            }

            if (ModelState.IsValid)
            {
                if (await _context.Services.AnyAsync(p => p.Slug == service.Slug))
                {
                    ModelState.AddModelError("Slug", "Bu slug zaten kullanılıyor.");

                    return View(service);
                }
                if (Image is not null) service.Image = await FileHelper.FileLoaderAsync(Image);
                service.Faqs = faqs;
                ApplyAutoSeo(service, faqs);
                _context.Add(service);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(service);
        }

        // GET: admin/Services/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services
                .Include(s => s.Faqs)
                .FirstOrDefaultAsync(s => s.Id == id);
            if (service == null)
            {
                return NotFound();
            }
            return View(service);
        }

        // POST: admin/Services/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Service service, IFormFile? Image, IFormCollection form)
        {
            if (id != service.Id)
            {
                return NotFound();
            }

            var faqQuestions = form["FaqQuestions"];
            var faqAnswers = form["FaqAnswers"];
            var existingFaqIds = form["ExistingFaqIds"];
            var existingFaqQuestions = form["ExistingFaqQuestions"];
            var existingFaqAnswers = form["ExistingFaqAnswers"];
            var deletedFaqIds = form["DeletedFaqIds"]
                .Select(value => int.TryParse(value, out var faqId) ? faqId : 0)
                .Where(faqId => faqId > 0)
                .ToList();
            var faqs = new List<Faq>();
            var updatedFaqs = new List<Faq>();
            var existingFaqCount = Math.Max(existingFaqIds.Count, Math.Max(existingFaqQuestions.Count, existingFaqAnswers.Count));

            for (var i = 0; i < existingFaqCount; i++)
            {
                if (i >= existingFaqIds.Count || !int.TryParse(existingFaqIds[i], out var faqId) || faqId <= 0)
                {
                    continue;
                }

                if (deletedFaqIds.Contains(faqId))
                {
                    continue;
                }

                var question = i < existingFaqQuestions.Count ? existingFaqQuestions[i]?.Trim() : null;
                var answer = i < existingFaqAnswers.Count ? existingFaqAnswers[i]?.Trim() : null;

                if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(answer))
                {
                    ModelState.AddModelError("", "Mevcut SSS kayıtlarında soru ve cevap alanları boş bırakılamaz.");
                    continue;
                }

                updatedFaqs.Add(new Faq
                {
                    Id = faqId,
                    Question = question,
                    Answer = answer,
                    ServiceId = id
                });
            }

            var faqCount = Math.Max(faqQuestions.Count, faqAnswers.Count);

            for (var i = 0; i < faqCount; i++)
            {
                var question = i < faqQuestions.Count ? faqQuestions[i]?.Trim() : null;
                var answer = i < faqAnswers.Count ? faqAnswers[i]?.Trim() : null;

                if (string.IsNullOrWhiteSpace(question) && string.IsNullOrWhiteSpace(answer))
                {
                    continue;
                }

                if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(answer))
                {
                    ModelState.AddModelError("", "SSS eklemek için soru ve cevap alanlarını birlikte doldurun.");
                    continue;
                }

                faqs.Add(new Faq
                {
                    Question = question,
                    Answer = answer,
                    ServiceId = id
                });
            }

            if (!ModelState.IsValid)
            {
                service.Faqs = await _context.Faqs
                    .Where(f => f.ServiceId == id)
                    .ToListAsync();
                return View(service);
            }
            if (await _context.Services.AnyAsync(p => p.Slug == service.Slug && p.Id != service.Id))
            {
                ModelState.AddModelError("Slug", "Bu slug zaten kullanılıyor.");
                service.Faqs = await _context.Faqs
                    .Where(f => f.ServiceId == id)
                    .ToListAsync();
                return View(service);
            }
            var dbService = await _context.Services.FirstOrDefaultAsync(x => x.Id == id);
            if (dbService is null)
            {
                return NotFound();
            }

            if (Image is not null)
            {
                if (!string.IsNullOrEmpty(dbService.Image))
                {
                    FileHelper.DeleteFile(dbService.Image);
                }
                dbService.Image = await FileHelper.FileLoaderAsync(Image);
            }
            dbService.Title = service.Title;
            dbService.Description = service.Description;
            dbService.Slug = service.Slug;
            dbService.Keywords = service.Keywords;
            dbService.MetaDescription = service.MetaDescription;
            dbService.MetaTitle = service.MetaTitle;
            dbService.IsHome = service.IsHome;
            ApplyAutoSeo(dbService, updatedFaqs.Concat(faqs));
            if (deletedFaqIds.Any())
            {
                var deletedFaqs = await _context.Faqs
                    .Where(f => f.ServiceId == id && deletedFaqIds.Contains(f.Id))
                    .ToListAsync();

                _context.Faqs.RemoveRange(deletedFaqs);
            }
            if (updatedFaqs.Any())
            {
                var updatedFaqIds = updatedFaqs.Select(f => f.Id).ToList();
                var dbFaqs = await _context.Faqs
                    .Where(f => f.ServiceId == id && updatedFaqIds.Contains(f.Id))
                    .ToListAsync();

                foreach (var dbFaq in dbFaqs)
                {
                    var updatedFaq = updatedFaqs.First(f => f.Id == dbFaq.Id);
                    dbFaq.Question = updatedFaq.Question;
                    dbFaq.Answer = updatedFaq.Answer;
                }
            }
            if (faqs.Any())
            {
                _context.Faqs.AddRange(faqs);
            }
            _context.Update(dbService);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Services", new { area = "Admin" });
        }

        // GET: admin/Services/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var service = await _context.Services
                .Include(s => s.Faqs)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (service == null)
            {
                return NotFound();
            }

            return View(service);
        }

        // POST: admin/Services/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var service = await _context.Services.FindAsync(id);
            if (service != null)
            {
                FileHelper.DeleteFile(service.Image);
                _context.Services.Remove(service);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ServiceExists(int id)
        {
            return _context.Services.Any(e => e.Id == id);
        }

        private static void ApplyAutoSeo(Service service, IEnumerable<Faq> faqs)
        {
            var faqContent = string.Join(" ", faqs.Select(x => $"{x.Question} {SeoHelper.CleanText(x.Answer)}"));
            var metadata = SeoHelper.Generate(
                service.Title,
                $"{service.Description} {faqContent}",
                new[] { service.Title, service.Description, faqContent },
                service.MetaTitle,
                service.MetaDescription,
                service.Keywords);

            service.MetaTitle = metadata.Title;
            service.MetaDescription = metadata.Description;
            service.Keywords = metadata.Keywords;
        }
    }
}
