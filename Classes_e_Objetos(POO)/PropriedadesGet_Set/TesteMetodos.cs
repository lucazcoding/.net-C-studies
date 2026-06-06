using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropriedadesGet_Set
{
    partial class Teste
    {

        public string Nome
        {
            get//poder de retornar valor
            {
                return _nome;
            }

            set//poder de setar novo valor
            {
                _nome = value;
            }
        }

        public int Idade
        {
            get
            {
                return _idade;
            }

            set
            {
                if (value < 18)
                {
                    Console.WriteLine("Idade não pode ser menor que 18 anos");
                }
                else
                {
                    _idade = value;
                }
            }
        }




        public void Apresentar()
        {
            if (_nome != "")
                Console.WriteLine("Bem vindo " + _nome);
        }
    }
}
