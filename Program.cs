using Ecommerce.Models;
using Ecommerce.Services;
using System;

namespace Ecommerce
{
    public class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer("heba","hebaHeasham@gmail.com","1234",CustomerType.Vip);
            CustomerService customerService = new CustomerService();
            Product product1 = new Product("Laptop", 15000, 1);
            Product product2 = new Product("Apple HeadPhone", 10000, 2);
            Order order = new Order("Electronics");
            OrderService orderService = new OrderService();
            ProductServicecs productServicecs = new ProductServicecs();
            order.products.Add(product1);
            order.products.Add(product2);
            //productServicecs.AddProduct(product1);
            //productServicecs.AddProduct(product2);
            //productServicecs.apdateProduct(200, product2);  
            //productServicecs.DeleteProduct(200, product2);
            //productServicecs.SearchProduct(1, "Laptop");    

            //customerService.AddNewLoginCustomer(customer);
            //customerService.VerifyCustomerlogin(customer);

            //orderService.AddOrderForCustomer(order, customer);

            //customerService.AddNewOrder(customer,order);
            //customerService.AddNewOrder(customer,order);


        }
    }
}
