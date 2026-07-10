using System;
using System.Collections;

namespace dotnetassignments
{
    class BitArrayDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- BITARRAY -----");

            bool[] bits = { true, false, true, false };

            BitArray bitArray = new BitArray(bits);

            foreach (bool bit in bitArray)
            {
                Console.WriteLine(bit);
            }

            Console.WriteLine();
        }
    }
}