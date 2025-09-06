using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class CustomerService
    {
       private List<Customer> customers = new List<Customer>();


        public void AddCustomer(Customer customer)
        {
            foreach (var c in customers)
            {
                if (c.Id == customer.Id)
                {
                    Console.WriteLine("the customer already exists");
                    return;
                }

                if (c.Email == customer.Email)
                {
                    Console.WriteLine("the customer email already exists");
                    return;
                }
               
            }

            customers.Add(customer);
            Console.WriteLine("the customer added successfully");
                
        }

        public List<Customer> GetAllCustomers() {  return customers; }
         




	}
}
