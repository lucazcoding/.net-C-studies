using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioPOO
{
    class Timido : Pessoa
    {
        public override void Comunicar()
        {
            Console.WriteLine($"ooi.. sou.. {Nome}..");
        }
    }
}
