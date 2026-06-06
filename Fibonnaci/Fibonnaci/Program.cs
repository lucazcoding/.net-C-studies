using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Fibonnaci
{
    class Program
    {
        static void Main(string[] args)
        {
            //0 1 1 2 3 5 8
            int zero = 0, um = 1, zero_ = 0;
            Console.Write("Digite o tamanho da sequência: ");
            int tam = int.Parse(Console.ReadLine());
            
            for (int i = 0; i < tam; i ++) {

                if(i < tam - 1) {
                    Console.Write(zero + ", ");
                }
                else
                {   
                    Console.Write(zero);
                }


                zero = um + zero_;

                um = zero_;
                zero_ = zero;

                
                

                
                
            }
            

        }
    }
}
