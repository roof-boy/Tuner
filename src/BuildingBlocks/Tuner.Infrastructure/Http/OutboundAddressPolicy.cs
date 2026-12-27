using System.Net;
using System.Net.Sockets;

namespace Tuner.Infrastructure.Http
{
    /// <summary>Decides which addresses Tuner may call for sources and webhooks, where users choose the URL.</summary>
    public class OutboundAddressPolicy
    {
        // The allowlist can't open these. Cloud metadata services live here, and they hand out credentials.
        private static readonly IPNetwork[] AlwaysRefused =
        [
            IPNetwork.Parse("0.0.0.0/8"),
            IPNetwork.Parse("169.254.0.0/16"),
            IPNetwork.Parse("168.63.129.16/32"), // Azure
            IPNetwork.Parse("100.100.100.200/32"), // Alibaba Cloud
            IPNetwork.Parse("192.0.0.192/32"), // Oracle Cloud
            IPNetwork.Parse("224.0.0.0/4"),
            IPNetwork.Parse("240.0.0.0/4"),
            IPNetwork.Parse("::/128"),
            IPNetwork.Parse("fd00:ec2::254/128"), // AWS
            IPNetwork.Parse("fe80::/10"),
            IPNetwork.Parse("ff00::/8")
        ];

        private static readonly IPNetwork[] Private =
        [
            IPNetwork.Parse("10.0.0.0/8"),
            IPNetwork.Parse("100.64.0.0/10"),
            IPNetwork.Parse("127.0.0.0/8"),
            IPNetwork.Parse("172.16.0.0/12"),
            IPNetwork.Parse("192.0.0.0/24"),
            IPNetwork.Parse("192.0.2.0/24"),
            IPNetwork.Parse("192.168.0.0/16"),
            IPNetwork.Parse("198.18.0.0/15"),
            IPNetwork.Parse("198.51.100.0/24"),
            IPNetwork.Parse("203.0.113.0/24"),
            IPNetwork.Parse("::/96"), // loopback, and the old IPv4-compatible form
            IPNetwork.Parse("2001:db8::/32"),
            IPNetwork.Parse("fc00::/7"),
            IPNetwork.Parse("fec0::/10")
        ];

        private static readonly IPNetwork Nat64 = IPNetwork.Parse("64:ff9b::/96");
        private static readonly IPNetwork LocalNat64 = IPNetwork.Parse("64:ff9b:1::/48");
        private static readonly IPNetwork SixToFour = IPNetwork.Parse("2002::/16");

        private readonly IReadOnlyList<IPNetwork> _allowedPrivateRanges;

        public OutboundAddressPolicy(IReadOnlyList<IPNetwork> allowedPrivateRanges)
        {
            _allowedPrivateRanges = allowedPrivateRanges;
        }

        public bool IsAllowed(IPAddress address)
        {
            address = Unwrap(address);
            if (Contains(AlwaysRefused, address))
            {
                return false;
            }

            return Contains(_allowedPrivateRanges, address)
                || !(Contains(Private, address) || LocalNat64.Contains(address));
        }

        /// <summary>Some IPv6 addresses carry an IPv4 address, and traffic ends up there. That one has to be checked.</summary>
        private static IPAddress Unwrap(IPAddress address)
        {
            if (address.AddressFamily != AddressFamily.InterNetworkV6)
            {
                return address;
            }

            if (address.IsIPv4MappedToIPv6)
            {
                return address.MapToIPv4();
            }

            var bytes = address.GetAddressBytes();
            if (Nat64.Contains(address))
            {
                return new IPAddress(bytes.AsSpan(12, 4));
            }

            return SixToFour.Contains(address) ? new IPAddress(bytes.AsSpan(2, 4)) : new IPAddress(bytes);
        }

        private static bool Contains(IReadOnlyList<IPNetwork> ranges, IPAddress address) =>
            ranges.Any(range => range.Contains(address));
    }
}
