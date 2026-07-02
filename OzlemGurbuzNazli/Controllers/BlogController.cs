using Microsoft.AspNetCore.Mvc;
using OzlemGurbuzNazli.Data;
using OzlemGurbuzNazli.Tools;

namespace OzlemGurbuzNazli.Controllers
{
    public class BlogController : Controller
    {
        private readonly DatabaseContext _context;

        public BlogController(DatabaseContext context)
        {
            _context = context;
        }

        [Route("blog")]
        public IActionResult Index()
        {
            var blogs = _context.Blogs.OrderBy(b => b.CreatedAt).ToList();
            var content = string.Join(" ", blogs.Select(x => $"{x.Title} {SeoHelper.CleanText(x.Description)}"));

            SeoHelper.Apply(
                this,
                "Yazılarım",
                content,
                blogs.Select(x => x.Title));

            return View(blogs);
        }

        [Route("blog/{slug}")]
        public IActionResult Detail(string slug)
        {
            var blog = _context.Blogs.FirstOrDefault(b => b.Slug == slug);
            if (blog is null)
            {
                return NotFound();
            }

            SeoHelper.Apply(
                this,
                blog.Title,
                blog.Description,
                new[] { blog.Title, blog.Description },
                blog.MetaTitle,
                blog.MetaDescription,
                blog.Keywords);

            return View(blog);
        }
    }
}
