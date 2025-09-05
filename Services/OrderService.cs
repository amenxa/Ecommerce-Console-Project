using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Services
{
    public class OrderService : Order
    {
       
        List<Order> orders = new List<Order>();
        
        public void AddOrderForCustomer(Order order , Customer Spasificustomer )
        {
            order.customer = Spasificustomer;
            orders.Add(order);
            order.getBill();
        }
        public void ShowAllOrders()
        {
            foreach (var order in orders)
            {
                Console.WriteLine($"Order Id : {order.Id} , Order Name : {order.Name} , Order Description : {order.Description} , Customer Name : {order.customer.Name} , Customer Type : {order.customer.type}");
                int i = 0;
                foreach (var product in order.products)
                {
                    Console.WriteLine($"{++i}. Product Id : {product.Id} , Product Name : {product.Name} , Product Price : {product.price} , Product Quantity : {product.quantity}");
                }
            }
        }
    }
}
