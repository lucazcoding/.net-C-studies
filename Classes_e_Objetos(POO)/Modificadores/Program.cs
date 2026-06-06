using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modificadores
{
    class Program
    {
        static void Main(string[] args)
        {

            Teste test = new Teste();
            //t.nome = "";
            test.sobrenome = "";
            //t.Metodo1();
            test.Executar();

            Homem men = new Homem();
            men.idade = 18;


        }
    }
}
