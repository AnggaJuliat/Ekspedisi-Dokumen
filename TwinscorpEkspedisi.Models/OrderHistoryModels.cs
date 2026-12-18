using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class OrderHistoryModels
    {
        public Guid OrderHistoryId { get; set; }

        public Guid OrderId { get; set; }

        public string Remarks { get; set; }

        public string StatusCode { get; set; }

        public DateTime OrderDate { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public string CreatedName { get; set; }

        public string StatusName { get; set; }

        public string Duration { get; set; }
    }
}
