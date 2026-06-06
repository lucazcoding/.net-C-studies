using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Heranca
{
    class Humano
    {
        public virtual void Olhos()//classes que sobreescrever herdar metodo virtual
                                   //podem sobreescrever com override na outra claase
                                   //podem tambem nao sobreescrever e utilizar padrao definido
        {
            Console.WriteLine("Humano.Olhos");
        }


        public virtual void Cabelos()
        {
            Console.WriteLine("Humano.Cabelos");
        }

    }

    class Pessoa : Humano
    {
        public sealed override void Olhos()//metodo selado
        {
            Console.WriteLine("Pessoa.Olhos");
        }


        public override void Cabelos()
        {
            Console.WriteLine("Pessoa.Cabelos");
        }

    }

    class Homem : Pessoa
    {
        //public override void Olhos()
        //{
        //    Console.WriteLine("Homem.Olhos");
        //}


        public override void Cabelos()
        {
            Console.WriteLine("Homem.Cabelos");
        }

    }
}
