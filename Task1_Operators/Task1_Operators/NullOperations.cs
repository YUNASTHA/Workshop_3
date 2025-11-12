using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1_Operators
{
    internal class NullOperations
    {
        // Method to add the two numbers
        public void Add(int a, int b)
        {
            Console.WriteLine("Sum: " + (a + b));
        }

        // Method to subtract the two numbers
        public void Subtract(int a, int b)
        {
            Console.WriteLine("Difference: " + (a - b));
        }

        // Method to multiply the two numbers
        public void Multiply(int a, int b)
        {
            Console.WriteLine("Product: " + (a * b));
        }

        // Method to divide the two numbers
        public void Divide(int a, int b)
        {
            if (b != 0)
            {
                Console.WriteLine("Quotient: " + ((double)a / b));
            }
            else
            {
                Console.WriteLine("Division by zero is not allowed.");
            }
        }

        // Method to determine if a number is odd or even using the ternary operator
        public void OddEvenFinder(int number)
        {
            string result = (number % 2 == 0) ? "Even Number" : "Odd Number";
            Console.WriteLine(result);
        }
    }
}
