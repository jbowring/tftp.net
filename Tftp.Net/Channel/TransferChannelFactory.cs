using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;

namespace Tftp.Net.Channel
{
    static class TransferChannelFactory
    {
        public static ITransferChannel CreateServer(EndPoint localAddress)
        {
            if (localAddress is IPEndPoint)
                return CreateServerUdp((IPEndPoint)localAddress);

            throw new NotSupportedException("Unsupported endpoint type.");
        }

        public static ITransferChannel CreateConnection(EndPoint remoteAddress, UInt16 minPort = 0, UInt16 maxPort = 0)
        {
            if (remoteAddress is IPEndPoint)
                return CreateConnectionUdp((IPEndPoint)remoteAddress, minPort, maxPort);

            throw new NotSupportedException("Unsupported endpoint type.");
        }

        #region UDP connections

        private static ITransferChannel CreateServerUdp(IPEndPoint localAddress)
        {
            UdpClient socket = new UdpClient(localAddress);
            return new UdpChannel(socket);
        }

        private static ITransferChannel CreateConnectionUdp(IPEndPoint remoteAddress, UInt16 minPort, UInt16 maxPort)
        {
            UdpClient udpClient = null;
            if(minPort == 0 || maxPort == 0)
            {
                udpClient = new UdpClient(new IPEndPoint(IPAddress.Any, 0));
            }
            else
            {
                for (int port = minPort; port <= maxPort; port++)
                {
                    try
                    {
                        udpClient = new UdpClient(new IPEndPoint(IPAddress.Any, port));
                        break;
                    }
                    catch (SocketException)
                    {
                        // Port is likely in use, ignore and try the next one
                    }
                }

                if (udpClient == null)
                {
                    throw new Exception($"Could not find a free port in the range {minPort}-{maxPort} for TFTP data transfer.");
                }
            }

            UdpChannel channel = new UdpChannel(udpClient);
            channel.RemoteEndpoint = remoteAddress;
            return channel;
        }
        #endregion
    }
}
