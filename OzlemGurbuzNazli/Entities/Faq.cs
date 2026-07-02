using System.ComponentModel.DataAnnotations;

namespace OzlemGurbuzNazli.Entities
{
    public class Faq
    {
        public int Id { get; set; }
        [Display(Name = "Soru"), Required(ErrorMessage = "Lütfen bir soru giriniz.")]
        public string Question { get; set; }
        [Display(Name = "Cevap"), Required(ErrorMessage = "Lütfen bir cevap giriniz.")]
        public string Answer { get; set; }
        [Display(Name = "Hizmet")]
        public int? ServiceId { get; set; }
        public Service? Service { get; set; }
    }
}
