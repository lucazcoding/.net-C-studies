using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heranca
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Parte 1
            //Carro car1 = new Carro();
            //Bicicleta bike1 = new Bicicleta();


            //car1.Acelerar();
            //bike1.Acelerar();

            //car1.Parar();
            //bike1.Parar();
            #endregion

            Humano human = new Humano();

            Pessoa people = new Pessoa();

            Homem men = new Homem();

            Console.WriteLine("\nHuman");
            human.Olhos();
            human.Cabelos();
            Console.WriteLine("\nPeople");
            people.Olhos();
            people.Cabelos();
            Console.WriteLine("\nMen");
            men.Olhos();
            men.Cabelos();

        }
    }
}
