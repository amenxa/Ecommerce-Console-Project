using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ecommerce.Models
{
    public enum CustomerType {Normal , Vip }
    public class Customer : User
    {
        public Customer (string name, string email, string password,  CustomerType customerType = CustomerType.Normal) 
        {
            Name = name;
            Email = email;
            Password = password;
            //this.date = date;
            createAt = DateTime.Now;
            type = customerType;
            idcount *= 3352;
            idcount %= 1800;
            Id = idcount;
        }
        public static int idcount = 1;
        public Customer(CustomerType customerType = CustomerType.Normal) 
        {
            type = customerType;
            orders = new List<Order>();
        }

        public string visaInfo { get; set; }    
        
        DateTime createAt { get; set; }

        List<Order> orders { get; set; }

        public CustomerType type { get; set; }

        public override Role access()
        {
            return Role.Customer;
        }
    }
}
