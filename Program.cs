using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tamrin_3_fasl_3_pp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Number :");
            int n = Convert.ToInt32(Console.ReadLine());
            if (n < 20)
            {
                for (int j = 1; j <= n; j++)
                {
                    for (int i = 1; i <= n; i++)
                    {

                        if (i == j || i + j == n + 1)
                        {
                            Console.Write(i);
                        }
                        else
                        {
                            Console.Write(" ");
                        }
                    }
                    Console.WriteLine();
                }
            }
            else

            { Console.WriteLine("Error"); }

        }
    }
}
