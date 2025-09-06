using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    internal class ProductService
    {
        public List<Product> products = new List<Product>();
        public void Add(Product product)
        {
            products.Add(product);
            Console.WriteLine($"Product {product.Name} added");
        }
        public void Update(int id, double price, int quantity, String descrption)
        {
            var product = products.FirstOrDefault(b => b.Id == id);
            if (product == null)
                Console.WriteLine("Product not found");
            else
            {
                product.price = price;
                product.quantity = quantity;
                product.Description = descrption;
                Console.WriteLine($"Product {product.Name} updated");
            }
        }
        public void Delete(int id)
        {
            var product = products.FirstOrDefault(b => b.Id == id);
            if (product == null)
                Console.WriteLine("Product not found");
            else
            {
                products.Remove(product);
                Console.WriteLine($"Product {product.Name} deleted");
            }
        }
        public void Search(String name)
        {
            var product = products.FirstOrDefault(b => b.Name == name);
            if (product == null)
                Console.WriteLine("Product not found");
            else
                Console.WriteLine($"Product {product.Name} founded");
        }
        public void ShowAll()
        {
            if (products.Count == 0)
                Console.WriteLine("No product to show");
            else
            {
                Console.WriteLine($"product name         product price");
                foreach (Product product in products)
                {
                    Console.WriteLine($"{product.Name}               {product.price}");
                }
            }
        }
    }
}
