using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Models
{
    public enum CustomerType { Normal, Vip }
    iinternal class Customer : user
    {
        public static int idcount = 1;
        public Customer(CustomerType customerType = CustomerType.Normal)
        {
            type = customerType;
            creatAt = DateTime.Now;
            idcount *= 3352;
            idcount %= 1000;
            Id = idcount;
            orders = new List<Order>(); //اذا بدنا نتعامل مع اي اوردر بنعمل ليست اوف اردر هو ما في جواه ليست اوبجيكت على شان نتعامل معاه مفروض يكون في ريفرنس فاعطيناه ريفرنس نشتغل معاه 

        }

        public string visainfo { get; set; }
        DateTime creatAt { get; set; }

        public List<Order> orders { get; set; }
        public CustomerType type { get; set; }



        public override Role access()
        {
            return Role.Customer;
        }

    }
}
}
