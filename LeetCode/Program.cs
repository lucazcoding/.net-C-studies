using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode
{
    public class Program
    {
        static void Main(string[] args)
        {
            int valor1 = 0;
            int valor2 = 0;
            int total = 0;
            List<int> frase1number = new List<int>();
            List<int> frase2number = new List<int>();
            List<int> bin1 = new List<int>();
            List<int> bin2 = new List<int>();
            List<int> soma = new List<int>();

            Console.WriteLine("Digite sua string 1: ");
            String frase1 = Console.ReadLine();
            Console.WriteLine("Digite sua string 2: ");
            String frase2 = Console.ReadLine();

            char[] letras1 = frase1.ToCharArray();
            char[] letras2 = frase2.ToCharArray();

            Console.WriteLine("=========String 1============ ");

            for (int i = 0; i < letras1.Length; i++)
            {
                int a = Convert.ToInt32(letras1[i]);
                frase1number.Add(a);

            }
            for (int i = 0; i < letras2.Length; i++)
            {
                int b = Convert.ToInt32(frase2[i]);
                frase2number.Add(b);
            }

            for (int i = 0; i < frase1number.Count; i++)
            {
                Console.WriteLine("\nletra [" + letras1[i] + "] binario: ");

                valor1 += frase1number[i];

            }
            
            Console.WriteLine("\n=========String 2============ ");
            
            for (int i = 0; i < frase2number.Count; i++)
            {

                Console.WriteLine("\nletra [" + letras2[i] + "] binario: ");
                valor2 += frase2number[i];

            }

            total = valor1 + valor2;
            Console.WriteLine("=====================================");
            Console.WriteLine("\nSoma dos decimais: " + total);
            Console.Write("\nA soma dos binarios é : ");
            binario(total);

            Console.WriteLine("\n");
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
    }
}
