using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Authentication;
using System.Text;
using System.Threading.Tasks;

namespace Classes_e_Objetos_POO_
{
    class Pessoa
    {

        // Atributos / Campos
        public string nome;
        public string sobrenome;
        public int anoNascimento;

        public void Cumprimentar()
        {
            Console.Write("Olá eu sou " + nome + " " + sobrenome);
        }
        
       



    }
}
