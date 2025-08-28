using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;

namespace App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //arg 1 is address family, arg 2 is socket type, arg 3 is protocol type
            //addressfamily.internetwork means this is an IPv4 socket
            //arg 2 is a streaming socket
            //arg 3 is just saying its using TCP protocol
            Socket listenerSock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

            IPAddress ipaddr = IPAddress.Any; //means it can use either the loopback address or the ip address currently assigned to this machine

            //arg 2 is the port num
            IPEndPoint ipendpt = new IPEndPoint(ipaddr, 23000);

            listenerSock.Bind(ipendpt);
            listenerSock.Listen(5); //5 is how many clients can wait for a connection while the system is busy
            listenerSock.Accept(); //blocking operation, program cant move forward til this is finished
        }
    }
}
