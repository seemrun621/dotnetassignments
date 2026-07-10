using System;
using System.Collections;

namespace dotnetassignments
{
    class HashtableDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- HASHTABLE -----");

            Hashtable ht = new Hashtable();

            ht.Add(1, "Ram");
            ht.Add(2, "Hari");
            ht.Add(3, "Sita");

            foreach (DictionaryEntry item in ht)
            {
                Console.WriteLine(item.Key + " : " + item.Value);
            }

            Console.WriteLine();
        }
    }
}