using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce
{
    abstract class Discount
    {
        public abstract double getdiscount(double price, double discount);
    }

     class AmountDiscount : Discount
{
        public override double getdiscount(double price,double discount)
        {
            return  price - discount;
        }

       
    }
     class PersantageDiscount : Discount
{
        public override  double getdiscount(double price, double discount)
        {
            return price - (price * (discount / 100));
        }
    }
     class NoDiscount : Discount
{
        public override double getdiscount(double price,double discount)
        {
            return price;
        }
    }
    internal class DiscountOperation
    {
        public static double getdiscount(double price)
        {
            Discount discount;
            double finalDiscount = 0;
            Console.WriteLine("Do Have Discount ? (y/n)");
            char answer = char.Parse(Console.ReadLine());
            if(answer == 'y')
            {
                Console.WriteLine("Enter What type Discount ?");
                Console.WriteLine("1. Amount Discount ");
                Console.WriteLine("2. Persantage Discount ");
                int input = int.Parse(Console.ReadLine());
                switch (input) 
                {
                    case 1:
                        {
                            discount = new AmountDiscount();
                          finalDiscount =  discount.getdiscount(price, getDiscountFromCustomer());
                            break;
                        }
                    case 2:

                        {
                            discount = new PersantageDiscount();
                         finalDiscount =   discount.getdiscount(price, getDiscountFromCustomer());
                            break;
                        }

                }
            }
            else
            {
                discount = new NoDiscount();
              finalDiscount =  discount.getdiscount(price,0);
            }
            return finalDiscount;
        }

       private static int getDiscountFromCustomer()
        {
            Console.WriteLine("How much Discount ?");
            int discount = int.Parse(Console.ReadLine());
            return discount;
        }
    }
}
