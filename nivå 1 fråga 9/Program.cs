using System;

namespace Nivå_1_fråga_9
{
    class Program
    {
        static void Main(string[] args)
        {
            int triangel = 4;
            for (int i = 1; i <= triangel; i++)
                            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }
        }
    }
}
