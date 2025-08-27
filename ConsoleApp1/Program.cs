using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        { //oppgave 1
            int a = 10;
            Console.WriteLine("verdien av a er "+ a);
            Console.ReadLine();
           
            //oppgave 2
            float x = 5.5f;
            float y = 3.3f;
            float sum = x + y;
            Console.WriteLine("summen av x og y er " + sum);
            Console.ReadLine();

            //oppgave 3
              int c = 15;
            if (c > 10) 
            
                Console.WriteLine("¨tallet er positivt");
             else if (c < 10)

                Console.WriteLine("tallet er negativt"); 
            else 
                Console.WriteLine("tallet er null");
           
            //oppgave 4
           
            Console.Write("skriv et tall ");
            int year = Convert.ToInt32(Console.ReadLine());
            if (year % 4 == 0 && (year % 100 != 0 || year % 400 == 0))
                Console.WriteLine(year + " er et skuddår");
            else
                Console.WriteLine(year + " er ikke et skuddår");
            Console.ReadLine();

            //oppgave 5

            int[] tall = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, };
            for (int i = 0; i < tall.Length; i++)
            {
                Console.WriteLine(tall[i]);
            }
           


        }


    }
}
