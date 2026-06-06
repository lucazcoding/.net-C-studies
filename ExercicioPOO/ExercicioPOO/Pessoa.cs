using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercicioPOO
{
    abstract class Pessoa
    {
        public string Nome { get; set; }
        public string Sobrenome { get; } = "GOMES";

        public void Peidar()
        {
            Console.WriteLine("Peidou!");
        }

        abstract public void Comunicar();
        
    }
}
