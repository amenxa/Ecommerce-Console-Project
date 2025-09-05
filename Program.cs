using Ecommerce.Models;
using Ecommerce.Services;
namespace Ecommerce
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var productService = new ProductService();

            // إضافة منتجات
            productService.AddProduct(new Product("Laptop", 1500, 5));
            productService.AddProduct(new Product("Mouse", 20, 50));

            // حذف منتج بالـ Id
            foreach (var p in productService.GetAllProducts())
            {
                Console.WriteLine($"Id: {p.Id}, Name: {p.Name}, Quantity: {p.quantity}, Price: {p.price}");
            }
            productService.DeleteProduct(1); // رح يحذف اللابتوب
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
