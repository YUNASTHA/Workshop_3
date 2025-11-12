namespace Task1_Operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Createing the object
            NullOperations op = new NullOperations();

            // Call  the methods
            op.Add(10, 5);
            op.Subtract(10, 5);
            op.Multiply(10, 5);
            op.Divide(10, 5);
            op.OddEvenFinder(7);
            op.OddEvenFinder(10);
            
        }



    }
}
