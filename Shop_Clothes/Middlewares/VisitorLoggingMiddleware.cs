using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Shop_Clothes.Models;

namespace Shop_Clothes.Middlewares
{
    public class VisitorLoggingMiddleware
    {
        private readonly RequestDelegate _next;

        // Các đuôi file tĩnh sẽ bỏ qua khi log
        private static readonly string[] _staticExt = new[]
        {
            ".js", ".css", ".png", ".jpg", ".jpeg", ".ico", ".svg", ".gif", ".woff", ".woff2", ".ttf", ".map"
        };

        public VisitorLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, Shop_clothesContext db)
        {
            try
            {
                var path = context.Request.Path.ToString().ToLowerInvariant();

                // Nếu request là file tĩnh thì bỏ qua
                if (_staticExt.Any(ext => path.EndsWith(ext)))
                {
                    await _next(context);
                    return;
                }

                int? userId = null;
                if (context.User?.Identity?.IsAuthenticated == true)
                {
                    var claim = context.User.FindFirst("UserId") ?? context.User.FindFirst(ClaimTypes.NameIdentifier);
                    if (claim != null && int.TryParse(claim.Value, out var id))
                        userId = id;
                }

                var log = new VisitLog
                {
                    IpAddress = context.Connection?.RemoteIpAddress?.ToString(),
                    UserAgent = context.Request.Headers["User-Agent"].ToString(),
                    PageUrl = context.Request.Path + context.Request.QueryString,
                    VisitTime = DateTime.Now,
                    UserId = userId
                };

                db.VisitLogs.Add(log);
                await db.SaveChangesAsync();
            }
            catch
            {
                // Không cho middleware log làm vỡ request
            }

            await _next(context);
        }
    }

    public static class VisitorLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseVisitorLogging(this IApplicationBuilder app)
        {
            return app.UseMiddleware<VisitorLoggingMiddleware>();
        }
    }
}