using System;

namespace Nirjallab2
{
    internal class q6
    {
        public static void Main()
        {
            Console.WriteLine("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            if (num < 2)
            {
                Console.WriteLine(num + "is not a prime number");
                return;
            }
            bool isprime = true;
            for (int i = 2; i <= num / 2; i++)
            {
                if (num % i == 0)
                {
                    isprime = false;
                    break;
                }
            }
            if (isprime)
            {
                Console.WriteLine(num + "is a prime number");
            }
            else
            {
                Console.WriteLine(num + "is not a prime number");
            }
            Console.ReadKey();
        }
    }
}
         