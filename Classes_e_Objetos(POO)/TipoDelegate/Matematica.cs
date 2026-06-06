using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TipoDelegate
{
    class Matematica
    {

        public void somar(int n1, int n2)
        {
            Console.WriteLine("A soma é: "+ (n1 + n2));
        }
        public void subtrair(int n1, int n2)
        {
            Console.WriteLine("A subtração é: " + (n1 - n2));
        }
        public void multiplicar(int n1, int n2)
        {
            Console.WriteLine("A mutiplicação é: " + (n1 * n2));
        }
        public void dividir(int n1, int n2)
        {
            Console.WriteLine("A divisão é: " + (n1 / n2));
        }


    }
}
