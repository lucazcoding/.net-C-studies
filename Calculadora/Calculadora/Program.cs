using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculadora
{
    class Program
    {
        static void Main(string[] args)
        {
            //numeros calculados se eu calcular 1 + 1 = 2 
            //porém quero continuar somando então opão 1 soma  resultado com num digitado -- opção 0 encerra programa


            Console.Write("Digite o num1: ");
            double num1 = double.Parse(Console.ReadLine());
            Console.Write("Digite o num2: ");
            double num2 = double.Parse(Console.ReadLine());
            double resultado = 0;
        Escolha:
            Console.WriteLine("Opções \n01 - Somar \n2- Subtrair");
            int escolha = int.Parse(Console.ReadLine());

            switch (escolha)
            {
                default:
                    goto Escolha;

                case 1:
                    Console.WriteLine($"Soma : {resultado = num1 + num2}");
                Opcao:
                    Console.WriteLine("Deseja somar mais: se sim pressione 1 se não pressione 0");
                    int escolha2 = int.Parse(Console.ReadLine());
                    switch (escolha2)
                    {
                        default:
                            goto Opcao;
                           
                        case 0:
                            break;
                        case 1:
                            goto Escolha2;


                    }
                    break;



                case 2:
                    Console.WriteLine($"Subtração : {resultado = num1 - num2}");
                    break;

                case 3:
                Escolha2:
                    Console.WriteLine("DIgite o numero pra somar:: ");
                    num2 = double.Parse(Console.ReadLine());
                    goto case 4;

                case 4:
                    Console.WriteLine($"resultado: {resultado += num2} ");
                    Console.WriteLine("Digite 0 para finalizar o programa ou 1 para continuar somando: ");
                    int escolha3 = int.Parse(Console.ReadLine());
                    switch (escolha3)
                    {
                        default:
                            goto Escolha2;
                            
                        case 0:
                            break;

                    }
                    break;
            
            
            }
            
        
        }
    }
}
