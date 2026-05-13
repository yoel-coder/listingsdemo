using Listingdemo;

namespace ListingsDemo.web.Models
{
    public class HomeviewModel
    {
        public string message { get; set; }
        public List<Listing> listings { get; set; }
        public User user { get; set; }
    }
}
