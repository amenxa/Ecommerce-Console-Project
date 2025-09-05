using Ecommerce.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ecommerce.Services
{
    public class CustomerService : Customer
    {
        List<Order> orders;
        List<Customer> customers;
        public CustomerService()
        {
            customers = new List<Customer>();
            orders = new List<Order>();
        }
        public void AddNewLoginCustomer(Customer customer)
        {
           customers.Add(customer);
        }
        public void VerifyCustomerlogin(Customer customer)
        {
            var emailOfCustomer = customers.Where(c => c.Email == customer.Email).FirstOrDefault();
            if (customers.Contains(emailOfCustomer))
            {
                Console.WriteLine($"This customer account has already been contained ");
            }
            else
            {
                Console.WriteLine($"{customer.Name} you don’t have an account , Pleas Login to our Ecommerce System ");
                AddNewLoginCustomer(customer);
                foreach (var cust in customers)
                {
                    Console.WriteLine($" Name : {cust.Name} ,  Email : {cust.Email} , Type : {cust.type}");
                }
            }
        }
        public void AddNewOrder(Customer customer , Order order )
        {
            order.customer = customer;
            order.customer.type = customer.type;
            orders.Add(order);
            order.getBill();    
        }
    }
}
