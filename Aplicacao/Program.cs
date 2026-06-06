using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;



namespace Aplicacao
{
    public class Program
    {
        static void Main(string[] args)
        {
           
            uint viagens = 0;
            Console.Write("A = ");
            uint alunos = uint.Parse(Console.ReadLine());
            Console.Write("\nM = ");
            uint monitor = uint.Parse(Console.ReadLine());
            uint quantidade = alunos + monitor;

            if (alunos > 0 && monitor == 0) {

                Console.WriteLine("Não, voces precisam subir pelo menos acompanhados por 1 monitor");
            
            
            }

            if(quantidade > 10 && monitor > 0)
            {

                viagens = quantidade / 10 + 1;
                Console.WriteLine("Serão " + viagens + " viagens");
            }
            if(quantidade <= 9 && monitor > 0)
            {
                viagens = 1;
                Console.WriteLine("Será necessario apenas " + viagens + " viagem");
            }



            Lapis lapisAzul = new Lapis("azul",10);

            Lapis lapisVerde = new Lapis("verde", 5);

            Lapis lapisVermelho = new Lapis("vermelho", 7);

            lapisAzul.Escrever("Escrevendo com Lapis Azul");


        }
    }
}
