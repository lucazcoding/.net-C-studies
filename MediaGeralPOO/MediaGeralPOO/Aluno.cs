using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace MediaGeralPOO
{
   
    
    class Aluno 
    {
        
        protected static int contador;
        public static int GlobalContador;
        protected static double NotasGlobais;
        protected static List<string> ListaAlunos = new List<string>();
        protected static List<int> Pontos = new List<int>();
        private static List<double> mediasprova = new List<double>();
        public static string Nome { get; set; }
        public static string Turma { get => "Terceiro ano"; }

        public int realizarProvaMat()
        {
            Console.WriteLine($"Ajude {Nome} na prova: ");
            Console.WriteLine("1 + 1 = ?");
            int x = int.Parse(Console.ReadLine());
            int pontos = 0;
            switch (x)
            {
                default:
                    break;
                case 2:
                    pontos+=5;
                    NotasGlobais += 5;
                    break;
            }
            Console.WriteLine("3 * 5 = ?");
            int y = int.Parse(Console.ReadLine());
            switch (y)
            {
                default:
                    Console.Clear();
                    break;
                case 15:
                    pontos+=5;
                    NotasGlobais += 5;
                    Console.Clear();
                    break;
            }
            Pontos.Add(pontos);
            return pontos;
            
        }


        public void printar()
        {
            Console.WriteLine( "Aluno: " + Nome + " \nTurma: " + Turma); 
        }
        

        public Aluno()
        {
           
            Console.WriteLine("Digite o nome do aluno :");
            string nome = Console.ReadLine();
            Nome = nome;
            Aluno.ListaAlunos.Add(nome);
            Console.WriteLine($"==================================");
            Console.WriteLine($"Aluno {nome} [{++Aluno.contador}] cadastro com sucesso!");
            Console.WriteLine($"==================================\n");
            Aluno.GlobalContador ++;//Quantidade de alunos
             //serve para referenciar ordem cadastro dos alunos
        }
        public static double MediaTurma()
        {
            
            return (double)(Aluno.NotasGlobais / Aluno.GlobalContador);

        }






        public static void printarAlunos()
        {
            foreach(string alunos in ListaAlunos)
            {
                Console.Write(alunos+" ");
            }
        }

        public static void printarNotas()
        {
            int maxNotaLength = 0;
            int maxStatusLength = 0;

            
            List<string> StatusAlunos = new List<string>();

            for (int i = 0; i < Pontos.Count(); i++)
            {
                string notaTexto = ListaAlunos[i] + " - " + Pontos[i];
                string statusTexto = ListaAlunos[i] + " - " + (Pontos[i] >= 6 ? "APROVADO" : "REPROVADO");

                StatusAlunos.Add(statusTexto);

                if (notaTexto.Length > maxNotaLength)
                    maxNotaLength = notaTexto.Length;

                if (statusTexto.Length > maxStatusLength)
                    maxStatusLength = statusTexto.Length;
            }

            int totalWidth = maxNotaLength + maxStatusLength + 5; // 5 de espaçamento entre as tabelas

            // Linha superior
            Console.WriteLine("|" + new string('-', maxNotaLength + 2) + "|" + new string('-', maxStatusLength + 2) + "|");
            Console.WriteLine("| N O T A S" + new string(' ', maxNotaLength - 6) + "  S T A T U S" + new string(' ', maxStatusLength - 13) + " |");
            Console.WriteLine("|" + new string('-', maxNotaLength + 2) + "|" + new string('-', maxStatusLength + 2) + "|");

            // Imprimindo os dados alinhados
            for (int i = 0; i < Pontos.Count(); i++)
            {
                string notaTexto = ListaAlunos[i] + " - " + Pontos[i];
                string statusTexto = StatusAlunos[i];

                Console.WriteLine($"| {notaTexto}{new string(' ', maxNotaLength - notaTexto.Length)} | {statusTexto}{new string(' ', maxStatusLength - statusTexto.Length)} |");
            }

            // Linha inferior
            Console.WriteLine("|" + new string('-', maxNotaLength + 2) + "|" + new string('-', maxStatusLength + 2) + "|");

            
        }
        public void Inserirnotas()
        {
            List<double> notinhasprova = new List<double>();
        Inicio:
            Console.Clear();
            Console.WriteLine($"Quantas provas pro {Nome} : ");
            string stringprovas = (Console.ReadLine());
            int provas;
            bool sucess = int.TryParse(stringprovas, out provas);
            switch (sucess)
            {
                default:
                    goto Inicio;
                case true:
                    goto Processo;
            }



        Processo:
            double soma = 0;
            for(int i = 0; i < provas; i++)
            {
                Console.WriteLine("Nota #" + (i + 1));
                double nota = double.Parse(Console.ReadLine());
                
                notinhasprova.Add(nota);
                
            }
            Console.Clear();
            
            foreach(double n in notinhasprova)
            {
                soma += n;
            }
            double mediaindividual = soma / provas;
            mediasprova.Add(mediaindividual);
            foreach(double n in mediasprova)
            {
                NotasGlobais += n;
            }
            

            

            
           
            
        }

        public static void printarMedia()
        {
            for (int i=0; i < mediasprova.Count(); i++)
            {
                Console.Write("\nMédias dos Alunos: "+ListaAlunos[i] + "-" + mediasprova[i]);

            }
        }




















    }
}
