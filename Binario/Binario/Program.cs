using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace Binario
{
    class Program
    {
        struct Pessoa
        {
            int idade;
            string nome;

        }
        public static int fibonnaci(int p)// exemplo se o p for 3 função vai fazer: 
                                          //subiu 2;
                                          //subiu 1;
        { 
            if (p == 1){//3 é igual a 1? não// 2 é igual a 1? não//1 é igual a 1? sim
                                                                 // retorno zero ou seja fibonnaci(1) = 0
                return 0;
            }
            else if (p == 2)// 3 é igual 2? não // 2 é igual 2? sim
                                                // então retorno 1 -- ou seja fibonnaci(2) == 1 
                                                
            {
                return 1;
            }
            else
            {
                return fibonnaci(p - 1) + fibonnaci(p - 2);// entao retorne a fibonnaci(3-1) + fibonacci(3-2) == fibonnaci(2) + fibonnaci(1)
                                                           // pera mais quanto vale fibonnaci(2) e fibonnaci(1) é aí que executará a função novamente lá em cima executados
                                                           // após as funções serem executadas e acharem seu valor a equação fica
                                                           // 1 + 0 = 1; ou seja fibonnaci(3) == 1; :D
            }
        }
        public static int fatorial(int n) 
        {
            int resultado;
            if (n == 0 || n == 1)
            {
                return 1;
            }
            else
            {
                return n * fatorial(n - 1);
            }


        
        }
        public static void binario(int n)
        {
            if (n == 0)
            {
                Console.Write(n);
            }
            else
            {
                binario(n / 2);
                Console.Write(n % 2);
            }
        }
        static void Main(string[] args)
        {
            
            Console.WriteLine("Digite o primeiro número inteiro e iremos somar na forma binária:");
            int num1 = int.Parse(Console.ReadLine());
          
            Console.Write("Forma binária: ");
            binario(num1);
            Console.WriteLine("\n-------------------");

            Console.WriteLine("\nDigite o segundo número inteiro: ");
            int num2 = int.Parse(Console.ReadLine());
            Console.Write("Forma binária: ");
            binario(num2);
            Console.WriteLine("\n--------------------");

            int soma = num1 + num2;
            int subtracao = num1 - num2;
            int mut = num1 * num2;


            Console.Write("Soma : ");
            binario(soma);
            Console.Write("\nSubtração : ");
            binario(subtracao);
            Console.Write("\nMutiplicação : ");
            binario(mut);

        }
    }
}
