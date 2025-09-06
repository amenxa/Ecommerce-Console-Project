using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eccomese.Services
{
    internal class OrderService
    {
        private Dictionary<int, Order> orders = new Dictionary<int, Order>();


       
        public void creatOrder(Customer customer, List<Product> products, String name = " ", String descreption = " ")
        {
            if (customer == null)
            {
                Console.WriteLine("Invalid customer");
            }
            else if (!products.Any())
            {
                Console.WriteLine("No product");
            }

            Order order = new Order(name, customer, DateTime.Now, DateTime.Now, descreption)
            {
                products = products
            };

            orders.Add(order.Id, order);
            customer.orders.Add(order);
            Console.WriteLine($"Order {order.Id} creat for customer {customer.Name}");


        }
        public void displayOrder()
        {
            if (!orders.Any())
            {
                Console.WriteLine("No orders available!");
                return;
            }

            Console.WriteLine("Order List:");
            foreach (var order in orders.Values)
            {
                Console.WriteLine($"Order ID: {order.Id}, Customer: {order.customer.Name}, Created: {order.creatAt}");
                order.getBall();
            }
        }
    }
} 
