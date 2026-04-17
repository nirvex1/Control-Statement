using System;

namespace Nirjallab2
{
    internal class q2
    {
        public static void Main()
        {
            Console.Write("Enter a number: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number > 0)
            {
                Console.WriteLine($"{number} is Positive.");
            }
            else if (number < 0)
            {
                Console.WriteLine($"{number} is Negative.");
            }
            else
            {
                Console.WriteLine("The number is Zero.");
            }
           
        }
    }
}
