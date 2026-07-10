using System;
using System.Collections;

namespace dotnetassignments
{
    class SortedListDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- SORTED LIST -----");

            SortedList sl = new SortedList();

            sl.Add(3, "Mango");
            sl.Add(1, "Apple");
            sl.Add(2, "Banana");

            foreach (DictionaryEntry item in sl)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            Console.WriteLine();
        }
    }
}