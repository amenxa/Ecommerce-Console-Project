using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eccomese.Services
{
    internal class ProductService

    {
        private Dictionary<int, Product> products = new Dictionary<int, Product>();//THE SERVICE NEED ID SO I THINK USE DICTIONARY GOOD EXACTLY WHEN WE USE ID 

        public void addProd(String name, double price, int quantity, string description = " ", string category = " ")
        {
            Product product = new Product(name, price, quantity, description, category);
            products.Add(product.Id, product);
            Console.WriteLine($"Product {name} with ID {product.Id} added successesfuly");

        }

        public void updatePro(int id, double price = -1, int qauntity = -1, String description = null, String category = null)
        {
            if (!products.ContainsKey(id))
            {
                Console.WriteLine("Product that you asked about did not found!!");

            }
            Product product = products[id];
            if (price >= 0) product.price = price;
            if (qauntity >= 0) product.quantity = qauntity;
            if (description != null) product.Description = description;

            Console.WriteLine($"Product with name {product.Name} update successfully ");



        }

        public void deletePro(int id)
        {
            if (!products.ContainsKey(id))
            {
                Console.WriteLine($"Product with ID {id} not found ");

            }
            Product product = products[id];
            products.Remove(id);
            Console.WriteLine($"Product {product.Name} deleted successfully");

        }

        public Product searchPro(int id , string name)
        {
            Product product = null; 
            if(id >= 0 )
            {
                if (products.ContainsKey(id))
                {
                    product = products[id];
                }
            }

             else if (!string.IsNullOrEmpty(name))
                {
                    product = products.Values.FirstOrDefault(p => p.Name.ToLower() == name.ToLower());
                }
            if (product == null)
            {
                Console.WriteLine("Product not found");
                return null;
            }
            Console.WriteLine($"we found the Product that you asked about with : ID: {product.Id} or Name: {product.Name} his info is : \n Price: {product.price}  Quantity: {product.quantity}  Description : {product.Description}  Category : {product.category } ");
            return product;
             
        }

        public void displayPro()
        {
            if (!products.Any())
            {
                Console.WriteLine("No products available here!!!");
                return;
            }

            Console.WriteLine("\nProduct List:");
            foreach (var product in products.Values)
            {
                Console.WriteLine($"ID: {product.Id}, Name: {product.Name}, Price: {product.price}, Quantity: {product.quantity}, Description: {product.Description}, Category: {product.category}");
            }
        }


    }
}
