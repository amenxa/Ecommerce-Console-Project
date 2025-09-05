using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    public class ProductServicecs : Product 
    {
        List<Product> productS = new List<Product>();
        public void AddProduct(Product product) 
        {
            productS.Add(product);
        }
        public void apdateProduct(int id, Product newProduct) 
        {
            if(id == 200 && newProduct.Name == "Apple HeadPhone")
            {
                Console.WriteLine($"If you want to update of Quantity for {newProduct.Name} please enter number 1 :");
                
                Console.WriteLine($"If you want to update of Price for {newProduct.Name} please enter number 2 :");
                
                Console.WriteLine($"If you want to update of Description for {newProduct.Name} please enter number 3 :");

                int number = Convert.ToInt32(Console.ReadLine());

                if(number == 1)
                {
                    Console.WriteLine("Enter new Quantity :");
                    int newQuantity = Convert.ToInt32(Console.ReadLine());
                    newProduct.quantity = newQuantity;
                    Console.WriteLine($"The Quantity for {newProduct.Name} updated to {newProduct.quantity}");
                }
                else if(number == 2)
                {
                    Console.WriteLine("Enter new Price :");
                    double newPrice = Convert.ToDouble(Console.ReadLine());
                    newProduct.price = newPrice;
                    Console.WriteLine($"The Price for {newProduct.Name} updated to {newProduct.price}");
                }
                else if (number == 3)
                {
                    Console.WriteLine("Enter new Description :");
                    string newDescription = Console.ReadLine();
                    newProduct.Description = newDescription;
                    Console.WriteLine($"The Description for {newProduct.Name} updated to {newProduct.Description}");
                }
            }
        }
        public void DeleteProduct(int id , Product product) 
        {
            var nameOfProduct = productS.Where(p => p.Name == product.Name).FirstOrDefault();
            if (productS.Contains(nameOfProduct))
            {
                productS.RemoveAll(p => p.Id == id && p.Name == product.Name);
                Console.WriteLine($"The product has been deleted");

            }
            else
            {
                 Console.WriteLine($"The Product is Not Found"); 
            }
        }
        public void SearchProduct(int id, string productName)
        {
            bool f = false;
            foreach (var product in productS)
            {
                if (product.Id == id && product.Name == productName)
                {
                    f = true;
                }
            }
            if (f)
            {
                Console.WriteLine($"The Product with Id : {id} and Name : {productName} is Found.");
            }
            else
            {
                Console.WriteLine($"The Product with Id : {id} and Name : {productName} is Not Found.");
            }
        }
        public void ShowProducts()
        {
            foreach(var product in productS)
            {
                Console.WriteLine($"Id : {product.Id} , Name : {product.Name} , Price : {product.price} , " +
                    $"Quantity : {product.quantity} , Descripthion : {product.Description}");
            }
        }
    }
}
