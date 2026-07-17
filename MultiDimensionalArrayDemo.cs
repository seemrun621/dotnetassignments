using System;

namespace dotnetassignments
{
    class MultiDimensionalArrayDemo
    {
        public static void Run()
        {
            Console.WriteLine("----- 1D ARRAY -----");

            int[] oneD = { 10, 20, 30 };

            foreach (int i in oneD)
                Console.Write(i + " ");

            Console.WriteLine();

            Console.WriteLine("\n----- 2D ARRAY -----");

            int[,] twoD =
            {
                {1,2,3},
                {4,5,6}
            };

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(twoD[i, j] + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();

            Console.WriteLine("----- 3D ARRAY -----");

            int[,,] threeD =
            {
                {
                    {1,2},
                    {3,4}
                },
                {
                    {5,6},
                    {7,8}
                }
            };

            for (int i = 0; i < 2; i++)
            {
                for (int j = 0; j < 2; j++)
                {
                    for (int k = 0; k < 2; k++)
                    {
                        Console.Write(threeD[i, j, k] + " ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
    }
}