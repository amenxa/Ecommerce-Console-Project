using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Models
{
    internal class Product
    {
        public static int idcount = 0; 
        public Product(string name ,string discrption ,double price , int quantity , string category ) { 
            this.Name = name;
            this.price = price;
            this.Description = discrption;
            this.quantity = quantity;
            this.CreatAt = DateTime.Now;
            this.category = category;
            Id = ++idcount;
        }

        public DateTime CreatAt { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }

        public int quantity { get; set; }
        public string Description { get; set; }

        public string category { get; set; }
        public double price { get; set; }

    }
}
