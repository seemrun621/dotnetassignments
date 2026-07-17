using System;

namespace dotnetassignments
{
    delegate int Calculator(int a, int b);

    class DelegateDemo
    {
        static int Add(int x, int y)
        {
            return x + y;
        }

        public static void Run()
        {
            Console.WriteLine("----- DELEGATE -----");

            Calculator cal = Add;

            Console.WriteLine("Sum = " + cal(10, 20));

            Console.WriteLine();
        }
    }
}