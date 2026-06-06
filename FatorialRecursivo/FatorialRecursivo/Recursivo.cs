using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FatorialRecursivo
{
    class Recursivo
    {
        public int RetornaFatorial(int n)
        {
            if (n <= 0)
            {
                return 1;
            }
           
            else
            {
                return n * RetornaFatorial(n - 1);
            }


        }


        public int Fibonnaci(int n)//3
        {
            if (n == 0)
            {
                return 0;
            }
            if(n == 1)
            {
                return 1;
            }
   
            return Fibonnaci(n - 1) + Fibonnaci(n - 2);


           

        }


        public dynamic procurar_linear(dynamic[] dinamic , dynamic alvo)
        {
            for(int i = 0; i < dinamic.Length; i++)
            {
                if (dinamic[i] == alvo)
                {
                    return dinamic[i];
                }
            }
            return -1;
        }





    }
}
