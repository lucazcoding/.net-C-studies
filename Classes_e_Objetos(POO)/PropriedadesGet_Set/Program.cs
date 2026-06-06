using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropriedadesGet_Set
{
    class Program
    {
        static void Main(string[] args)
        {

            Teste t = new Teste();

            t.Nome = "Lucas";
            t.Idade = 20;

            Console.WriteLine(t.Nome + " " + t.Sobrenome);
            Console.WriteLine(t.Idade);
            t.Apresentar();
        }
    }
}
