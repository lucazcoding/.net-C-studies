using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodosDasClasses
{
    class Metodos
    {
        //Metodo simples
        public void Cumprimentar()
        {
            Console.WriteLine("Ola, seja bem vindo.");
        }

        //Metodo sem retorno(void) com Parametros.

        public void Somar(int num1 , int num2)
        {
            int resultado = num1 + num2;
            Console.WriteLine("A soma é: " + resultado);
            
        }

        public void Apresentar(string nome, int idade)
        {
            Console.WriteLine("Ola, eu sou " + nome + " e tenho " + idade + " anos");
        }

        //Passagem de parâmetros por valor
        public void AumentarValor(int valor)
        {
            valor += 10;
            Console.WriteLine("Valor final (por valor) é : " + valor);
        }

        //Passagem de parâmetros por referência
        public void AumentarRef(ref int valor)
        {
            valor += 10;
            Console.WriteLine("Valor final (por ref) é : " + valor);
        }

        //Metodos com retorno de valores
        public string MontaNome(string nome, string sobrenome) {

            return nome + " "+ sobrenome;
        }

        public int fibonnaci(int a) {

            if (a == 0) {
                return 0;
            }
            if(a == 1)
            {
                return 1;
            }
            if (a == 2)
            {
                return 1;
            }
            else
            {
                return fibonnaci(a - 1) + fibonnaci(a - 2);
            }
           
        }

        public int CodigoChar(char caractere)
        {
            return (int)caractere;
        }
        public double valorpi()
        {
            return 3.1415;
        }

        public void Cumprimentar(string nome)
        {
           Console.WriteLine("Ola "+ nome);
       
        }
        public void Cumprimentar(string nome, int hora)
        {

            string mensagem = hora < 12 ? "Bom dia " + nome : "Boa tarde " + nome;
            Console.WriteLine(mensagem);
        }

        public bool Comparar(int num1, int num2)
        {
           return num1 == num2;
        }

        public bool Comparar(string txt1 , string txt2)
        {
            return txt1 == txt2;
        }

    }
}
