using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Models
{
    internal class Order
    {
        using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace eccomese.models
{
    internal class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public Customer customer { get; set; }

        public DateTime creatAt { get; set; }
        public DateTime updatedAt { get; set; }
        public List<Product> products { get; set; }
        // single !!!! solide 
        /*public static  double getdiscount (CustomerType customerType)
        {
            if (customerType == CustomerType.Normal)
                return 0.20;
            else 
                return 0.30;
        }*/
        public void getBall()
        {
            Console.WriteLine($"the Bill for Customer{customer.Name}      :  ");
            int i = 0;
            double TotalToBay = 0;
            foreach (var item in products)
            {
                TotalToBay += item.price;
                Console.WriteLine($"{++i}.Product with name {item.Name} with id {item.Id} with price {item.price} ");
            }
            Console.WriteLine($"Total price {TotalToBay} ");
          
            Console.WriteLine($"Your discount {Discount.getdiscount(customer.type)} ");

            Console.WriteLine($"Your final Total after discount is : {TotalToBay - TotalToBay*Discount.getdiscount(customer.type)}"); 
        }
    
    }
}

        }

    }
}
