using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ConsoleApp1
{
    public class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Usuario digite um numero: ");
            int num = int.Parse(Console.ReadLine()); // a partir daqui o usuario digita um numero.

            for (int i = num; i <= 99; i++ ) {

                if(i % 3 == 0)
                {
                    Console.WriteLine( i + " Super");
                   
                }
                if(i % 5 == 0)
                {
                    Console.WriteLine(i + "Geeks");
                }

                if (i % 3 == 0 && i % 5 == 0) { 
                
                    Console.WriteLine(i + " SuperGeeks");

                }


            //       if (i % 3 == 0 && i % 5 == 0)
            //    {

            //        Console.WriteLine(i + " SuperGeeks");
            //    }

            //    else if (i % 3 == 0)
            //    {
            //        Console.WriteLine(i + " Super");
            //    }
            //   else if (i % 5 == 0) {

            //        Console.WriteLine(i + " Geeks");
            //     }



            //}




        }
    }
}
