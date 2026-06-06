using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicios
{
    class Funcoes
    {
        public int VERIFICA_QUADRANTE(int x, int y)
        {
            if(x > 0 && y > 0)
            {
                return 1;
            }
            if(x < 0 && y > 0)
            {
                return 2;
            }
            if(x < 0 && y < 0)
            {
                return 3;
            }
            if(x > 0 && y < 0)
            {
                return 4;
            }
            else
            {
                return 0;
            }
         
            
        }




        public double HIPOTENUSA(double bs, double altura)
        {
            
            return Math.Sqrt((bs * bs + altura * altura));
        }
    
    
        public string ParOuImp(int x)
        {
            string result = x % 2 == 0 ? "PAR" : "ÍMPAR";
            return result;

        }
    
    
    }   
}
