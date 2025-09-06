using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce;
namespace Ecommerce.Models
{
    internal class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public Customer customer { get; set; }

        public DateTime crateAt { get; set; }

        public DateTime updateAt { get; set; }

        public List<Product> products { get; set; }
        // !!!!!!!
        
        public void getBill()
        {


            Idiscount discount;

            if (customer.type == CustomerType.Vip)
                discount = new VipDiscount();
            else
                discount = new NormalDiscount();

            double d = discount.getdiscount();



            Console.WriteLine($"the Bill for Customer {customer.Name}   : ");
            int i = 0;
            double totalToPay = 0; 
            foreach (var item in products) 
            {
                totalToPay += item.price;
                Console.WriteLine($"{++i}.Product with name {item.Name} with Id {item.Id} with price {item.price} ");
            }
            Console.WriteLine($"Total Price : {totalToPay}");
            Console.WriteLine($"Your dicount : {discount.getdiscount()}");
            Console.WriteLine($"your final  Total after discount is : {totalToPay- totalToPay* discount.getdiscount()}");

        }

    }
}
