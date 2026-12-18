using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class ConfigEmailModels
    {
        public Guid ConfigId { get; set; }

        public Guid DestinationId { get; set; }

        public string SubjectEmail { get; set; }

        public string ContentText { get; set; }

        public string DestinationDesc { get; set; }

        public string DestinationCode { get; set; }

        public string EmailDestination { get; set; }

        public bool IsActive { get; set; }

        public bool IsSend { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public string CreatedName { get; set; }

        public DateTime ModifiedDate { get; set; }

        public Guid ModifiedBy { get; set; }

        public Guid StatusId { get; set; }

        public string StatusName { get; set; }
    }
}
