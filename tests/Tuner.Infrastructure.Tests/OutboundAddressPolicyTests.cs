using System.Net;
using Tuner.Infrastructure.Http;

namespace Tuner.Infrastructure.Tests;

public class OutboundAddressPolicyTests
{
    [Theory]
    [InlineData("8.8.8.8")]
    [InlineData("2606:4700:4700::1111")]
    [InlineData("::ffff:8.8.8.8")]
    [InlineData("64:ff9b::808:808")]
    public void PublicAddressesAreAllowed(string address)
    {
        Assert.True(new OutboundAddressPolicy([]).IsAllowed(IPAddress.Parse(address)));
    }

    [Theory]
    [InlineData("10.1.2.3")]
    [InlineData("127.0.0.1")]
    [InlineData("172.16.0.1")]
    [InlineData("192.168.1.1")]
    [InlineData("100.64.0.1")]
    [InlineData("::1")]
    [InlineData("fd12::1")]
    [InlineData("::ffff:10.1.2.3")]
    [InlineData("64:ff9b::a01:203")]
    [InlineData("2002:a01:203::1")]
    public void PrivateAddressesAreRefused(string address)
    {
        Assert.False(new OutboundAddressPolicy([]).IsAllowed(IPAddress.Parse(address)));
    }

    [Fact]
    public void TheAllowlistOpensOnlyItsOwnRange()
    {
        var policy = new OutboundAddressPolicy([IPNetwork.Parse("10.1.0.0/16")]);

        Assert.True(policy.IsAllowed(IPAddress.Parse("10.1.2.3")));
        Assert.False(policy.IsAllowed(IPAddress.Parse("10.2.0.1")));
    }

    [Theory]
    [InlineData("169.254.169.254")]
    [InlineData("::ffff:169.254.169.254")]
    [InlineData("64:ff9b::a9fe:a9fe")]
    [InlineData("fe80::1")]
    [InlineData("fd00:ec2::254")]
    [InlineData("0.0.0.0")]
    [InlineData("::")]
    public void TheAllowlistCannotOpenLinkLocalAndMetadata(string address)
    {
        var policy = new OutboundAddressPolicy([IPNetwork.Parse("0.0.0.0/0"), IPNetwork.Parse("::/0")]);

        Assert.False(policy.IsAllowed(IPAddress.Parse(address)));
    }
}
