using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosDasClasses
{
    
    class Program
    {
        
        static void Main(string[] args)
        {

            Metodos metodo = new Metodos();
            #region Método simples
            //m.Cumprimentar();
            #endregion

            #region Métodos com parâmetros
            //m.Somar(20, 40);
            //m.Apresentar("Lucas", 20);
            #endregion

            #region Passagem de parametros por valor e por referência
            //int valor1 = 100;
            //int valor2 = 100;

            //m.AumentarValor(valor1);
            //m.AumentarRef(ref valor2);

            //Console.WriteLine(valor1);

            //Console.WriteLine(valor2);
            #endregion

            #region Metodos com retorno de valores
            //Console.WriteLine("Valor Fibonnaci: "+metodo.fibonnaci(8));
            //Console.WriteLine("Código ASCII: "+metodo.CodigoChar('A'));//codigo ascii
            //Console.WriteLine(metodo.MontaNome("Lucas", "Gabriel"));
            //Console.WriteLine("PI: "+metodo.valorpi());
            #endregion

            #region Metodos com assinaturas diferentes(Sobrecarga de metodos)
            //metodo.Cumprimentar();
            //metodo.Cumprimentar("Lucas");
            //metodo.Cumprimentar("Lucas", 13);

            //Console.WriteLine(metodo.Comparar(100, 50 * 2));
            //Console.WriteLine(metodo.Comparar("Lionel Messi", "Lionel Messi"));
            #endregion

        }
    }
}
