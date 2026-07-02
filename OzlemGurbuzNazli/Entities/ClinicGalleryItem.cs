using System.ComponentModel.DataAnnotations;

namespace OzlemGurbuzNazli.Entities
{
    public class ClinicGalleryItem
    {
        public int Id { get; set; }

        [Display(Name = "Başlık")]
        public string? Title { get; set; }

        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Display(Name = "Resim")]
        public string? Image { get; set; }

        [Display(Name = "Sıra")]
        public int DisplayOrder { get; set; }

        [Display(Name = "Yayında")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "Oluşturulma Tarihi")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
