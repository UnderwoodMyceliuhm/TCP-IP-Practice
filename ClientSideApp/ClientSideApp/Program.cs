using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ClientSideApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //SET UP
            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            IPAddress ipAddr = null;
            int portNum = 0;

            try
            {
                //telling user to supply ip address so program can start
                Console.WriteLine("Welcome to Socket Client Starter Example, based on Naeem Akram Malik's course on Udemy\n");
                Console.WriteLine("Input an IP Address then press enter: ");
                //getting ip address from user
                string strIPAddr = Console.ReadLine();

                //telling user to supply port number
                Console.WriteLine("\nInput Port Number and then press enter: ");
                //getting port number from user
                string strPortNum = Console.ReadLine();


                //converting supplied ip address to proper format
                if (!IPAddress.TryParse(strIPAddr, out ipAddr))
                {
                    Console.WriteLine("\nInvalid IP Address supplied. Try again.\n");
                    return;
                }
                //converting supplied port num to proper format
                if (!int.TryParse(strPortNum.Trim(), out portNum))
                {
                    Console.WriteLine("\nInvalid Port Number supplied. Try again.\n");
                    return;
                }
                //checking port num input is within range
                if (portNum <= 0 || portNum > 65535)
                {
                    Console.WriteLine("\nPort Number must be between 1 and 65534 inclusive. Try again.\n");
                    return;
                }


                //displaying supplied info
                System.Console.WriteLine(string.Format("\nIP Address: {0}\nPort: {1}\n", ipAddr.ToString(), portNum.ToString()));

                //attempting to connect with server
                clientSocket.Connect(ipAddr, portNum); //blocking method, stops everything until successful or timed out

                Console.ReadKey();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }




            //COMMUNICATION
            try
            {
                Console.WriteLine("Connected to server. Type text and press enter to send to server. Type 'XP' to close connection.\n");
                string output = string.Empty; //what client is sending to server
                string input = string.Empty; //what server is sending to client

                //doing send and receive stuff in a loop
                while (true)
                {
                    //sending sect
                    output = Console.ReadLine();

                    if (output == "XP") //exit statement
                    {
                        break;
                    }

                    //sending input to server
                    byte[] sendingBuffer = Encoding.ASCII.GetBytes(output);
                    clientSocket.Send(sendingBuffer);



                    //receiving sect
                    byte[] inputBuffer = new byte[128];
                    int numReceivedBytes = clientSocket.Receive(inputBuffer);
                    input = Encoding.ASCII.GetString(inputBuffer, 0, numReceivedBytes);

                    //displaying data received
                    Console.WriteLine("Data received: {0}\n", input);
                };

            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }



            //shutting down client
            if (clientSocket != null)
            {
                if (clientSocket.Connected)
                {
                    clientSocket.Shutdown(SocketShutdown.Both);
                }
                clientSocket.Close();
                clientSocket.Dispose();
            }
           

            //shutting down program
            Console.WriteLine("Press any key to exit");
            Console.ReadKey();

        }
    }
}
