using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2_NullOperations
{
    internal class NullOperations
    {
        public void PerformNullChecks()
        {
            // Declearing a variable username
            string username = null;

            // Using the Ternary Operator (? :)
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Using the Null-Coalescing Operator (??)
            Console.WriteLine(username ?? "Username is not available (checked using ??)");

            // Using the Null-Coalescing Assignment Operator (??=)
            username ??= "Yuna";

            // Printing value
            Console.WriteLine("Updated username: " + username);
        }
    }
}
