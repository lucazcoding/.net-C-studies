using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace JogoForcaPOO
{
    partial class Metodos
    {

        public void IniciarJogo()
        {
            Console.WriteLine("Digite a palavra: ");
            string palavra = Console.ReadLine();
            char[] palavrasecreta = palavra.ToCharArray();
            char[] palavrasecreta2 = palavra.ToCharArray();

            Console.Clear();
            for (int i = 0; i < palavrasecreta.Length; i++)
            {
                palavrasecreta[i] = '-';
                tam++;

            }
            Console.WriteLine();
            Console.Write(palavrasecreta);
            do
            {
                Console.WriteLine("\nDigite uma LETRA: ");
                char letra = char.Parse(Console.ReadLine());
                for (int i = 0; i < palavrasecreta.Length; i++)
                {
                    if (letra == palavrasecreta2[i])
                    {
                        palavrasecreta[i] = palavrasecreta2[i];
                        pontos++;
                    }
                    else
                    {
                        Letraserradas.Add(letra);
                    }
                    Console.Clear();
                    Console.WriteLine();
                    Console.Write(palavrasecreta);
                }

            } while (pontos != tam);

            Console.Clear();
            Metodos aux = new Metodos();
            aux.NovoJogo();
            
           




        }

        public void NovoJogo()
        {
           
            Console.WriteLine("Deseja jogar novamente \"s\" para SIM ou \"n\" para NÃO: ");
            char escolha = char.Parse(Console.ReadLine());
            Console.Clear();
            switch (escolha)
            {
                case 'n':
                    Console.Clear();
                    Console.WriteLine("JOGO FINALIZADO");
                    break;

                case 's':
                    Metodos aux = new Metodos();
                    Letraserradas.Clear();
                    aux.IniciarJogo();
                    break;
           

                default:
                    break;


            }
            


        }

































        public void GerarLetras()
        {
            Dictionary<char, string[]> letterPatterns = new Dictionary<char, string[]>
        {
            {'E', new string[] {
                "##### ",
                "#     ",
                "##### ",
                "#     ",
                "##### "
            }},
            {'A', new string[] {
                "  #   ",
                " # #  ",
                "##### ",
                "#   # ",
                "#   # "
            }},
            {'B', new string[] {
                "####  ",
                "#   # ",
                "####  ",
                "#   # ",
                "####  "
            }},
            {'U', new string[] {
                "#   # ",
                "#   # ",
                "#   # ",
                "#   # ",
                "##### "
            }},
            {'T', new string[] {
                "##### ",
                "  #   ",
                "  #   ",
                "  #   ",
                "  #   "
            }},
            {'R', new string[] {
                "####  ",
                "#   # ",
                "####  ",
                "#  #  ",
                "#   # "
            }},
            {'I', new string[] {
                "##### ",
                "  #   ",
                "  #   ",
                "  #   ",
                "##### "
            }},
            {'Z', new string[] {
                "##### ",
                "   #  ",
                "  #   ",
                " #    ",
                "##### "
            }},
            {'M', new string[] {
                "#   # ",
                "## ## ",
                "# # # ",
                "#   # ",
                "#   # "
            }},
            {'O', new string[] {
                "##### ",
                "#   # ",
                "#   # ",
                "#   # ",
                "##### "
            }}
        };

            Console.Write("Digite uma frase: ");
            string input = Console.ReadLine().ToUpper();
            Console.WriteLine("\n");

            for (int i = 0; i < 5; i++) // Altura dos caracteres
            {
                foreach (char c in input)
                {
                    if (letterPatterns.ContainsKey(c))
                    {
                        Console.Write(letterPatterns[c][i] + "  ");
                    }
                    else
                    {
                        Console.Write("?    "); // Caso não tenha a letra no dicionário
                    }
                }
                Console.WriteLine();
            }

            Console.Write("Meu coração pra voce :3");
            string option = Console.ReadLine();

            if (option == "3")
            {
                string[] heart = new string[]
                {
                "  **   **  ",
                " **** **** ",
                " ********* ",
                "  *******  ",
                "   *****   ",
                "    ***    ",
                "     *     "
                };

                foreach (string line in heart)
                {
                    Console.WriteLine(line);
                }
            }
        }
        



    }
}
