using System;
using System.Collections;

namespace dotnetassignments
{
    class QueueDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- QUEUE -----");

            Queue q = new Queue();

            q.Enqueue("Red");
            q.Enqueue("Blue");
            q.Enqueue("Green");

            foreach (var item in q)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
        }
    }
}