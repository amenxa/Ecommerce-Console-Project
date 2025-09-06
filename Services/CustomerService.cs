using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eccomese.Services
{
    internal class CustomerService
    {


        private Dictionary<int, Customer> customers = new Dictionary<int, Customer>();
        private OrderService orderServ;


        // i did not understand the first one or what he want " the way he want that asked him if is new or he need to search to know th new so i did not  write code  "




        public Customer registerCust(string name, string email, string password, string visaInfo, string customerType)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(visaInfo) || string.IsNullOrEmpty(customerType))
            {
                Console.WriteLine(" All customer info must be provid");
                return null;
            }

            CustomerType type = customerType.ToLower() == "vip" ? CustomerType.Vip : CustomerType.Normal;

            Customer customer = new Customer(type)
            {
                Name = name,
                Email = email,
                Password = password,
                visainfo = visaInfo,
                date = DateOnly.FromDateTime(DateTime.Now)
            };

            customers.Add(customer.Id, customer);
            Console.WriteLine($"Customer {name} with ID: {customer.Id} registered successfully ");
            return customer;
        }

        
        public void addOrder(Customer customer, List<Product> products)
        {
            if (customer == null || !products.Any())
            {
                Console.WriteLine("Invalid customer or empty product list!");
                return;
            }

            orderServ.creatOrder(customer, products);
        }
    }
}
