using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class StatusModels
    {
        public Guid StatusId { get; set; }

        public string Code { get; set; }

        public string Status { get; set; }

        public string StatusDesc { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

        public Guid ModifiedBy { get; set; }

        public string CreatedName { get; set; }
    }
}
