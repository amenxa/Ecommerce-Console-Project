using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Models
{
    internal class Order
    {
        public Order()
        {
            products = new List<Product>();
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Customer customer { get; set; }
        public DateTime createAt { get; set; }
        public DateTime updateAt { get; set; }
        public List<Product> products { get; set; }
        public DisCount discount { get; set; }
        public void getBill(Idiscount d)
        {
            int i = 0;
            double totalToPay = 0;
            Console.WriteLine($"The Bill For Customer {customer.Name} :");
            foreach (var item in products)
            {
                totalToPay += item.price;
                Console.WriteLine($"{++i}.Product with name {item.Name} with Id {item.Id} with price {item.price}");
            }
            Console.WriteLine($"Total Price : {totalToPay}");
            Console.WriteLine($"Your discount : {discount.getdiscount(d)}");
            Console.WriteLine($"your final  Total after discount is : {totalToPay - totalToPay * discount.getdiscount(d)}");

        }
    }
}
