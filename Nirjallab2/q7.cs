using System;

namespace Nirjallab2
{
    internal class q7
    {
        public static void Main()
        {
            Console.WriteLine("Enter a Number : ");
            int num = int.Parse(Console.ReadLine());
            int i = 1;
            int sum = 0;
            do
            {
                if (num % i == 0)
                {
                    sum = sum + i;
                }
                i = i + 1;
            }
            while (i < num);
            if (sum == num)
            {
                Console.WriteLine(+num + " is a perfect Number");
            }
            else
            {
                Console.WriteLine(+num + " is not a Perfect Number");
            }
            Console.ReadKey();
        }
    }
}

