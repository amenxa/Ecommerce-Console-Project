using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class ProductService
    {
        private List<Product> products = new List<Product>();


        public void AddProduct(Product product)
        {
            this.products.Add(product);
            Console.WriteLine($"a new Product {product.Name} has been added");
        }

        public List<Product> UpdateProduct(int indexnum, string description, int quantity, double price)
        {
            if (indexnum >= 0 && indexnum < products.Count)
            {
                products[indexnum].quantity = quantity;
                products[indexnum].price = price;
                products[indexnum].Description = description;
                return products;
            }
            else
            {
                Console.WriteLine($"no products to update at index {indexnum}");
                return products;

            }
        }

        public void DeleteProduct(int indexnum)
        {
            if ( indexnum >= 0 && indexnum < products.Count)
            {
                products.RemoveAt(indexnum);
            }
            else {
                Console.WriteLine($"no product at index {indexnum} found !");
            }
        }

            public Product? FindAProduct(int indexnum)
        {
            if (indexnum >= 0 && indexnum < products.Count)
            {
                return products[indexnum];
            }
            return null;
        }




               public List<Product> GetAllProducts()
        {
            return products;
        }
    }
}
