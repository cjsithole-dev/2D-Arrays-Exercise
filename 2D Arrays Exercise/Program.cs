using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2D_Arrays_Exercise
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] testMarks =      
            {
                {92,73,86,71},
                {90,86,81,80},
            };

            for (int i = 0; i < testMarks.GetLength(0); i++)
            {
              for (int p = 0; p<2; p++)
                {
                    string str = "Test " + (p + 1);
                    Console.Write(str + ": " + testMarks[p,i]);
                }
                for (int j = 0; j < testMarks.GetLength(1); j++)
                {
                    Console.Write(testMarks[i, j] + " ");
                }
                Console.WriteLine();
               
            }

            Console.ReadKey();
        }
    }
}
