using System;
using System.Collections;

namespace dotnetassignments
{
    class ArrayListDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- ARRAYLIST -----");

            ArrayList list = new ArrayList();

            list.Add("Apple");
            list.Add("Banana");
            list.Add(100);

            foreach (var item in list)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
        }
    }
}