using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class CustomerService 
    {
        public CustomerService()
        {

            CustomerDic = new Dictionary<string, Customer>();
        }
        public DateTime createAt { get; set; }
        Dictionary<string, Customer> CustomerDic;
        string CheckTheEmail;
        public Customer IsNewCustomer(string Email)
        {
            CheckTheEmail = Email.ToLower();
            if (CustomerDic.TryGetValue(CheckTheEmail, out Customer customer))
            {
                Console.WriteLine("You Have A Account ");
                return customer;
            }
            else
            {
                Console.WriteLine("You Dont Have a Account ");
                return null;
            }
        }
    public void CreateAcc(string Email, string Name, string Password)
        {
            CheckTheEmail=Email.ToLower();
            Customer SignNewCustomer = new Customer(Name, Email, Password);
            CustomerDic[CheckTheEmail] = SignNewCustomer;
            createAt = DateTime.Now;
            
                Console.WriteLine($"The Customer With Name : {SignNewCustomer.Name} | With Email : {SignNewCustomer.Email}\nHas Been Created Successfully");
            
        }
    }
}
