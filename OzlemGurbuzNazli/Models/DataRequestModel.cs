using OzlemGurbuzNazli.Entities;

namespace OzlemGurbuzNazli.Models
{
    public static class DataRequestModel
    {
        public static SiteSetting SiteSetting { get; set; } = new SiteSetting();
        public static List<Service> Services { get; set; } = new List<Service>();

        public static void ClearData()
        {
            Services = new List<Service>();
            SiteSetting = new SiteSetting();   
        }
    }
}
