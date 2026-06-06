using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    class Program
    {
        static void Main(string[] args)
        {
            //Forma forma = new Forma();
            Forma circulo = new Circulo();// classe Circulo herda Forma com metodos iguais;
            Forma triangulo = new Triangulo();// classe Triangulo herda Forma com metodos iguais;
            Forma retangulo = new Retangulo();// classe Retangulo herda Forma com metodos iguais;
            //Console.WriteLine("Forma");
            //forma.Desenhar();

            EntradadeDados input= new EntradadeDados();
            Console.WriteLine("Digite um valor inteiro testando novo input: ");
            int valor = input.Int();

            

            Console.WriteLine("\nCirculo");
            circulo.Desenhar();

            Console.WriteLine("\nTriangulo");
            triangulo.Desenhar();

            Console.WriteLine("\nRetangulo");
            retangulo.Desenhar();
            




        }
    }
}
