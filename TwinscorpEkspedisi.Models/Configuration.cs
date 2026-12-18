using System;
using System.Configuration;

namespace TwinscorpEkspedisi.Models
{
    public class Configuration
    {
        public string ConString => ConfigurationManager.ConnectionStrings[nameof(ConString)].ToString();
        public string MySQLConString => ConfigurationManager.ConnectionStrings[nameof(MySQLConString)].ToString();
        public string EmailServiceUsername => Convert.ToString(ConfigurationManager.AppSettings[nameof(EmailServiceUsername)]);
        public string EmailServicePassword => Convert.ToString(ConfigurationManager.AppSettings[nameof(EmailServicePassword)]);
        public string EmailServiceMailCC => Convert.ToString(ConfigurationManager.AppSettings[nameof(EmailServiceMailCC)]);
        public string EmailServiceMailCC1 => Convert.ToString(ConfigurationManager.AppSettings[nameof(EmailServiceMailCC1)]);
        public string EmailServiceMailCC2 => Convert.ToString(ConfigurationManager.AppSettings[nameof(EmailServiceMailCC2)]);
        public string EmailServiceMailCC3 => Convert.ToString(ConfigurationManager.AppSettings[nameof(EmailServiceMailCC3)]);
    }
}
