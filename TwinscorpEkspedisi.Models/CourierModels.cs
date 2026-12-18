using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class CourierModels
    {
        public Guid CourierId { get; set; }

        public int No { get; set; }

        public string CourierName { get; set; }

        public string Telephone { get; set; }

        public string Address { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public string CreatedName { get; set; }

        public DateTime ModifiedDate { get; set; }

        public Guid ModifiedBy { get; set; }
    }

    public class TelephoneModels
    {
        public string Telephone { get; set; }
    }
}
