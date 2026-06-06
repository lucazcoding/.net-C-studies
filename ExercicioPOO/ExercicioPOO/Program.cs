using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Timido p1 = new Timido();
            p1.Nome = "beatriz";
            Console.WriteLine("Timido: ");
            p1.Comunicar();

            Console.WriteLine("\nExtrovertido: ");
            Extrovertido p2 = new Extrovertido();
            p2.Nome = "luquinhas";
            p2.Comunicar();
        }
    }
}
