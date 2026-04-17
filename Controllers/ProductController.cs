using Microsoft.AspNetCore.Mvc;
using ParakosaMOTO.Models;

namespace ParakosaMOTO.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            var products = new List<Product>
            {
                new Product
                {
                    Id = 1,
                    Name = "Yamaha R1",
                    Price = 25000,
                    Description = "High-performance sport motorcycle with powerful engine.",
                    Picture = "/img/products/YamahaR1.jfif"
                },
                new Product
                {
                    Id = 2,
                    Name = "Honda CBR600RR",
                    Price = 18000,
                    Description = "Lightweight sport bike with excellent handling.",
                    Picture = "/img/products/cbr600.jpg"
                },
                new Product
                {
                    Id = 3,
                    Name = "Kawasaki Ninja ZX-6R",
                    Price = 17000,
                    Description = "Aggressive design with strong acceleration.",
                    Picture = "/images/products/ninja.jpg"
                },
                new Product
                {
                    Id = 4,
                    Name = "BMW S1000RR",
                    Price = 30000,
                    Description = "Premium superbike with advanced technology.",
                    Picture = "/images/products/bmw.jpg"
                }
            };

            return View(products);
        }
    }
}