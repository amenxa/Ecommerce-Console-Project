using Ecommerce.Services;

namespace Program
{
    internal class Ecc
    {
        public static void Choices(int Choice, CustomerService customerService)
        {
            if (Choice == 1)
            {
                Console.WriteLine("Enter The Email : ");
                string Email = Console.ReadLine();
                string EmailCheck = Email.ToLower();
                customerService.IsNewCustomer(EmailCheck);

            }
            else if (Choice == 2)

            {
                Console.WriteLine("Enter Your Email : ");
                string CreateEmail = Console.ReadLine();
                Console.WriteLine("Enter Your Name : ");
                string CreateName = Console.ReadLine();
                Console.WriteLine("Enter The Password");
                string CreatePassword = Console.ReadLine();
                customerService.CreateAcc(CreatePassword, CreateEmail, CreateName);
            }
        }

        public static void Main(string[] args)
        {
                CustomerService customerService = new CustomerService();
            int Choice;
            while (true)
            {
                Console.WriteLine("========  Welcome To Customer Service How We Can Help You ?  ======== ");
                Console.WriteLine($"1-Check If The User Have Account or Not\n2-Create New Account \n3-Make A Order\n4-Exit");
                Choice = int.Parse(Console.ReadLine());
                Choices(Choice, customerService);
                if (Choice == 4)
                    break;
                        }
        }

    }
}
