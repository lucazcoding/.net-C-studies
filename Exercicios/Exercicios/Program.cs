using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicios
{
    class Program
    {
        static void Main(string[] args)
        {
            //Faça um programa para calcular o estoque médio de uma peça, sendo que:
            //ESTOQUE MÉDIO = (QUANTIDADE_MÍNIMA + QUANTIDADE_MÁXIMA) / 2.

            //Console.WriteLine("Digite as 2 quantidades Min e Max: ");
            //int qtd1 = int.Parse(Console.ReadLine()) ,qtd2 = int.Parse(Console.ReadLine());
            //int estqMed = (qtd1 + qtd2) / 2;
            //Console.WriteLine($"Estoque Médio: {estqMed}");


            //Ler cotação em dolar, valor em reais converta o valor de dola pra reais, mostre o resultado

            //Console.WriteLine("Digite a cotaçaõ(R$) utilizando vírgula em dólar atual em seguida digite um valor em Dólares:: ");
            //double cotacaodolar = double.Parse(Console.ReadLine()), dolares = double.Parse(Console.ReadLine());
            //double valorreal = cotacaodolar * dolares;Console.WriteLine($"{valorreal}R$");

            //Console.WriteLine("Identificação do vendedor: \nCodigo da peça: \nQuantidade vendida:");
            //int id = int.Parse(Console.ReadLine()), codigodapeca = int.Parse(Console.ReadLine()), qtdvendida = int.Parse(Console.ReadLine());
            //Console.WriteLine("=======Dados enviados com sucesso========!\nPreço unitário R$:"); double precounitario = double.Parse(Console.ReadLine()),comissao = (precounitario * qtdvendida)*0.05;
            //Console.WriteLine($"==========Preço armazenado ==========!\nSua comissão foi de: {comissao}R$");


            Funcoes metodo = new Funcoes();

            
            Console.WriteLine(metodo.HIPOTENUSA(6, 8));
            Console.WriteLine(metodo.ParOuImp(9));







        }
    }
}
