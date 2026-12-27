using System.Net;
using System.Net.Sockets;

namespace Tuner.Infrastructure.Http
{
    public static class GuardedHttpHandler
    {
        /// <summary>
        /// Looks up the host, checks the address, and connects to that same address. Asking DNS a second time would let
        /// the owner of the domain answer differently (DNS rebinding). Every redirect goes through this check too.
        /// </summary>
        public static SocketsHttpHandler Create(OutboundAddressPolicy policy) => new()
        {
            // A proxy would do its own lookup, behind the check.
            UseProxy = false,

            ConnectCallback = async (context, ct) =>
            {
                var host = context.DnsEndPoint.Host;
                var addresses = await Dns.GetHostAddressesAsync(host, ct);
                var allowed = addresses.Where(policy.IsAllowed).ToArray();
                if (allowed.Length == 0)
                {
                    throw new HttpRequestException($"Tuner may not call '{host}', because it is a private or reserved address.");
                }

                var socket = new Socket(SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
                try
                {
                    await socket.ConnectAsync(allowed, context.DnsEndPoint.Port, ct);
                    return new NetworkStream(socket, ownsSocket: true);
                }
                catch
                {
                    socket.Dispose();
                    throw;
                }
            }
        };
    }
}
