using System;
using System.Collections.Generic;
using System.Text;

namespace YoutubeBlog.Service.Helpers.Mails
{
    public class MailSettings
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
