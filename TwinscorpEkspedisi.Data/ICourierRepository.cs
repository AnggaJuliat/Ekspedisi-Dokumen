using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwinscorpEkspedisi.Models;

namespace TwinscorpEkspedisi.Data
{
    public interface ICourierRepository
    {
        List<CourierModels> GetCourierAll();
        bool InsertCourier(CourierModels courier);
        bool UpdateCourier(CourierModels courier);
        string DeleteCourier(string id);
        string GetTelephoneCourier(Guid CourierId);
    }
}
