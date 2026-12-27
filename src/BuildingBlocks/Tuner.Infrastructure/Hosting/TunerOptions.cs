using System.Net;

namespace Tuner.Infrastructure.Hosting
{
    /// <summary>The settings under <c>Tuner</c> that belong to the host, not to a module.</summary>
    public sealed class TunerOptions
    {
        public const string Section = "Tuner";

        /// <summary>How many servers run side by side. Only used to warn when more than one runs without Valkey.</summary>
        public int Replicas { get; set; } = 1;

        /// <summary>Addresses or ranges (CIDR) of the reverse proxies whose X-Forwarded headers count.</summary>
        public IList<string> TrustedProxies { get; init; } = [];

        /// <summary>Private ranges (CIDR) that sources and webhooks may reach.</summary>
        public IList<string> AllowedPrivateRanges { get; init; } = [];

        /// <summary>Reads a range such as <c>10.0.0.0/8</c>, or one address.</summary>
        public static bool TryParseRange(string text, out IPNetwork range)
        {
            if (IPAddress.TryParse(text, out var address))
            {
                range = new IPNetwork(address, address.GetAddressBytes().Length * 8);
                return true;
            }

            return IPNetwork.TryParse(text, out range);
        }

        public static IPNetwork ParseRange(string text) =>
            TryParseRange(text, out var range) ? range : throw new FormatException($"'{text}' is not an address or a CIDR range.");
    }
}
