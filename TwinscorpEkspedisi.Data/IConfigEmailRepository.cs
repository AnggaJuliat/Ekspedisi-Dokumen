using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface IConfigEmailRepository
    {
        bool CreateConfigEmail(ConfigEmailModels configEmail);
        List<ConfigEmailModels> GetConfigEmailAll();
        List<DestinationModels> GetDestinationAll();
        bool UpdateConfigEmail(ConfigEmailModels configEmail);
        string DeleteConfiguration(string id);
    }
}
