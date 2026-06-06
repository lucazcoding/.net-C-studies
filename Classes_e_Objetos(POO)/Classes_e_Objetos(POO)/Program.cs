using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes_e_Objetos_POO_
{
    class Program
    {
        static void Main(string[] args)
        {
            #region Classes e Objetos
            //MinhaClasse Mclasse = new MinhaClasse();
            //MinhaClasse n2 = null;
            //Outraclasse oc = new Outraclasse();
            //Outraclasse oc2 = oc;
            #endregion

            

            Pessoa p1 = new Pessoa();
            p1.nome = "Lucas";
            p1.sobrenome = "Gomes";
            p1.anoNascimento = 2005;

            Pessoa p2 = new Pessoa()
            {

                nome = "Pedro",
                sobrenome = "Maciel",
                anoNascimento = 2011
            };

            
            Console.WriteLine();
            Console.WriteLine("Nome: " + p1.nome + "\nNascimento: " + p1.anoNascimento);
            p1.Cumprimentar();
            Console.WriteLine();
            Console.WriteLine("Nome: " + p2.nome + "\nNascimento: " + p2.anoNascimento);
            p2.Cumprimentar();
        }
    }

    class MinhaClasse
    {

    }
}
