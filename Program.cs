namespace Assignment_5._2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an Integer: ");
            int.TryParse(Console.ReadLine(), out int result);
            if (result > 0)
            {
                Console.WriteLine("The result is: ");
                PrintResult(result);
            }
            else
            {
                Console.WriteLine("Please enter a positive integer.");
            }
        }
        static void PrintResult(int n)
        {

            if (n > 0)
            {
                Console.Write(n + " ");
                PrintResult(n - 1);
            }
           
        }

    }
}
