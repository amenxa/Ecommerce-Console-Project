using Ecommerce.Models;

namespace Ecommerce.Helper
{
    internal class Utils
    {
        public static void printProduct(List<Product> products, string stateOrder = null)
        {
            foreach (Product product in products)
            {
                Console.WriteLine($"ID # {product.Id} | Name : {product.Name} | Category : {product.category} | Price : {product.price} {(stateOrder != null ? "** " + stateOrder : "")}");
            }
        }

        public static void printOrders(List<Order> orders) 
        {
            int prevoisItem = -1;
            for(int count = 0;count < orders.Count;  count++)
            {
                Console.WriteLine($"Pre {prevoisItem} :: count {count}");
                if(orders[count].customer.Id != orders[prevoisItem == -1?0:prevoisItem].customer.Id||count == 0)
                {
                Console.WriteLine($"Customer Name : >> {orders[count].customer.Name} <<");
                }
                Console.WriteLine($"{count+1} ||#{orders[count].Id} || Date : {orders[count].updateAt} ");
                printProduct(orders[count].products, orders[count].stateOrder.ToString());
                prevoisItem++;
            }
        }
    }
}