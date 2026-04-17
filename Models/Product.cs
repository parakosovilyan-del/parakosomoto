using Microsoft.AspNetCore.Mvc;

namespace ParakosaMOTO.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
        public string Picture { get; set; }
        public string Brand { get; set; }
        public string Value { get; set; }

    }

}



