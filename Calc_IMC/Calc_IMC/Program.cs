using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calc_IMC
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Digite seu peso: \n");
            double peso = double.Parse(Console.ReadLine());

            Console.Write("Digite sua altura:\n");
            double altura = double.Parse(Console.ReadLine());


            double IMC = (peso / (altura*altura));

            Console.WriteLine("IMC: " + IMC);

            if (IMC <= 18.5){
                Console.Write("Baixo Peso");
            }
            if (IMC > 18.6 && IMC <= 24.9)
            {
                Console.Write("Peso normal");
            }
            if (IMC > 25 && IMC <= 29.9)
            {
                Console.Write("Sobrepeso");
            }
            if ( IMC > 30 && IMC <= 34.9)
            {
                Console.Write("OBS GRAU 1");
            }
            if (IMC > 35 && IMC <= 39.9)
            {
                Console.Write("OBS GRAU 2");
            }
            else if ( IMC > 40)
            {
                Console.Write("OBC GRAU 3");
            }




        }
    }
}
