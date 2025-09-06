using Ecommerce.Models;
using Ecommerce.Services;
namespace Ecommerce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productService = new ProductService();
            var customerService = new CustomerService();

           
            productService.AddProduct(new Product("Laptop", 1500, 5));
            productService.AddProduct(new Product("Mouse", 20, 50));
            Customer c1 = new Customer(CustomerType.Normal)
            {
                Name = "Mai",
                Email = "mai@example.com",
                visaInfo = "1234-5678-9012"
            };
            customerService.AddCustomer(c1);
            foreach (var c in customerService.GetAllCustomers())
            {
                Console.WriteLine($"Name: {c.Name}, Email: {c.Email}, visaInfo: {c.visaInfo}");
            }

           
            foreach (var p in productService.GetAllProducts())
            {
                Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Quantity: {p.quantity}, Price: {p.price}");
            }
            productService.DeleteProduct(1); 
            Console.WriteLine("----------------------AFTER DELETION");
            foreach (var p in productService.GetAllProducts())
            {
                Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Quantity: {p.quantity}, Price: {p.price}");
            }
            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
