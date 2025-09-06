using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    internal class CustomerService
    {
        public List<Customer> customers = new List<Customer>();
        public void RegisterCustomer()
        {
            Customer customer = new Customer();
            Console.Write("Please enter your name: ");
            customer.Name = Console.ReadLine();
            Console.Write("Please enter your email: ");
            customer.Email = Console.ReadLine();
            customers.Add(customer);
            Console.WriteLine($"New customer {customer.Name} registered successfully");
        }
        public Customer check(String email)
        {
            var customer = customers.FirstOrDefault(x => x.Email == email);
            if (customer == null)
            {
                Console.WriteLine($"This is a new customer");
                RegisterCustomer();
                customer = customers.Last();
            }
            else
                Console.WriteLine($"{customer.Name} is already registered");
            return customer;
        }
        public void AddOrder()
        {
            Console.WriteLine("Enter your email");
            String email = Console.ReadLine();
            var customer = check(email);
            Console.WriteLine("How many products do you want to add?");
            List<Product> products = new List<Product>();
            int count = int.Parse(Console.ReadLine());
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Enter product {i + 1} with name :");
                String Name = Console.ReadLine();
                Console.WriteLine($"Enter product {i + 1} with price :");
                double price = double.Parse(Console.ReadLine());
                Console.WriteLine($"Enter product {i + 1} with quantity :");
                int quantity = int.Parse(Console.ReadLine());
                products.Add(new Product(Name, price, quantity));
            }
            OrderService orderService = new OrderService();
            Console.WriteLine($"Enter the name of the order :");
            String name = Console.ReadLine();
            orderService.createOrder(customer, products, name);
        }
    }
}
