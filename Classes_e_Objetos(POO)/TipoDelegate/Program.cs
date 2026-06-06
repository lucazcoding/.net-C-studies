using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipoDelegate
{
    class Program
    {
        delegate void Operacao(int num1, int num2);

        static void Main(string[] args)
        {
            Matematica variavelClasse = new Matematica();

            Operacao conta = null;// variavel que armazena ref de metodos;//importante pra varias operações em um unico momento

            conta += variavelClasse.somar;
            conta += variavelClasse.subtrair;
            conta += variavelClasse.multiplicar;
            conta += variavelClasse.dividir;
            conta += variavelClasse.multiplicar;

            conta(10, 2);

            Console.WriteLine();

            conta -= variavelClasse.dividir;
            conta -= variavelClasse.subtrair;

            conta(10, 2);


        }
    }
}
