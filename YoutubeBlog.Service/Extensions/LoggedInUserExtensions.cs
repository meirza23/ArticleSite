using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace YoutubeBlog.Service.Extensions
{
    public static class LoggedInUserExtensions
    {

        public static Guid GetLoggedInUserId(this ClaimsPrincipal principal)
        {
            var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);
            return string.IsNullOrEmpty(value) ? Guid.Empty : Guid.Parse(value);
        }

        public static string GetLoggedInUserEmail(this ClaimsPrincipal principal)
        {

            return principal.FindFirstValue(ClaimTypes.Email);
        }



    }
}
