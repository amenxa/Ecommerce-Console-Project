using Ecommerce.Helper;
using Ecommerce.Models;

namespace Ecommerce.Services
{
    internal class AuthenticationService
    {   
      static  User _user { get; set; }
        public AuthenticationService(User user)
        {
            _user = user;
        }
        public static User signIn(List<User> users)
        {
            bool isCountie = true;
            while (isCountie)
            {
                Console.WriteLine("Enter Your Email , Please");
                string email = Console.ReadLine();
                _user = users.SingleOrDefault(user => user.Email == email, null);

                if (OperationValidation.validateEmail(email: email, isExists: _user != null))
                {
                    while (isCountie)
                    {
                        Console.WriteLine("Enter Your Password ");
                        string password = Console.ReadLine();
                        if (OperationValidation.validatePassword(password, false, isMatched: _user.Password == password))
                        {
                            isCountie = false;
                            Console.WriteLine("Sign In is Successed");
                        }
                    }
                }
            }
            return _user;
        }
        public static Customer signUp(List<User> customers)
        {
            Customer customer = new Customer();
           
            bool isLooping = true;
            Console.WriteLine("Enter Your Name , Please");
            string name = Console.ReadLine();
            while (isLooping)
            {

                Console.WriteLine("Enter Your Email , Please");
                string email = Console.ReadLine();
                if (OperationValidation.validateEmail(email, isExists: customers.SingleOrDefault(c => c.Email == email) != null, isSignUp: true))
                {
                    customer.Email = email;
                    customer.Name = name;
                    while (isLooping)
                    {
                        Console.WriteLine("Enter Your New Passwword : (Length should be > 8 )");
                        string password = Console.ReadLine();
                        if (OperationValidation.validatePassword(password, true))
                        {
                            Console.WriteLine("Enter Your BirthDate : (DD/MM/YYYY)");
                            string birthOfDate = Console.ReadLine();
                            Console.WriteLine("Now , Information Your Card (Visa or MasterCard ..etc) for pay");
                            CardInformation cardInformation = new CardInformation();
                            Console.WriteLine("Enter Holder Name on the card");
                            cardInformation.holderName = Console.ReadLine();
                            Console.WriteLine("Enter Card Number on the card");
                            cardInformation.numberCard = Console.ReadLine();
                            Console.WriteLine("Enter type of card");
                            cardInformation.typeOfCard = Console.ReadLine();
                            Console.WriteLine("Enter The Expair Date on the card");
                            cardInformation.expairDate = Console.ReadLine();
                            Console.WriteLine("Enter Three number on the back card");
                            cardInformation.cvvNumber = int.Parse(Console.ReadLine());
                            customer.Password = password;
                            customer.dateOfBirth = birthOfDate;
                            customer.cardInformation = cardInformation;
                            isLooping = false;
                        }
                    }
                }
                if (!isLooping)
                {
                    Console.WriteLine("Thank you for sign up in us Store");
                    customers.Add(customer);
                }
            }
            return customer;
        }

        

        public static void signOut(User user,ProductService productService, OrderService orderService , List<User> users)
        {
            user = null;
            Console.Clear();
            Program.StartApp(productService, orderService, users);
        }
    }
}
