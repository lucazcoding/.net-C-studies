using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modificadores
{
    class Teste
    {
        private string nome;
        public string sobrenome;

        private void Metodo1(){ }
        public void Executar() { }
    }

    class Humano
    {
        protected string nome;//visivel apenas para classes que herdam 
                              // nao é visivel aos objetos do program principal(program)
        private string sobrenome;
        internal int idade;//so é visivel neste compilador//neste computador
                           // no caso se a classe fosse importada
                           // o internal não iria junto aos arquiviso
    }
    class Homem : Humano
    {
        public void Metodo()
        {
            nome = "";
            idade = 0;
           
        }
    }
}
