using Microsoft.AspNetCore.Mvc;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Entities;
using OzlemGurbuzNazli.Models;
using OzlemGurbuzNazli.Tools;

namespace OzlemGurbuzNazli.Controllers
{
    public class ContactController : Controller
    {
        private const string SecurityAnswerSessionKey = "ContactFormSecurityAnswer";
        private readonly DatabaseContext _context;

        public ContactController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("iletisim")]
        public IActionResult Index()
        {
            var setting = DataRequestModel.SiteSetting;
            SeoHelper.Apply(
                this,
                "İletişim",
                $"{setting.Address} {setting.Phone} {setting.Email} randevu ve iletişim",
                new[] { "iletişim", "randevu", setting.Address, setting.Phone, setting.Email });

            SetSecurityQuestion();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Send(ContactForm contactForm, int? securityAnswer, string? website)
        {
            if (!string.IsNullOrWhiteSpace(website))
            {
                return Json(new { success = false, message = "Form gönderimi doğrulanamadı." });
            }

            var expectedAnswer = HttpContext.Session.GetInt32(SecurityAnswerSessionKey);
            if (!expectedAnswer.HasValue || securityAnswer != expectedAnswer.Value)
            {
                SetSecurityQuestion();
                return Json(new
                {
                    success = false,
                    message = "Güvenlik sorusunun cevabı hatalı.",
                    securityQuestion = ViewBag.SecurityQuestion
                });
            }

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .SelectMany(x => x.Value!.Errors.Select(error => error.ErrorMessage))
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct()
                    .ToList();

                return Json(new
                {
                    success = false,
                    message = errors.Count > 0 ? string.Join("<br>", errors) : "Lütfen form alanlarını kontrol edin."
                });
            }

            contactForm.CreateDate = DateTime.Now;
            _context.ContactForms.Add(contactForm);
            await _context.SaveChangesAsync();

            SetSecurityQuestion();
            return Json(new
            {
                success = true,
                message = "Mesajınız başarıyla gönderildi. En kısa sürede sizinle iletişime geçeceğiz.",
                securityQuestion = ViewBag.SecurityQuestion
            });
        }

        private void SetSecurityQuestion()
        {
            var firstNumber = Random.Shared.Next(2, 10);
            var secondNumber = Random.Shared.Next(2, 10);

            HttpContext.Session.SetInt32(SecurityAnswerSessionKey, firstNumber + secondNumber);
            ViewBag.SecurityQuestion = $"{firstNumber} + {secondNumber} kaç eder?";
        }
    }
}
