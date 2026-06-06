using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polimorfismo
{
    class CaixaEletronico : IConta
    {
        //quem herdar uma interface precisa implementar todos os seus
        //metodos obrigatoriamente abstratos
        public string Usuario { get; set; }

        public void Depositar()
        {
            
        }

        public void Sacar()
        {
            
        }

        public void Saldo()
        {
            
        }
    }
    interface IConta//iniciamos a classe com I para diferenciar de uma
                    //classe comum
                    //na interface todos os membros sao public e abstratos por padrao
                    // por isso nao precisei definir public string Usuario
                    

    {
        string Usuario { get; set; }//atributo publico propriedade pra classe
        void Depositar();//metodo public abstrato

        void Sacar();//public abstract void Sacar();

        void Saldo();
    }

    interface Input // interface so possui metodos abstratos
    {
        string String();
        int Int();


    }

    class EntradadeDados : Input
    {
        public string String()
        {
            return Console.ReadLine();
        }

        public int Int()
        {
            return int.Parse(Console.ReadLine());
        }

    }
}


