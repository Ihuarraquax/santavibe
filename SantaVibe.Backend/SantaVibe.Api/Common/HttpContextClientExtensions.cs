using System.Security.Claims;

namespace SantaVibe.Api.Common;

public static class HttpContextClientExtensions
{
    /// <summary>
    /// Header set by the Fly.io edge proxy with the real client IP. Behind the proxy,
    /// Connection.RemoteIpAddress is the proxy's address, shared by every user.
    /// </summary>
    public const string FlyClientIpHeader = "Fly-Client-IP";

    public static string GetClientIp(this HttpContext context)
    {
        var flyClientIp = context.Request.Headers[FlyClientIpHeader].ToString();
        if (!string.IsNullOrWhiteSpace(flyClientIp))
        {
            return flyClientIp;
        }

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }

    /// <summary>
    /// Rate limiting partition key: the authenticated user's id, or the client IP for anonymous requests.
    /// </summary>
    public static string GetUserOrClientIpKey(this HttpContext context)
    {
        var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return string.IsNullOrEmpty(userId) ? context.GetClientIp() : $"user:{userId}";
    }
}
