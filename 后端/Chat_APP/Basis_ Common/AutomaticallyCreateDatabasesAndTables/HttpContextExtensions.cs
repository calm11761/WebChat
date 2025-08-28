using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Http;

public static class HttpContextExtensions
{
    public static string GetClientIP(this HttpContext context)
    {
        // 1. 尝试从 X-Forwarded-For 获取（适用于代理）
        var forwardedHeader = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        var ipAddress = !string.IsNullOrEmpty(forwardedHeader)
            ? forwardedHeader.Split(',').FirstOrDefault()?.Trim()
            : context.Connection.RemoteIpAddress?.ToString();

        // 2. 处理 IPv6 映射的 IPv4 地址
        if (ipAddress?.StartsWith("::ffff:") == true)
        {
            ipAddress = ipAddress.Substring(7);
        }

        return ipAddress ?? "Unknown";
    }
}
