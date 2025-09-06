using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class OrderService : Order
    {
        static int orderc = 0;
       public void CreateOrderForCustomer(Customer customer , Order order)
        {
            customer.orders.Add(order);
            foreach (var item in customer.orders)
            {
                Console.WriteLine($"The Order number {++orderc}.With ID :{item.Id} With Bill : {item.getBill} For The Customer : {customer.Name}");
            }
        }
        public void ShowTheOrders(List<Order>orders)
        {
            int orderc = 0;
            foreach (var item in orders)
            {
                Console.WriteLine($"Order Number :{++orderc}. With ID : {item.Id} With Name : {item.Name},With Descreption : {item.Description} With a Bill : {item.getBill} ");
            }

        }

    }
}
