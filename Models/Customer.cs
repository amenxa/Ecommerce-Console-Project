using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Models
{
    internal class Customer : User
    {
        public static int idcount = 1;
        public Customer() 
        {
            createAt = DateTime.Now;
            idcount *= 3352;
            idcount %= 1800;
            Id= idcount;
            orders = new List<Order>();
        }
        public CardInformation cardInformation { get; set; }    
        
       public DateTime createAt { get; set; }

        public List<Order> orders { get; set; }

        public string dateOfBirth { get; set; }


        public override Role access()
        {
            return Role.Customer;
        }
    }

    public class CardInformation
    {
        public string holderName;
public string numberCard    ;
public string typeOfCard    ;
public string expairDate    ;
        public int cvvNumber;







    }
}
