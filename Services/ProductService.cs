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
        private List<Product> products = new List<Product>();

        public void AddProduct(string name, double price, string description)
        {
            Product newProduct = new Product(name, price, 1);
            products.Add(newProduct);
            Console.WriteLine("Product added successfully.");
        }

        public void UpdateProduct(int id, double price, string description)
        {
            Product product = products.Find(p => p.Id == id);
            if (product != null)
            {
                product.price = price;
                product.Description = description;
                Console.WriteLine("Product updated successfully.");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public void DeleteProduct(int id)
        {
            Product product = products.Find(p => p.Id == id);
            if (product != null)
            {
                products.Remove(product);
                Console.WriteLine("Product deleted successfully.");
            }
            else
            {
                Console.WriteLine("Product not found.");
            }
        }

        public void SearchProduct(string name)
        {
            var result = products.FindAll(p => p.Name.Contains(name));
            Console.WriteLine("Search Results:");
            foreach (var product in result)
            {
                Console.WriteLine($"{product.Id} - {product.Name} - {product.price} - {product.Description}");
            }
        }

        public void DisplayProducts()
        {
            Console.WriteLine("Product List:");
            foreach (var product in products)
            {
                Console.WriteLine($"{product.Id} - {product.Name} - {product.price} - {product.Description}");
            }
        }
    
}
}
