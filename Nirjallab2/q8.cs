using System;

namespace Nirjallab2
{
    internal class q8
    {
        public static void Main()
        {
            Console.Write("Enter the number : ");
            int n = int.Parse(Console.ReadLine());

            if (n <= 0)
            {
                Console.WriteLine("Please enter a positive integer.");
                return;
            }

            int a = 0, b = 1;

            if (n >= 1)
                Console.Write(a);

            if (n >= 2)
                Console.Write(" " + b);

            for (int i = 3; i <= n; i++)
            {
                int c = a + b;
                Console.Write(" " + c);
                a = b;
                b = c;
            }

            Console.WriteLine();
            Console.ReadKey();
        }
    }
}
