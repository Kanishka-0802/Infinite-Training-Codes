using System;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Tcp;
using RemoteLib;

namespace ServerApp
{
    class Program
    {
        public static void Main()
        {
            TcpChannel channel = new TcpChannel(8085);
            ChannelServices.RegisterChannel(channel, false);

            RemotingConfiguration.RegisterWellKnownServiceType(
                typeof(StudentServices),
                "StudentService",
                WellKnownObjectMode.Singleton
            );

            Console.WriteLine("Server started... Listening on tcp://localhost:8085/StudentService");
            Console.ReadLine();
        }
    }
}