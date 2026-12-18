using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface IStatusRepository
    {
        List<StatusModels> GetStatus();

        bool CreateStatus(StatusModels item);

        bool UpdateStatus(StatusModels item);

        List<StatusModels> GetStatusNotinHistory(Guid guid);

        string DeleteStatus(string id);
    }
}
