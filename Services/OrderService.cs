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
        public OrderService()
        {
            orders = new List<Order>();
        }
        public static List<Order> orders;
        public static int idOrder = 0;
        public void createOrder(Customer customer, List<Product> products, String name)
        {
            idOrder++;
            Order order = new Order();
            order.customer = customer;
            order.products = products;
            order.Name = name;
            order.Id = idOrder;
            order.createAt = DateTime.Now;
            orders.Add(order);
        }
        public void ShowAll()
        {
            if (orders.Count == 0)
                Console.WriteLine("No order to show");
            else
            {
                Console.WriteLine("Orders List");
                foreach (var order in orders)
                {
                    Console.WriteLine($"Order {order.Name} for customer {order.customer.Name} with {order.products.Count} orders");
                }
            }
        }
    }
}
