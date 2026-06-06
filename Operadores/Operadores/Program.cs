using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Operadores
{
    class Program
    {
        static void Main(string[] args)
        {

            #region Incremento e Decremento

            //int num1 = 10;
            ////num1 = num1 + 1;
            ////num1++;

            ////+ 1 + num1 = num1
            ////++num1;

            ////--num1;
            ////num1--;

            //Console.WriteLine(num1++);



            #endregion

            #region Operador de Concatenação
            //string nome = "Lucas " + "Gabriel";
            //string terceironome = " Correia";


            //Console.WriteLine(nome + terceironome);
            #endregion

            #region Concatenação
            //a = b
            //a = a + b -> a+=b
            // a = a - b -> a-=b
            // a = a * b -> a*=b
            // a = a / b -> a/=b
            // a = a % b - > a%=b

            //float num1 = 40f;
            //num1 += 20;
            //num1 -= 20;
            //num1 *= 20;
            //num1 /= 20;

            //string nome = "Gabriel ";
            //nome += "Artigas";


            //Console.WriteLine(nome);
            #endregion

            #region Igualdade e Comparação
            //bool res = 100 == (50*2);
            //bool res2 = 200 != 100;
            //string nome = "Lucas";
            //bool res3 = nome.Contains("Lucas");
            //Console.WriteLine(res3);
            #endregion

            #region Operadores relacionais
            //bool res = 100 + 25 > 50 * 2; //true
            //bool res2 = 45 >= 50; //true
            //bool res3 = 45 > 50; //false
            #endregion

            #region Operadores lógicos
            bool res1 = 100 > 50;
            bool res2 = 50 != 50;

            bool final = res1 && res2;
            bool final2 = res1 || res2;

            Console.WriteLine($"{final},\n{final2}");
            #endregion
        }
    }
}
