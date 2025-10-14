using Ecommerce.Helper;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class EmployeeService
    {
        private readonly List<User> _customers;
        private readonly OrderService _orderService;
        private readonly ProductService _productService;

        public EmployeeService(ProductService productService ,OrderService orderService, List<User> customers) 
        {
            _customers = customers;
            _orderService = orderService;
            _productService = productService;
        }

       public  Emplyee userEmployee = new Emplyee();

        public void startApp(Emplyee emplyee01) 
        {
            userEmployee = emplyee01;
            mainPageEmployee();
        }

        public void mainPageEmployee()
        {
            Console.Clear();
            Console.WriteLine($"Welecome >> {userEmployee.Name}");
            Console.WriteLine("1. Show All Product in Store");
            Console.WriteLine("2. Show All Orders Customers");
            Console.WriteLine("3. Add Product");
            Console.WriteLine("4. Update Product");
            Console.WriteLine("5. Delete Product");
            Console.WriteLine("6. Sign Out");
            Console.WriteLine("7. Exit");
            listMainPageForEmployee();

        }

        public void listMainPageForEmployee()
        {
            
            int input = int.Parse(Console.ReadLine());
            switch (input) 
            {
                case 1: showProduct(); break;
                case 2: showAllOrders(); break;
                case 3: addProduct(); break;
                case 4: deleteProduct(); break;
                case 5: updateProduct(); break;
                case 6: signOut(); break;
                default: break;
            }
        }
        public void addProduct()
        {
            
            Console.WriteLine("Enter Name Product :");
            string nameProduct = Console.ReadLine();
            
            Console.WriteLine("Enter Price Product :");
            int priceProduct = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Enter Discraption Product :");
            string discraptionProduct = Console.ReadLine();

            Console.WriteLine("Enter Cateagery Product :");
            string categery = Console.ReadLine();
            
            Console.WriteLine("Enter Quantity Product :");
            int quantityProduct = int.Parse(Console.ReadLine());

            Product newProduct = new Product(nameProduct, discraptionProduct, priceProduct, quantityProduct, categery);

            _productService.AddProduct(newProduct);

            BackTo();

        }
        public void deleteProduct() 
        {
            Console.WriteLine("Delete Product from the List , just Enter Id Product");
            showProduct(false);
            Console.WriteLine("Enter ID Product For Delete :");
            int idProduct = int.Parse(Console.ReadLine());
             _productService.RemoveProduct(idProduct);
            Console.WriteLine("Product is Deleted ");
            BackTo();
        }
        public void updateProduct()
        {
            Console.WriteLine("Update Product from the List , just Enter Id Product");
            showProduct();
            Console.WriteLine("Enter ID Product For Update :");
            int idProduct = int.Parse(Console.ReadLine());
            Product product = _productService.getProductById(idProduct);
            chooesOperation(product);
            bool isUpdated = _productService.UpdateProduct(product);

            Console.WriteLine($"Is Updated {isUpdated}");
            BackTo();
        }

        private static void chooesOperation(Product product)
        {
            Console.WriteLine("What you went edited in this Product :");
            Console.WriteLine("1. Name ");
            Console.WriteLine("2. Description ");
            Console.WriteLine("3. Quantity ");
            Console.WriteLine("4. Price ");
            int updateInput = int.Parse(Console.ReadLine());

            switch (updateInput)
            {

                case 1:
                    {
                        Console.WriteLine("Enter your Update Name:");

                        product.Name = Console.ReadLine();
                        break;
                    }
                case 2:
                    {
                        Console.WriteLine("Enter your Update Description:");

                        product.Description = Console.ReadLine();
                        break;
                    }
                case 3:
                    {
                        Console.WriteLine("Enter your Update Quantity:");

                        product.quantity = int.Parse(Console.ReadLine());
                        break;
                    }
                case 4:
                    {
                        Console.WriteLine("Enter your Update Price:");

                        product.price = int.Parse(Console.ReadLine());
                        break;
                    }
                default:
                    break;
            }
        }

        public void showProduct(bool isVisible = true) 
        {
            Utils.printProduct(_productService.GetProducts(p => true));
           if(isVisible) BackTo();
        }

        public void showAllOrders()
        {
            List<Order> orders = _orderService.GetOrders(p => true);
            if (orders.Count > 0) Utils.printOrders(orders);
            else Console.WriteLine("No Orders Yet");
            BackTo();
        }

        private void signOut() 
        {
            AuthenticationService.signOut(userEmployee,_productService,_orderService,_customers);
        }
        public void BackTo() 
        {
            Console.WriteLine("\n Enter (0) To Back Main Page");
            int back = int.Parse(Console.ReadLine());
            if (back == 0)
            {
            mainPageEmployee();
            }
        }
    }
}
