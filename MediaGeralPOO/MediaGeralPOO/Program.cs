using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MediaGeralPOO
{
    delegate void Operacao(string nome);
    class Program
    {

        //passamos a nota de 3 alunos e calculamos uma média a partir dessas notas;
        //cadastrar alunos
        //cadastrar provas que alunos fizeram
        //calcular média de cada aluno // passou e reprovou
        //calcular média da turma
        static void Main(string[] args)
        {
            Console.Title = "STATUS AND MEDIA";

        Inicio:
            Console.WriteLine("Deseja adicionar alunos ao sistema \"s\" ou \"n\" ");
            char res = char.Parse(Console.ReadLine());
            switch (res)
            {
                default:
                    goto Inicio;
                case 's':
                    goto CadastroAlunos;
                    break;
                case 'n':
                    return;
                
            }

        CadastroAlunos:
           
            Console.WriteLine("Quantos alunos? ");

            string stringquant = Console.ReadLine();
            int quant;
            bool sucess = int.TryParse(stringquant, out quant);
            switch (sucess)
            {
                default:
                    Console.Clear();
                    Console.WriteLine("Por favor! Digite um valor válido");
                    goto CadastroAlunos;
                case true:
                    break;
            }
            Console.Clear();

            while (Aluno.GlobalContador < quant)
            {
                Aluno x = new Aluno();
                x.Inserirnotas();
                
                
            }

            double valor = Aluno.MediaTurma();

            Console.WriteLine("Quantidade de alunos: "+ Aluno.GlobalContador);
            Console.WriteLine("Média da turma: " + valor.ToString("F1"));

            Console.Write("\nAlunos: ");
            Aluno.printarAlunos();
            Console.WriteLine();
            Aluno.printarMedia();
            Console.WriteLine();




        }
    }
}
