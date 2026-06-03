using System.Collections.Generic;
using System.Linq;

namespace CollectionApp.Models
{
    public class Item
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public string Status { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public string ImagePath { get; set; }

        public bool IsSold => Status == "sprzedany";
    }

    public class Collection
    {
        public string Name { get; set; }
        public List<Item> Items { get; set; } = new();
    }
}