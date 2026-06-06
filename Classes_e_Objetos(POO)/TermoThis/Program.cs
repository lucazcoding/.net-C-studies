using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace TermoThis
{
    class Program
    {
        static void Main(string[] args)
        {
            Acessar metodo = new Acessar();
            
            string mensagem = metodo.Login("abc123") ? "Seja bem vindo" : "Acesso negado";

            Console.Write(mensagem);
        }
    }
}
