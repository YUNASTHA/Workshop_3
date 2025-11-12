namespace Task6_Try_Catch_Finally
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // Task 1:Convert to Integer)
            try
            {
                Console.Write("Enter a number: ");
                string input = Console.ReadLine();

                int number = Convert.ToInt32(input);
                Console.WriteLine("You entered: " + number);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }

            Console.WriteLine();


            // Task 2: Password Validation
            try
            {
                Console.Write("Enter your password: ");
                string password = Console.ReadLine();

                if (password.Length < 6)
                {
                    // Manually throw an exception
                    throw new Exception("Password must be at least 6 characters.");
                }

                Console.WriteLine("Password satisfied the requirement");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
