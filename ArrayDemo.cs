using System;

namespace dotnetassignments
{
    class ArrayDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- ARRAY -----");

            int[] numbers = { 10, 20, 30, 40, 50 };

            foreach (int n in numbers)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine();
        }
    }
}