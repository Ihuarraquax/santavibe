using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using SantaVibe.Api.Common;

namespace SantaVibe.Tests.Common;

public class HttpContextClientExtensionsTests
{
    [Fact]
    public void GetClientIp_WithFlyClientIpHeader_ReturnsHeaderValue()
    {
        var context = CreateContext(remoteIp: "172.16.0.1");
        context.Request.Headers[HttpContextClientExtensions.FlyClientIpHeader] = "83.1.2.3";

        Assert.Equal("83.1.2.3", context.GetClientIp());
    }

    [Fact]
    public void GetClientIp_WithoutFlyClientIpHeader_ReturnsRemoteIp()
    {
        var context = CreateContext(remoteIp: "10.0.0.5");

        Assert.Equal("10.0.0.5", context.GetClientIp());
    }

    [Fact]
    public void GetUserOrClientIpKey_ForAuthenticatedUser_ReturnsUserKey()
    {
        var context = CreateContext(remoteIp: "172.16.0.1");
        context.Request.Headers[HttpContextClientExtensions.FlyClientIpHeader] = "83.1.2.3";
        context.User = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, "user-123")], "Bearer"));

        Assert.Equal("user:user-123", context.GetUserOrClientIpKey());
    }

    [Fact]
    public void GetUserOrClientIpKey_ForAnonymousUser_ReturnsClientIp()
    {
        var context = CreateContext(remoteIp: "172.16.0.1");
        context.Request.Headers[HttpContextClientExtensions.FlyClientIpHeader] = "83.1.2.3";

        Assert.Equal("83.1.2.3", context.GetUserOrClientIpKey());
    }

    private static DefaultHttpContext CreateContext(string remoteIp)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse(remoteIp);
        return context;
    }
}
