using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FatorialRecursivo
{
    class Program
    {
        static void Main(string[] args)
        {
            Recursivo r = new Recursivo();
            Console.WriteLine(r.RetornaFatorial(-4));
            Console.WriteLine(r.Fibonnaci(5));
        }
    }
}
