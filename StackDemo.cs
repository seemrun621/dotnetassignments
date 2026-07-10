using System;
using System.Collections;

namespace dotnetassignments
{
    class StackDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- STACK -----");

            Stack stack = new Stack();

            stack.Push("A");
            stack.Push("B");
            stack.Push("C");

            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
        }
    }
}