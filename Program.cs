using Ecommerce.Models;
using Ecommerce.Services;

namespace Ecommerce
{
    internal class Program
    {
        public static void StartApp(ProductService productService, OrderService orderService, List<User> users)
        {
            User user;
            Console.WriteLine("Do Have An Account ? (y/n)");
            char input = char.Parse(Console.ReadLine());
            if(input == 'y')
            {
                user = AuthenticationService.signIn(users);
                if (user.access() == Role.Customer) 
                {
                    CustomerService customer = new CustomerService(productService, orderService, users);
                    customer.startApp((Customer)user);
                }
                else
                {
                    EmployeeService employee = new EmployeeService(productService, orderService, users);
                    employee.startApp((Emplyee)user);
                }
            }
            else
            {
                user = AuthenticationService.signUp(users);
                CustomerService customer = new CustomerService(productService, orderService, users);
                customer.startApp((Customer)user);
            }
        }

        static void Main(string[] args)
        {
            ProductService productService = new ProductService();
            productService.AddProduct(new Product("IPhone 15","This is Newest Fron Apple",1500,50, "Apple"));
            productService.AddProduct(new Product("IPhone 16","This is Newest Fron Apple",1000,50, "Apple"));
            productService.AddProduct(new Product("IPhone 17","This is Newest Fron Apple",1500,50, "Apple"));
            productService.AddProduct(new Product("Sumsong s25","This is Newest Fron Sumsong",1000,50, "Sumsong"));
            productService.AddProduct(new Product("Sumsong s25 Ultra","This is Newest Fron Sumsong",1500,50, "Sumsong"));

            Customer customer1 = new Customer();
            customer1.Name = "omar.Customer";
            customer1.Email = "omar@gmail.com";
            customer1.Password = "12345678";
            customer1.dateOfBirth = "27/06/2000";
            Emplyee employee1 = new Emplyee();
            employee1.Name = "omar.Emp";
            employee1.Email = "omar1@gmail.com";
            employee1.Password = "12345678";

            List<User> users = [customer1, employee1];

            OrderService orderService = new OrderService();

            StartApp(productService,orderService,users);
        }
    }
}
