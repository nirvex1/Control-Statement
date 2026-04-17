using System;

namespace Nirjallab2
{
    internal class q10
    {
        public static void Main()
        {
            Console.Write("Enter the number: ");
            string input = Console.ReadLine();

            int n;
            if (!int.TryParse(input, out n) || n <= 0)
            {
                Console.WriteLine("Please enter a positive integer.");
                return;
            }

            int i = 1;
        start:
            if (i > n)
            {
                Console.WriteLine();
                Console.ReadKey();
                return;
            }

            int cube = i * i * i;
            Console.WriteLine(i + "^3 = " + cube);
            i = i + 1;
            goto start;
        }
    }
}


