using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodoConstrutor
{
    class Program
    {
        static void Main(string[] args)
        {
            //Metodo Construtor
            Pessoa p1 = new Pessoa();

            Console.WriteLine("Pessoa() P1 método Construtor(padrão) = default:");
            Console.WriteLine("=================");
            Console.WriteLine(p1.nome);
            Console.WriteLine(p1.sobrenome);
            Console.WriteLine(p1.anoNascimento);
            Console.WriteLine(p1.idade);
            Console.WriteLine("--------------");
            
            
            Console.WriteLine("Pessoa(nome,sobrenome,anonasc) P2 com parametros utilizando Overloading(Sobrecarga de Construtor):");
            Console.WriteLine("=================");
            Pessoa p2 = new Pessoa("Loren", "Smith", 2004);
            Console.WriteLine(p2.nome);
            Console.WriteLine(p2.sobrenome);
            Console.WriteLine(p2.anoNascimento);
            Console.WriteLine(p2.idade);

            Console.WriteLine("--------------");
            Pessoa p3 = new Pessoa("Rafael", "Gabriel");
            Console.WriteLine(p3.nome);
            Console.WriteLine(p3.sobrenome);
            Console.WriteLine(p3.anoNascimento);
            Console.WriteLine(p3.idade);



        }
    }
}
