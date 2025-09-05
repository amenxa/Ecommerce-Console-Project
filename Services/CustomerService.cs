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


        public void addCustomer(Customer customer)
        {
            this.customers.Add(customer);
           // console.WriteLine($"a customer {customer} has been added");
        }




	}
}
