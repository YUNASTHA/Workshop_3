namespace Task5_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Sum from 1 to N
            Console.Write("Enter a number: ");
            int N = Convert.ToInt32(Console.ReadLine());
            int sum = 0;

            for (int i = 1; i <= N; i++)
            {
                sum += i;
            }

            Console.WriteLine("Sum from 1 to " + N + " = " + sum);
            Console.WriteLine(); 


            // Using While Loop
            Console.WriteLine("Printing numbers from 1 to 20 (skip multiples of 4, stop at 15):");

            int num = 1;
            while (num <= 20)
            {
                if (num % 4 == 0)
                {
                    num++;
                    continue; // skip multiples of 4
                }

                if (num == 15)
                {
                    break; // stop when number is 15
                }

                Console.WriteLine(num);
                num++;
            }

            Console.WriteLine(); 


            //Sum of Array 
            int[] numbers = { 5, 10, 15, 20, 25 };
            int total = 0;

            foreach (int value in numbers)
            {
                total += value;
            }

            Console.WriteLine("Sum of array = " + total);
        }
    }
}
