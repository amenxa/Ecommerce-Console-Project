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
        public ProductService()
        {
            products = new List<Product>();

        }
        public List<Product> products { get; set; }

        public void AddNewProdcut(List<Product> products)
        {
            string Desc = null;
            Console.WriteLine($"Enter The Product Name : ");
            string name = Console.ReadLine();
            Console.WriteLine($"Enter The Product Price : ");
            double price = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"Enter The Product Quantity");
            int quantity = int.Parse(Console.ReadLine());
            Product AddNewP = new Product(name, price, quantity, Desc)
            {
                Name = name,
                price = price,
                quantity = quantity
            };
            products.Add(AddNewP);
            Console.WriteLine("The Product Has Been Added ");
        }
        public void UpdateProdcutQ(List<Product> products)
        {

            string name;
            Console.WriteLine($"Enter the Name of Product You Want To Change it ");
            name = Console.ReadLine();
            var UpdatePro = products.FirstOrDefault(p => p.Name == name);
            if (UpdatePro != null)
            {
                Console.WriteLine($"Enter The New Name : ");
                UpdatePro.Name = Console.ReadLine();
                Console.WriteLine($"Enter The New Quantity : ");
                UpdatePro.quantity = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Enter The New Price: ");
                UpdatePro.price = int.Parse(Console.ReadLine());
                Console.WriteLine($"Enter The New Description");
                UpdatePro.Description = Console.ReadLine();
                Console.WriteLine($"Change Hass Suecceful");
            }
            else Console.WriteLine("The Product Not Found");

        }
        public void RemoveProduct(List<Product> products)
        {
            Console.WriteLine("Enter The Product Name You Want To Remove It : ");
            string name = Console.ReadLine();
            var RemoveProduct = products.FirstOrDefault(n => n.Name == name);
            if (RemoveProduct != null)
            {
                products.Remove(RemoveProduct);
                Console.WriteLine($"The Product With Name : {name} Has Deleted");
            }
            else Console.WriteLine("Product Not Found");

        }
        public void SearchForProduct(List<Product> products)
        {
            Console.WriteLine("Enter The Product You Want To Search At :");
            string name = Console.ReadLine() ;
            var SearchForProduct = products.FirstOrDefault(n => n.Name == name);
            if(SearchForProduct != null)
            {
                if(products.Contains(SearchForProduct))
                {
                    Console.WriteLine($"We Found Your Product With name : {name}");
                }
            else Console.WriteLine("We Dont Found This Product");
            }
        }
        public void ShowAllProducts(List<Product> products)
        {
            foreach(Product product in products)
            {
                Console.WriteLine($"Product : {product.Name} | Price :{product.price}| quantity : {product.quantity} ");

            }
        }



    }
}
