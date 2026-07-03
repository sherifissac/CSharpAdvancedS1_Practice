namespace CSharpAdvancedS1_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {

           string userInput = "(123) 456-7890";
            if (userInput.IsValidPhoneNumber())
            {
                Console.WriteLine("valid number.");
            }
            else
            {
                Console.WriteLine("invalid Phone number.");
            }
        }

    }

    public static class StringExiensions
    {
        public static bool IsValidPhoneNumber(this string phoneNumber)
        {
            // Phone Number Validation
            if(string.IsNullOrEmpty(phoneNumber) || phoneNumber.Length != 10)
            {
                return false;
            }
            else 
            {
                return true;
            }
            
        }
    }
}
