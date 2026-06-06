using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;

namespace EstruturasdeControle
{
    class Program
    {
        static void Main(string[] args)
        {
        #region Switch - Case
        //int escolha = 1;

        //switch (escolha)
        //{
        //    default:
        //        Console.Write("opção default\n");
        //        break;

        //    case 1:
        //        Console.Write("Caso 1");
        //        break;

        //    case 2:
        //        Console.Write("Caso 2");
        //        break;

        //    case 3:
        //    case 4:
        //        Console.Write(" Opção 3 e 4");
        //        break;



        //}

        //char alfabeto = 'a';
        //switch (alfabeto)
        //{
        //    default:
        //        Console.Write("Padrão\n");
        //        break;

        //    case 'a':
        //        Console.Write("Letra a");
        //        break;

        //    case 'b':
        //        Console.Write("Letra b");
        //        break;

        //    case 'c':
        //        Console.Write("Letra c");
        //        break;

        //}
        #endregion

        Inicio:
            Console.Write("Escolha uma opção");
            int op = int.Parse(Console.ReadLine());
            int valor = 0;

            switch (op)
            {
                default:
                    goto Inicio;
                
                case 1:
                        valor += 100;
                        break;
                    
                    
                case 2:
                    valor += 50;
                    goto case 1;
                
            }
            Console.WriteLine("Valor final " + valor); 
            
        }
    }
}
