using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Models
{

    public enum StateOrder { Completed , Failed , Pending }
    internal class Order
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public Customer customer { get; set; }

        public DateTime crateAt { get; set; }

        public DateTime updateAt { get; set; }

        public List<Product> products { get; set; }
        
        public StateOrder stateOrder { get; set; }
       

    }
}
