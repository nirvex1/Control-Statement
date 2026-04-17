using System;

namespace Nirjallab2
{
    internal class q5
    {
        public static void Main()
        {
            Console.Write("Enter a number: ");
            int original = int.Parse(Console.ReadLine());
            int num = original;
            int count = 0;
            int temp = num;
            while (temp > 0)
            {
                temp /= 10;
                count++;

            }
            double sum = 0;
            temp = num;
            while (temp > 0)
            {
                int digit = temp % 10;
                sum += Math.Pow(digit, count);
                temp /= 10;
            }
            if (sum == original)
            {
                Console.WriteLine(+sum + " is a Armstrong Number: ");

            }
            else
            {
                Console.WriteLine(+original + "  is not a Armstrong Number:");

            }
            Console.ReadKey();

        }
    }
}