using Microsoft.EntityFrameworkCore;
using OzlemGurbuzNazli.Entities;
using System.Reflection;
using System.Reflection.Metadata;

namespace OzlemGurbuzNazli.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<SiteSetting> SiteSettings { get; set; }
        public DbSet<ContactForm> ContactForms { get; set; }
        public DbSet<About> Abouts { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<Faq> Faqs { get; set; }
        public DbSet<ClinicGalleryItem> ClinicGalleryItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Faq>()
                .HasOne(f => f.Service)
                .WithMany(s => s.Faqs)
                .HasForeignKey(f => f.ServiceId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<ClinicGalleryItem>()
                .HasIndex(x => x.DisplayOrder);

            modelBuilder.Entity<User>().HasData(new User
            {
                Id = 1,
                Username = "admin",
                password = "xyz123456"
            });
        }
    }
}
