using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarPatternProgram
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int rows = 5;

            for (int i = 0; i < rows; i++)
            {
               
                for (int j = 0; j < i; j++)
                {
                    Console.Write(" ");
                }

               
                for (int k = 1; k <= 6; k++)
                {
                    Console.Write("*");
                }

                Console.WriteLine();
            }

            Console.ReadLine();

        }
    }
}
