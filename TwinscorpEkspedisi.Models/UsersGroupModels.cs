using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwinscorpEkspedisi.Models
{
    public class UsersGroupModels
    {
        public Guid UserGroupId { get; set; }

        public string UserGroupName { get; set; }

        public string UserGroupDesc { get; set; }

        public string FullName { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTime ModifiedDate { get; set; }

        public Guid ModifiedBy { get; set; }

        public string[] ArrayMenuAccess { get; set; }
    }
}
