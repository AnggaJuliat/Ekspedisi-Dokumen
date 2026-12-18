using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class LoginFailureModels
    {
        public Guid LoginFailureId { get; set; }

        public Guid UserId { get; set; }

        public string UserName { get; set; }

        public string Notes { get; set; }

        public string IPLogin { get; set; }

        public string Status { get; set; }

        public int LoginAttempt { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
