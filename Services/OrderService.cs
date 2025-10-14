using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class OrderService
    {
        List<Order> orders;
        static int idCount = 1;
        public OrderService() {
            orders = new List<Order>();
        }

        public void getBill(User customer , List<Product> products)
        {
            Console.WriteLine($"The Bill for Customer {customer.Name}   : ");
            int i = 0;
            double totalToPay = 0;
            foreach (var item in products)
            {
                totalToPay += item.price;
                Console.WriteLine($"{++i}.Product with name {item.Name} with Id #{item.Id} with price {item.price} ");
            }
            double discount = DiscountOperation.getdiscount(totalToPay);
            Console.WriteLine($"Total Price : {totalToPay}");
            Console.WriteLine($"your Final Total after discount is : {discount}");
        }
        public Order PlaceOrder(Customer customer,List<Product> productsOrder,bool isNew)
        {
           Order order = new Order();
           
                idCount *= 15151515;
                idCount %= 200;
                order.Id = idCount;            

          foreach (Product product in productsOrder)
            {
                product.quantity--;
            }
            order.products = productsOrder;
            order.crateAt = DateTime.Now;
            order.updateAt = DateTime.Now;
            order.stateOrder = StateOrder.Pending;
            orders.Add(order);  
            customer.orders.Add(order);
            order.customer = customer;

            
        return order;
        }
        public void updateOrder(Order order)
        {
            Order oldOrder = orders.FirstOrDefault(o => o.Id == order.Id);
            order.updateAt = DateTime.Now;
            oldOrder = order;
        }
        public List<Order> GetOrders(Func<Order,bool> fillter) 
        {
            return orders.Where(fillter).ToList();
        }
    }
}
