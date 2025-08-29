using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;

//server-side program
namespace App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //SET-UP

            //arg 1 is address family, arg 2 is socket type, arg 3 is protocol type
            //addressfamily.internetwork means this is an IPv4 socket
            //arg 2 is a streaming socket
            //arg 3 is just saying its using TCP protocol
            Socket listenerSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            IPAddress ipaddr = IPAddress.Any; //means it can use either the loopback address or the ip address currently assigned to this machine

            //arg 2 is the port num
            IPEndPoint ipendpt = new IPEndPoint(ipaddr, 23000);


            try
            {
                listenerSock.Bind(ipendpt);
                listenerSock.Listen(5); //5 is how many clients can wait for a connection while the system is busy

                //accepting client
                Console.WriteLine("About to accept incoming connection.\n");
                Socket clientSocket = listenerSock.Accept(); //blocking operation and getting client socket, program cant move forward til this is finished
                Console.WriteLine("Client connected. " + clientSocket.ToString() + " - IP End Point: " + clientSocket.RemoteEndPoint.ToString() + '\n');





                //COMMUNICATION WITH CLIENT

                //getting data from client [communication from client
                byte[] receivedData = new byte[128];
                while (true) //looping to test better
                {
                    int numReceivedBytes = clientSocket.Receive(receivedData);
                    //converting received data into ASCII str
                    string receivedText = Encoding.ASCII.GetString(receivedData, 0, numReceivedBytes);
                    //print data
                    Console.WriteLine("Number of received bytes: " + numReceivedBytes + '\n' + "Received data: " + receivedText + '\n'); //printing data

                    //communication to client
                    clientSocket.Send(receivedData); //sending data back to sender

                    //break out of infinite loop
                    if (receivedText == "x" || receivedText == "X")
                    {
                        break;
                    }

                    //cleaning up for next loop
                    Array.Clear(receivedData, 0, receivedData.Length); //clearing buffer, otherwise data will be screwed up
                    numReceivedBytes = 0;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            
        }
    }
}
