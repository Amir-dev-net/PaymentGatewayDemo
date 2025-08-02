using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MyApp.Namespace
{
    public class Product
    {
        public string Name { get; set; }
        public long PriceInPaise { get; set; } // Stripe uses smallest currency unit (paise)
        public string ImageUrl { get; set; }
    }
    public class ProductModel : PageModel
    {
        public List<Product> Products { get; set; }
       
        public void OnGet()
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            Products = new List<Product>
            {
                new Product { Name = "Wheel Covers", PriceInPaise = 20000, ImageUrl = "https://media.istockphoto.com/id/1398346755/photo/car-plastic-rim.jpg?s=1024x1024&w=is&k=20&c=a4ZOupcKQyaA5-I2lziawkWUUpHBb2JcF7gXTxsOo5w=" },
                new Product { Name = "Seat Covers", PriceInPaise = 35000, ImageUrl = "https://media.istockphoto.com/id/1039113102/photo/covers-for-car-seats-in-store.jpg?s=1024x1024&w=is&k=20&c=ZoOr4mZlXn6Suw3has4P5tKaKA-fTRt49upisinjNSk=" },
                new Product { Name = "Floor Mats", PriceInPaise = 15000, ImageUrl = "https://media.istockphoto.com/id/1287914001/photo/car-inside-passenger-foot-mat.jpg?s=1024x1024&w=is&k=20&c=U8JozK_Bo35865xHZ-KCaDCjzlHA_ELcBNX6qFAsNnI=" },
                new Product { Name = "Car Fresheners", PriceInPaise = 5000, ImageUrl = "https://m.media-amazon.com/images/I/71gOslA5BeL.jpg" },
                new Product { Name = "Car Cleaning Kit", PriceInPaise = 25000, ImageUrl = "https://m.media-amazon.com/images/I/71+fKQLLxXL.jpg" }
            };
        }
    }
}
