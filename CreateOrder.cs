using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Models;

namespace Ecommerce
{
    internal class CreateOrder : Order
    {
        public Order createorder(int id, string name)
        {
            return new Order { Id = id, Name = name };
        }

    }
}
