using OzlemGurbuzNazli.Entities;

namespace OzlemGurbuzNazli.Models
{
    public class HomePageViewModel
    {
        public Slider Sliders { get; set; }
        public About About { get; set; }
        public IEnumerable<Service> Services { get; set; }
        public IEnumerable<Blog> Blogs { get; set; }

        public HomePageViewModel()
        {
            Sliders = new Slider();
            About = new About();
            Services = new List<Service>();
            Blogs = new List<Blog>();
        }
    }
}
