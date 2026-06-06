using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SocketServer
{
    class Program
    {
        static void Main(string[] args)
        {
            //Objeto Socket Protocolo TCP , InterNetWork-IPV4
            Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream,ProtocolType.Tcp);

            //Ponto de Comunicação (Endereço de IP e porta);
            IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 1234);

            //Metodo Bind associa o Socket ao EndPoint
            socket.Bind(endPoint);

            //Escutar requisições
            socket.Listen(5);

            Console.WriteLine("Escutando...");

            Socket escutar = socket.Accept();//Retorna uma nova requisição

            byte[] bytes = new byte[255];

            int tamanho = escutar.Receive(bytes,0, bytes.Length,SocketFlags.None);

            Array.Resize(ref bytes, tamanho);

            Console.WriteLine("Cliente falou: ");
            Console.WriteLine(Encoding.Default.GetString(bytes));

            socket.Close();

            Console.WriteLine("Servidor Finalizado.\n Pressione qualquer tecla pra fechar");
            Console.ReadKey();



        }

    }
}