using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioPOO
{
    class Extrovertido : Pessoa
    {
        public override void Comunicar()
        {
            Console.WriteLine($"Ola sou {Nome} tenho tantos anos" +
                " Meu hobbie é praia amo a praia quem topa ir um dia desses");
        }
    }
}
