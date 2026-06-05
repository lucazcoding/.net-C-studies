using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq.Expressions;

namespace JogodaForca
{
    class Program
    {
        static void Main(string[] args)
        {
            bool n = true;
            Console.WriteLine("Digite a palavra: ");
            string palavra = Console.ReadLine();
            Console.Clear();
            char[] palavrasecreta = palavra.ToCharArray();
            char[] palavrasecreta2 = palavra.ToCharArray();
            bool d = true;
            char letra = '$';
            int acerto=0;
            int tam = 0;
            bool y=true;
            int chances = 6;
            List<char> mostrapalavra = new List<char>();
            List<char> letraserradas = new List<char>();
            int constante = 1;
            
            
            while (n)
            {
                for (int i = 0; i < palavrasecreta.Length; i++)
                {
                    if (d)
                       {
                        palavrasecreta[i] = '-';

                    }
                    if (y) {
                        tam++;
                    }
                    
                }
                if (letra == '$')
                {
                    Console.WriteLine();
                    Console.Write(palavrasecreta);
                    Console.WriteLine();
                    Console.Write($" \nPontos: {acerto}"); Console.Write($"  \nChances:{chances}");
                    Console.Write("\nLetras erradas:  ");
                }
                Console.WriteLine("\n\nLetra: ");

                switch (constante)
                {
                    case 1:
                        try {
                            letra = char.Parse(Console.ReadLine());
                                                
                        }
                        catch
                        {
                            Console.WriteLine("Digite uma letra válida: ");
                            goto case 1;
                        }
                        break;
               

                }
      
                
           

                Console.Clear();

                foreach (char item in palavrasecreta2)
                {
                    
                    for (int i = 0; i < palavrasecreta.Length; i++)
                    {
                    

                        if (palavrasecreta2.Contains(letra))
                        {


                            if (palavrasecreta2[i] == letra)
                            {

                                palavrasecreta[i] = palavrasecreta2[i];
                                d = false;
                                

                            }
                            

                
                        }
                            


                    }
                }
                
                //string mensagem = "";
                //int numi = 90;
                //mensagem = numi > 5 ? "maior que5" : "menor q 5";
                
                
                if (!palavrasecreta2.Contains(letra))
                {
                    chances--;
                    Console.WriteLine();
                    Console.Write(palavrasecreta);
                    Console.WriteLine();
                    Console.Write($" \nPontos: {acerto}"); Console.Write($"  \nChances:{chances}");
                    Console.Write("\nLetras erradas:  ");
                    letraserradas.Add(letra);
                    foreach (char item in letraserradas) {
                        Console.Write(item);
                        Console.Write(", ");
                    }
                    if (chances == 0)
                    {
                        Console.Clear();
                        Console.Write($"Você perdeu a palavra era: ");

                        for (int i = 0; i < palavrasecreta2.Length; i++)
                        {
                            mostrapalavra.Add(palavrasecreta2[i]);
                            mostrapalavra.ToString();
                            Console.Write(mostrapalavra[i]);
                        }
                        Console.WriteLine();
                        break;



                    }


                }
                else
                {
                    acerto++;
                    Console.Clear();
                    if (acerto == tam)
                    {
                        Console.Clear();
                        Console.Write($"Parabéns você ganhou!\nPalavra: ");
                        Console.Write("Pressione 1 para jogar novamente ou 0 para sair");
                        int escolha = int.Parse(Console.ReadLine());
                        if (escolha == 1)
                        {
                            Console.Clear();
                            Console.WriteLine("Digite a palavra: ");
                            palavra = Console.ReadLine();
                        }
                        if (escolha == 0)
                        {
                            break;
                        }


                            for (int i = 0; i < palavrasecreta2.Length; i++)
                            {
                                mostrapalavra.Add(palavrasecreta2[i]);
                                mostrapalavra.ToString();
                                Console.Write(mostrapalavra[i]);
                            }
                        Console.WriteLine();
                        break;
                    }
                    
                    if (acerto<tam && !palavrasecreta.Contains('-'))
                    {
                        Console.Clear();
                        Console.Write($"Parabéns você ganhou!\nPalavra: ");
                        
                        

                        for (int i = 0; i < palavrasecreta2.Length; i++)
                        {
                            mostrapalavra.Add(palavrasecreta2[i]);
                            mostrapalavra.ToString();
                            Console.Write(mostrapalavra[i]);
                        }

                        Console.WriteLine();
                        break;
                        

                    }
                    




                
                
                Console.WriteLine();
                Console.Write(palavrasecreta);
                Console.WriteLine();
                Console.Write($" \nPontos: {acerto}"); Console.Write($"  \nChances:{chances}");
                Console.Write("\nLetras erradas:  ");
                foreach (char item in letraserradas)
                    {
                        Console.Write(item);
                        Console.Write(", ");

                    }
   

                    y = false;

                    
                   
                

                
                    
                }



            }
               

               












        }



            















            //char[] array = variavel.ToCharArray();





          
    } 
}
