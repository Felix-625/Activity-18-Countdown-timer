using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_18_Countdown_Timer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int number;

            Console.Write("Enter a number to start countdown: ");
            number = int.Parse(Console.ReadLine());

            // Countdown from the entered number to 0
            while (number >= 0)
            {
                Console.WriteLine(number);
                number--; // Decrease the number by 1
            }
        }
    }
}
