using System;
using System.Collections.Generic;
using System.Text;

namespace YoutubeBlog.Service.Services.Abstractions
{
    public interface IMailService
    {
        Task SendAsync(string to, string subject, string htmlBody);
    }
}
