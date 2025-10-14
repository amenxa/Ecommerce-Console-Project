
namespace Ecommerce.Helper
{
    abstract class Valdiation
    {
        public abstract bool validInformation(string T); 
    }

    class ValidEmail : Valdiation
    {
       
        public override bool validInformation(string email)
        {
            if(email != null && email.Contains("@") && email.Contains(".com"))
            {
             
           return true;
              
         
            }else  return false;
        }
    }

    class ValidPassword : Valdiation
    {
        public override bool validInformation(string password)
        {
            if(password != null && password.Length >= 8)
            {
                return true;
            }else return false;
        }
    }

    class OperationValidation
    {
        public static bool validateEmail(string email, bool isExists = false, bool isSignUp = false)
        {
            ValidEmail validEmail = new ValidEmail();

            bool valdate = validEmail.validInformation(email);
            if (!valdate)
            {
                Console.WriteLine($"{email}, this is not email , Please try again");

            }
            else
            {

                if (!isExists && !isSignUp)
                {

                    Console.WriteLine($"{email} is Not Regestraion in the us store , so please try again sign in by email alaredy reagesiter");
                    valdate = false;
                }
                if (isExists && isSignUp)
                {
                    Console.WriteLine($"{email} is an alaready register in the us store");
                    valdate = false;
                }
            }






            return valdate;
        }
        public static bool validatePassword(string password, bool isSignup, bool isMatched = false)
        {
            ValidPassword validPass = new ValidPassword();
            bool valdate = validPass.validInformation(password);
            if (!valdate && isSignup)
            {
                Console.WriteLine($"{password}, this password is so weak , Please try again");
            }
            else if (!isMatched && !isSignup)
            {
                Console.WriteLine($"{password}, this password is wrong , Please try again");
                valdate = false;
            }
            return valdate;
        }
    }
}
