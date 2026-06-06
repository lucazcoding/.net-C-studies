using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SocketCliente
{
    class Program
    {
        static void Main(string[] args)
        {
            //Objeto Socket Protocolo TCP , InterNetWork-IPV4
            
            
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            //Ponto de Comunicação (Endereço de IP e porta);
            


            try
            {
                IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1234);
                socket.Connect(endPoint);

                Console.WriteLine("Conectado com êxito");
                Console.WriteLine("Insira uma informação para enviar\n");

                string info = Console.ReadLine();

                byte[] infoEnviar = Encoding.Default.GetBytes(info);//Transforma a string em um array de Bytes para que possa
                                                 // ser lida e enviada.
                socket.Send(infoEnviar,0,infoEnviar.Length,SocketFlags.None);//Metodo de enviar a informação

                
            }

            catch(Exception)
            {
                Console.WriteLine("Não foi possivel se conectar ao servidor");
            }


            socket.Close();


            Console.WriteLine("Server Finalizado");




        }
    }
}
