using Ecommerce.Helper;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class CustomerService : Utils
    {
        private readonly OrderService _orderService;
        private readonly ProductService _productService;
        private readonly List<User> _customers;

        public CustomerService(ProductService productService, OrderService orderService, List<User> customers) {
            _orderService = orderService;
            _productService = productService;
            _customers = customers ;
        }
        public Customer customer = new Customer();
        public List<Product> productOrder = new List<Product>();

        public void startApp(Customer customer01)
        {
            customer = customer01;
            List<Order> exsistOrder = customer.orders.Where(customerOrder => customerOrder.stateOrder != StateOrder.Completed).ToList();
            foreach (Order order in exsistOrder)
            {
                foreach (Product productOfOrder in order.products)
                {
                    productOrder.Add(productOfOrder);
                }
            }
            mainPage();
        }

      

        public void mainPage()
        {
            Console.Clear();
            Console.WriteLine($"Welcome again .. {customer.Name}");
            Console.WriteLine("1. Show All Products");
            Console.WriteLine("2. Search for product by id");
            Console.WriteLine("3. Search for product by Range Price");
            Console.WriteLine("4. Search for product by Name");
            Console.WriteLine("5. Your Orders");
            Console.WriteLine("6. Sign Out");
            Console.WriteLine("7. Exit");
            listMainPage();
        }

        public void listMainPage()
        {
            int input = int.Parse(Console.ReadLine());
            switch (input)
            {
                case 1: showProducts(); break;
                case 2: getProductsById(); break;
                case 3: getProductsByPrice(); break;
                case 4: getProductsByName(); break;
                case 5: showOrdersCustomer(); break;
                case 6: signOut(); break;
                case 7: Console.WriteLine("You Are Welecome Any Time"); break;
                default: break;
            }
        }

    private void signOut()
        {
            AuthenticationService.signOut(user: customer, _productService, _orderService, _customers);
            productOrder.Clear();
        }

        public void showOrdersCustomer ()
        {
            List<Order> ordersCustomer = customer.orders;
            List<Order> orderCompleted = ordersCustomer.Where(o => o.stateOrder == StateOrder.Completed).ToList();

            Console.WriteLine($"Previous Orders : ");
            for (int i = 0; i < orderCompleted.Count; i++)
            {
                Console.WriteLine($"*{ordersCustomer[i].Id}*");
                printProduct(ordersCustomer[i].products, stateOrder: ordersCustomer[i].stateOrder.ToString());
            }
            Console.WriteLine("_____________________________________________________");
            Console.WriteLine("Next Orders");
            showNewOrdersWidget();

        }

        private void showNewOrdersWidget()
        {
            if (productOrder.Count != 0)
            {
                Console.WriteLine("Your Orders is :");
                printProduct(productOrder);
                Console.WriteLine("1.Place Order");
                Console.WriteLine("0. Back");
                payNow();
            }
            else
            {
                Console.WriteLine("Sorry No Orders yet");
                backButton(true);
            }
        }

        private void payNow()
            {
                int input = int.Parse(Console.ReadLine());
                if (input == 1)
                {
                    _orderService.getBill(customer, productOrder);
                    Console.WriteLine("Enter (1) to Pay Now");
                    int AcceptPay = int.Parse(Console.ReadLine());
                    if (AcceptPay == 1)
                    {
                        foreach (Order order in customer.orders)
                        {
                            if (order.stateOrder != StateOrder.Completed)
                            {
                                order.stateOrder = StateOrder.Completed;
                                foreach (Product product in order.products)
                                {
                                    productOrder.Remove(product);
                                }
                            }
                        }
                        backButton(false);
                    }
                }
                else
                {
                    backButton(false);
                }
            }

        public void showProducts() 
        {
            List<Product> products = _productService.GetProducts(p => true);
            printProduct(products);
            orderingProduct(products);
        }

        public void getProductsByPrice()  
        {
            Console.WriteLine("Enter went product to maxmum price");
            int max = int.Parse(Console.ReadLine()); 
            Console.WriteLine("Enter went product to minmum price");
            int min = int.Parse(Console.ReadLine());
            List<Product> result = _productService.GetProducts(p => p.price >= min && p.price <= max).ToList();
           printProduct(result);
            orderingProduct(result);
            backButton(false);

        }
        public void getProductsById() 
        {
            Console.WriteLine("Please Enter Id Product : ");
            int id = int.Parse(Console.ReadLine());
          Product product =  _productService.getProductById(id);
            productSeracherById(product);
        }
        public void getProductsByName() 
        {
            Console.WriteLine("Please Enter Name Product : ");
            string name = Console.ReadLine();
          List<Product> productResult =  _productService.GetProducts(p => p.Name.Contains(name,StringComparison.CurrentCultureIgnoreCase));
            if (productResult.Count>0)
            {
                printProduct(productResult);
                orderingProduct(productResult);
                backButton(false);
            }
            else 
            {
                Console.WriteLine("Sorry no exists product  ");
            }
        }



        public void productSeracherById(Product product)
        {
            printProduct([product]);
            Console.WriteLine("1. Order Now");
            Console.WriteLine("0. Back");
            int input = int.Parse(Console.ReadLine());
            if (input == 1)
            {
                Console.WriteLine("Product was added to Order List");
                productOrder.Add(product);
                backButton(false);
            }
            else
            {
                backButton(false);
            }
        }

        public void orderingProduct(List<Product> productsResult) 
        {
            Console.WriteLine("Choese one product by ID to Order Now");
            int input = int.Parse(Console.ReadLine());
            Console.WriteLine("Product was added to Order List");
            productOrder.Add(productsResult.SingleOrDefault(p => p.Id == input));
           Order order = _orderService.PlaceOrder(customer, [productsResult.SingleOrDefault(p => p.Id == input)], customer.orders.Count == 0);
            customer.orders = order.customer.orders;
            backButton(false);
        }
        public void backButton(bool visibleButton)
        {
            if (visibleButton)
            {
                Console.WriteLine("0. Back To Main Page");
            int input = int.Parse(Console.ReadLine());
            }
            
            mainPage();
        }
       
    }
}
