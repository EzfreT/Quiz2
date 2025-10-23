using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

//LABITORIA_ASH
namespace Quiz2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declare and initialize a jagged array
            int[][] entTranspo = new int[6][];

            entTranspo[0] = new int[7];
            entTranspo[1] = new int[3];
            entTranspo[2] = new int[8];
            entTranspo[3] = new int[5];
            entTranspo[4] = new int[1];
            entTranspo[5] = new int[4];

            string[] months = new string[6];

            for (int month = 1; month <= 6; month++) // Start at 1, end at 6
            {
                DateTime firstDay = new DateTime(DateTime.Now.Year, month, 1);
                string monthName = firstDay.ToString("MMMM", CultureInfo.CreateSpecificCulture("en"));
                months[month - 1] = monthName; // Correct indexing
            }

             for (int i = 0; i < entTranspo.Length; i++)
            {
                Console.WriteLine($"Month of {months[i]} ");
                for (int x = 0; x < entTranspo[i].Length; x++)
                {

                    Console.Write($"Enter transportation code : [{i + 1} ,{x + 1}]: ");
                    entTranspo[i][x] = Convert.ToInt32(Console.ReadLine());
                }
            }
            //PRINTING THE ELEMENTS OF THE ARRAY
            for (int i = 0; i < entTranspo.Length; i++)
            {
                Console.Write($" ||{months[i]} :");
                for (int x = 0; x < entTranspo[i].Length; x++)
                {
                    Console.Write($"[{entTranspo[i][x]}]");
                }
                Console.WriteLine();  
            }
            Console.ReadKey();
        }
    }
}

