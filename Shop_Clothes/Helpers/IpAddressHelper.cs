using Microsoft.AspNetCore.Http;

namespace Shop_Clothes.Helpers
{
    public static class IpAddressHelper
    {
        public static string GetIpAddress(HttpContext context)
        {
            string ipAddress = context.Connection.RemoteIpAddress?.ToString();

            // Nếu dùng reverse proxy (Nginx, IIS, Cloudflare...) thì IP thật nằm trong header này
            if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                var forwardedIp = context.Request.Headers["X-Forwarded-For"].ToString();
                if (!string.IsNullOrEmpty(forwardedIp))
                {
                    // Nếu có nhiều IP -> lấy cái đầu tiên
                    ipAddress = forwardedIp.Split(',')[0];
                }
            }

            // Nếu vẫn null thì fallback về localhost
            if (string.IsNullOrEmpty(ipAddress))
            {
                ipAddress = "127.0.0.1";
            }

            return ipAddress;
        }
    }
}
