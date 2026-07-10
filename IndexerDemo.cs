using System;

namespace dotnetassignments
{
    class Student
    {
        private string[] names = new string[3];

        public string this[int index]
        {
            get { return names[index]; }
            set { names[index] = value; }
        }
    }

    class IndexerDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- INDEXER -----");

            Student s = new Student();

            s[0] = "Ram";
            s[1] = "Hari";
            s[2] = "Sita";

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine(s[i]);
            }

            Console.WriteLine();
        }
    }
}