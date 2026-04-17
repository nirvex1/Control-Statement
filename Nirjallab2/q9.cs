using System;

namespace Nirjallab2
{
    internal class q9
    {
        public static void Main()
        {
            Console.WriteLine("Enter the numbers one by one. Enter a negative number to stop.");
            int sum = 0;

            while (true)
            {
                string input = Console.ReadLine();
                int value;
                if (!int.TryParse(input, out value))
                {
                    Console.WriteLine("Please enter a valid integer.");
                    continue;
                }

                if (value < 0)
                    break;

                sum += value;
            }

            Console.WriteLine("Sum = " + sum);
            Console.ReadKey();
        }
    }
}



