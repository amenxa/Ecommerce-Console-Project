using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    internal class OrderService
    {
        private List<Order> orders = new List<Order>();

        public void CreateOrder(Customer customer, List<Product> products)
        {
            Order newOrder = new Order { customer = customer, products = products };
            orders.Add(newOrder);
            Console.WriteLine("Order created successfully.");
        }

        public void DisplayOrders()
        {
            Console.WriteLine("Order List:");
            foreach (var order in orders)
            {
                Console.WriteLine($"Order ID: {order.Id}, Customer Name: {order.customer.Name}");
                foreach (var item in order.products)
                {
                    Console.WriteLine($"ProductName: {item.Name}");

                }
            }
        }
    }
}
