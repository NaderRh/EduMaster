using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class EmailSettings
    {
        public string From { get; set; }           // ym039529@gmail.com
        public string SmtpServer { get; set; }     // smtp.gmail.com
        public int Port { get; set; }              // 587
        public string Username { get; set; }       // ym039529@gmail.com
        public string Password { get; set; }       // yasser01202370643mo
    }
}
